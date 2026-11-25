using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>Tutorial adımları (claude/Tutorial-Tasarimi.md §4).</summary>
    public enum TutorialStep
    {
        Intro = 0,
        Place = 1,
        Match = 2,
        Rotate = 3,
        Turn = 4,
        Perfect = 5,
        Line = 6,
        Quest = 7,
        Undo = 8,
        Done = 9,
    }

    /// <summary>Tutorial kartında çizilen fare hareketi.</summary>
    public enum TutorialControl
    {
        None = 0,
        LeftClick = 1,
        RightClick = 2,
        MiddleDrag = 3,
    }

    /// <summary>
    /// Tutorial destesi: sonlu, sırası senaryodan; tutorial her adımda sıradaki karoları değiştirebilir
    /// (<see cref="SetUpcoming"/>). Ödül karoları ve dolgu beyaz karodur. Yalnızca ücretsiz alta gönderme.
    /// </summary>
    public sealed class ScriptedTileSource : ITileSource
    {
        private static readonly Tile Blank = Tile.Uniform(EdgeType.Neutral);
        private readonly List<Tile> _tiles;
        private int _next;

        public ScriptedTileSource(int count)
        {
            if (count < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "En az bir karo gerekir.");
            }
            _tiles = new List<Tile>(count);
            for (int i = 0; i < count; i++)
            {
                _tiles.Add(Blank);
            }
        }

        public int Remaining => _tiles.Count - _next;

        public int DrawnIndex => _next - 1;

        /// <summary>Sıradaki karoları verilenlerle değiştirir (deste yetmezse uzatır).</summary>
        public void SetUpcoming(params Tile[] tiles)
        {
            for (int i = 0; i < tiles.Length; i++)
            {
                int index = _next + i;
                if (index < _tiles.Count)
                {
                    _tiles[index] = tiles[i];
                }
                else
                {
                    _tiles.Add(tiles[i]);
                }
            }
        }

        public bool TryDraw(out Tile tile)
        {
            if (!TryPeek(0, out tile))
            {
                return false;
            }
            _next++;
            return true;
        }

        public void AddTiles(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Eklenecek karo sayısı negatif olamaz.");
            }
            for (int i = 0; i < count; i++)
            {
                _tiles.Add(Blank);
            }
        }

        public bool TryPeek(int offset, out Tile tile)
        {
            if (offset < 0 || offset >= Remaining)
            {
                tile = default;
                return false;
            }
            tile = _tiles[_next + offset];
            return true;
        }

        public TileSourceState SaveState() => new TileSourceState(_next, _tiles.Count, 1u);

        public void RestoreState(TileSourceState state)
        {
            if (state.Count > _tiles.Count || state.Next < 0 || state.Next > state.Count)
            {
                throw new ArgumentException("Bu desteye ait bir durum değil.", nameof(state));
            }
            _tiles.RemoveRange(state.Count, _tiles.Count - state.Count);
            _next = state.Next;
        }

        public bool CanSendToBottom(bool paid) => !paid && _next > 0 && Remaining >= 1;

        public bool TrySendDrawnToBottom(bool paid, out Tile removed, out int newEntry)
        {
            removed = default;
            newEntry = -1;
            if (!CanSendToBottom(paid))
            {
                return false;
            }
            newEntry = _tiles.Count;
            _tiles.Add(_tiles[_next - 1]);
            return true;
        }
    }

    /// <summary>
    /// Tutorial'ın adım mantığı (Ege, 2026-11-24; tasarım claude/Tutorial-Tasarimi.md). Saf: oturumu ve olayları görünüm
    /// verir. Her adım başında o adımın durumu oyuncunun karolarının yanına kurulur (<see cref="SetUp"/>: mavi karo,
    /// sarı karo, beş komşusu dolu delik, Line ucu, görev) ve ele o adımın karosu verilir. Adım, koşulu sağlanınca geçer;
    /// koşulu önceden sağlanmış adım hemen geçer.
    /// </summary>
    public sealed class Tutorial
    {
        /// <summary>Gezegeni çevirme adımı için gereken çevirme süresi (saniye).</summary>
        public const float TurnSecondsNeeded = 0.8f;

        /// <summary>Tutorial destesindeki karo sayısı (oyun bitmesin diye bol).</summary>
        public const int DeckSize = 40;

        private static readonly Tile Blank = Tile.Uniform(EdgeType.Neutral);

        private readonly PlacementSession _session;
        private readonly ScriptedTileSource _source;
        private readonly HashSet<TutorialStep> _learned = new HashSet<TutorialStep>();
        private float _turned;
        private bool _placedThisStep;

        public Tutorial(PlacementSession session, ScriptedTileSource source)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _source = source ?? throw new ArgumentNullException(nameof(source));
        }

        /// <summary>Tutorial oturumunun görev kuralları: rastgele görev yok, bayrak yok (görevler senaryodan).</summary>
        public static QuestRules Rules() => new QuestRules(1, chancePercent: 0, flagPercent: 0);

        public TutorialStep Step { get; private set; } = TutorialStep.Intro;

        /// <summary>Adımın odak hücresi (kamera ona döner); yoksa false.</summary>
        public bool HasFocus { get; private set; }

        public CellCoord Focus { get; private set; }

        /// <summary>Adım değişti (görünüm kartı ve haritayı yeniler).</summary>
        public event Action<TutorialStep> StepChanged;

        /// <summary>Tutorial bitti mi (son adım geçildi).</summary>
        public bool IsFinished { get; private set; }

        /// <summary>Oyuncu gezegeni çevirmeyi öğrendi mi (hatırlatma sayacı için).</summary>
        public bool LearnedTurn => _learned.Contains(TutorialStep.Turn);

        /// <summary>Adımın sırası (ilerleme noktaları için), 0..<see cref="StepCount"/>−1.</summary>
        public int Index => (int)Step;

        public const int StepCount = 10;

        // ---------- Görünüm bilgisi ----------

        public bool ShowsScore => Step >= TutorialStep.Match;
        public bool ShowsDeck => Step >= TutorialStep.Perfect;
        public bool ShowsQuests => Step >= TutorialStep.Quest;

        /// <summary>Adımın düğmesi ("Start", "Play"); düğmesiz adımda boş.</summary>
        public string ButtonLabel => Step == TutorialStep.Intro ? "Start" : Step == TutorialStep.Done ? "Start game" : string.Empty;

        /// <summary>
        /// Adımın öğrettiği fare hareketi (Ege, 2026-11-25: kontroller kartta fare çizimiyle anlatılır); fare yoksa None.
        /// </summary>
        public TutorialControl Control
        {
            get
            {
                switch (Step)
                {
                    case TutorialStep.Place: return TutorialControl.LeftClick;
                    case TutorialStep.Rotate:
                    case TutorialStep.Line: return TutorialControl.RightClick;
                    case TutorialStep.Turn: return TutorialControl.MiddleDrag;
                    default: return TutorialControl.None;
                }
            }
        }

        /// <summary>Adımın klavye tuşları, boşlukla ayrılmış ("Q E", "W A S D", "Z"); yoksa boş.</summary>
        public string ControlKeys
        {
            get
            {
                switch (Step)
                {
                    case TutorialStep.Rotate:
                    case TutorialStep.Line: return "Q E";
                    case TutorialStep.Turn: return "W A S D";
                    case TutorialStep.Undo: return "Z";
                    default: return string.Empty;
                }
            }
        }

        /// <summary>Kartın ana satırı (≤ 40 harf).</summary>
        public string Line1
        {
            get
            {
                switch (Step)
                {
                    case TutorialStep.Intro: return "Cover the little planet with tiles";
                    case TutorialStep.Place: return "Click a glowing spot to place your tile";
                    case TutorialStep.Match: return "Same colors touching score more";
                    case TutorialStep.Rotate: return "Right click or Q / E: rotate the tile";
                    case TutorialStep.Turn: return "Middle mouse or WASD: turn the planet";
                    case TutorialStep.Perfect: return "Match all 5 sides: Perfect! +1 tile";
                    case TutorialStep.Line: return "Lines must connect to Lines";
                    case TutorialStep.Quest: return "Quests: grow a color patch";
                    case TutorialStep.Undo: return "This tile brings a new quest";
                    default: return "Cover the whole planet: score x1.5";
                }
            }
        }

        // ---------- Takılınca yardım (tasarım §6) ----------

        /// <summary>Bu kadar saniye eylem olmazsa kart dürtülür (hafifçe zıplar).</summary>
        public const float NudgeSeconds = 15f;

        /// <summary>Bu kadar saniye eylem olmazsa ikinci satır yardıma döner.</summary>
        public const float HelpSeconds = 30f;

        /// <summary>Adımı bu kadar kez ıskalayan oyuncuya yardım hemen gelir.</summary>
        public const int HelpMisses = 2;

        private float _idle;
        private int _misses;

        /// <summary>Zaman geçti (oyun sürerken, saniye). Eylem yoksa dürtme ve yardım başlar.</summary>
        public void Tick(float seconds)
        {
            _idle += seconds;
        }

        /// <summary>Oyuncu bir şey yaptı (döndürme, çevirme, hamle): bekleme sayacı sıfırlanır.</summary>
        public void OnActivity()
        {
            _idle = 0f;
        }

        private bool HasAction => Step != TutorialStep.Intro && Step != TutorialStep.Done;

        /// <summary>Kart dürtülüyor mu (15 sn eylem yok).</summary>
        public bool IsNudging => HasAction && _idle >= NudgeSeconds;

        /// <summary>İkinci satır yardım mı (30 sn eylem yok ya da iki kez ıskaladı).</summary>
        public bool ShowsHelp => HasAction && (_idle >= HelpSeconds || _misses >= HelpMisses);

        /// <summary>Adımın yardım satırı.</summary>
        public string HelpLine
        {
            get
            {
                switch (Step)
                {
                    case TutorialStep.Place: return "Click any glowing outline next to a tile";
                    case TutorialStep.Match: return "Blue must touch blue: find the blue tile";
                    case TutorialStep.Rotate: return "Try Q or E until yellow meets yellow";
                    case TutorialStep.Turn: return "Hold the middle button and drag, or WASD";
                    case TutorialStep.Perfect: return "Put the tile in the glowing hole";
                    case TutorialStep.Line: return "Press Q / E until the Line points back";
                    case TutorialStep.Quest: return "Square sides must touch the square patch";
                    case TutorialStep.Undo: return "Press Z, or the Undo button bottom-left";
                    default: return string.Empty;
                }
            }
        }

        /// <summary>Kartın ikinci satırı (ek bilgi; takılınca yardım).</summary>
        public string Line2 => ShowsHelp ? HelpLine : BaseLine2;

        private string BaseLine2
        {
            get
            {
                switch (Step)
                {
                    case TutorialStep.Intro: return "A calm puzzle: one tile at a time";
                    case TutorialStep.Place: return "Tiles go next to tiles";
                    case TutorialStep.Match: return "Put the blue tile next to the blue one";
                    case TutorialStep.Rotate: return "Turn it until yellow meets yellow";
                    case TutorialStep.Turn: return "Wheel: zoom in and out";
                    case TutorialStep.Perfect: return "Fill the hole: every side matches";
                    case TutorialStep.Line: return "Rotate it so the Line continues";
                    case TutorialStep.Quest: return _placedThisStep
                        ? "Put the square tile on its square side"
                        : "Place it, then grow the square patch";
                    case TutorialStep.Undo: return _placedThisStep
                        ? "Press Z or Undo to take it back"
                        : "Place it, then press Z or Undo";
                    default: return "Next: cover a small planet to unlock more"; // QA turu 2026-11-25: sırada ne var
                }
            }
        }

        // ---------- Olaylar ----------

        /// <summary>Adımın düğmesine basıldı (Start, Play).</summary>
        public void PressButton()
        {
            if (Step == TutorialStep.Intro || Step == TutorialStep.Done)
            {
                Advance();
            }
        }

        /// <summary>Oyuncu karoyu döndürdü.</summary>
        public void OnRotated()
        {
            _idle = 0f;
            _learned.Add(TutorialStep.Rotate);
        }

        /// <summary>Oyuncu gezegeni bu kare çevirdi (<paramref name="seconds"/> kare süresi).</summary>
        public void OnTurned(float seconds)
        {
            _idle = 0f;
            _turned += seconds;
            if (_turned >= TurnSecondsNeeded)
            {
                _learned.Add(TutorialStep.Turn);
                if (Step == TutorialStep.Turn)
                {
                    Advance();
                }
            }
        }

        /// <summary>Oyuncu bir karo koydu.</summary>
        public void OnPlaced(MoveReport report)
        {
            if (report == null)
            {
                return;
            }
            _idle = 0f;
            _placedThisStep = true;
            // Deste tutorial'da bitmesin (çok ıskalayan oyuncu): azalınca beyaz karoyla tamamlanır.
            if (_source.Remaining < 10)
            {
                _source.AddTiles(20);
            }
            if (report.PerfectCells.Count > 0)
            {
                _learned.Add(TutorialStep.Perfect);
            }
            if (report.CompletedQuests.Count > 0)
            {
                _learned.Add(TutorialStep.Quest);
            }
            if (HasMatch(report, t => t == EdgeType.Track))
            {
                _learned.Add(TutorialStep.Line);
            }
            bool done;
            switch (Step)
            {
                case TutorialStep.Place:
                    done = true;
                    break;
                case TutorialStep.Match:
                    done = HasMatch(report, t => t != EdgeType.Neutral && t != EdgeType.Track);
                    break;
                case TutorialStep.Rotate:
                    done = HasMatch(report, t => t == EdgeType.Triangle);
                    break;
                case TutorialStep.Perfect:
                case TutorialStep.Line:
                case TutorialStep.Quest:
                    done = _learned.Contains(Step);
                    break;
                case TutorialStep.Undo:
                    StepChanged?.Invoke(Step); // ikinci satır: "şimdi geri al"
                    return;
                default:
                    return;
            }
            if (done)
            {
                Advance();
                return;
            }
            // Oyuncu karoyu başka yere koydu: adım takılmasın, durum yeniden kurulur (aynı ders, yeni karo).
            bool questTileJustPlaced = Step == TutorialStep.Quest && report.Placed.CountOf(EdgeType.Square) == 2;
            if (!questTileJustPlaced)
            {
                _misses++; // iki ıskalamadan sonra yardım satırı hemen gelir
            }
            if (Step == TutorialStep.Quest && QuestStillOpen())
            {
                _session.ReplaceHand(Tile.Uniform(EdgeType.Square)); // görev duruyor: büyütecek karo ver
            }
            else
            {
                SetUp();
            }
            StepChanged?.Invoke(Step);
        }

        private bool QuestStillOpen()
        {
            return _session.Quests != null && _session.Quests.OpenQuests.Count > 0;
        }

        /// <summary>
        /// Oyuncu eldeki karoyu destenin altına gönderdi (Skip tile): adımın özel karosu gitmiş olabilir; adım yeniden
        /// kurulur (aynı ders, yeni karo).
        /// </summary>
        public void OnSent()
        {
            _idle = 0f;
            if (Step > TutorialStep.Intro && Step < TutorialStep.Done)
            {
                SetUp();
                StepChanged?.Invoke(Step);
            }
        }

        /// <summary>Oyuncu bir hamleyi geri aldı.</summary>
        public void OnUndone()
        {
            if (Step == TutorialStep.Undo && _placedThisStep)
            {
                Advance();
            }
        }

        // Konan karonun en az bir kenarı, istenen tipte ve komşusuyla eşleşiyor mu.
        private bool HasMatch(MoveReport report, Func<EdgeType, bool> type)
        {
            EdgeFit[] fits = _session.Map.GetEdgeFits(report.Cell, report.Placed);
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (fits[i] == EdgeFit.Match && type(report.Placed[(CellEdge)i]))
                {
                    return true;
                }
            }
            return false;
        }

        private void Advance()
        {
            if (Step == TutorialStep.Done)
            {
                IsFinished = true;
                StepChanged?.Invoke(Step);
                return;
            }
            Step++;
            _placedThisStep = false;
            _idle = 0f;
            _misses = 0;
            // Önceden öğrenilmiş adım (koşulu sağlanmış) beklemeden geçilir; sahnesi yine kurulmaz.
            while (Step != TutorialStep.Done && _learned.Contains(Step) && Step != TutorialStep.Undo
                   && Step != TutorialStep.Place && Step != TutorialStep.Match)
            {
                Step++;
            }
            // Sahnesi kurulamayan adım (uygun delik ya da Line yeri yok) takılmasın: atlanır.
            while (!SetUp() && Step != TutorialStep.Done)
            {
                Step++;
            }
            StepChanged?.Invoke(Step);
        }

        // ---------- Sahne ----------

        /// <summary>
        /// Adımın durumunu haritaya kurar ve ele adımın karosunu verir. Kurulamazsa false (el beyaz karo olur; adım
        /// atlanır).
        /// </summary>
        public bool SetUp()
        {
            HasFocus = false;
            switch (Step)
            {
                case TutorialStep.Place:
                case TutorialStep.Turn:
                    _session.ReplaceHand(Blank);
                    return true;
                case TutorialStep.Match:
                    return SetUpNeighbor(Tile.Uniform(EdgeType.Circle), Tile.Uniform(EdgeType.Circle));
                case TutorialStep.Rotate:
                    return SetUpNeighbor(Tile.Uniform(EdgeType.Triangle),
                        new Tile(EdgeType.Triangle, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral));
                case TutorialStep.Perfect:
                    return SetUpHole();
                case TutorialStep.Line:
                    return SetUpLine();
                case TutorialStep.Quest:
                    _session.Quests?.ScriptNext(3);
                    _session.ReplaceHand(new Tile(EdgeType.Square, EdgeType.Square, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral));
                    _source.SetUpcoming(Tile.Uniform(EdgeType.Square), Tile.Uniform(EdgeType.Square));
                    return true;
                case TutorialStep.Undo:
                    _session.Quests?.ScriptNext(3);
                    _session.ReplaceHand(new Tile(EdgeType.Cross, EdgeType.Cross, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral));
                    return true;
                default:
                    return true;
            }
        }

        // Komşu bir hücreye sahne karosu koyar (mavi/sarı); ele verilen karo onun yanına konabilmeli.
        private bool SetUpNeighbor(Tile scenery, Tile hand)
        {
            foreach (CellCoord cell in CandidateCells())
            {
                if (!_session.PlaceScenery(cell, scenery))
                {
                    continue;
                }
                bool handFits = false;
                for (int i = 0; i < CellEdges.Count && !handFits; i++)
                {
                    CellCoord next = cell.Neighbor((CellEdge)i);
                    handFits = !_session.Map.IsOccupied(next) && CanPlaceSomeRotation(next, hand);
                }
                if (handFits)
                {
                    SetFocus(cell);
                    _session.ReplaceHand(hand);
                    return true;
                }
                _session.RemoveScenery(cell);
            }
            _session.ReplaceHand(hand);
            return false;
        }

        // Beş komşusu dolu bir delik kurar; ele, her kenarı komşusuna uyan karo verilir.
        private bool SetUpHole()
        {
            var placed = new List<CellCoord>();
            foreach (CellCoord hole in CandidateCells())
            {
                placed.Clear();
                bool progress = true;
                while (progress)
                {
                    progress = false;
                    for (int i = 0; i < CellEdges.Count; i++)
                    {
                        CellCoord n = hole.Neighbor((CellEdge)i);
                        if (!_session.Map.IsOccupied(n) && _session.PlaceScenery(n, Blank))
                        {
                            placed.Add(n);
                            progress = true;
                        }
                    }
                }
                if (TryHoleTile(hole, out Tile fitting))
                {
                    SetFocus(hole);
                    _session.ReplaceHand(fitting);
                    return true;
                }
                for (int i = placed.Count - 1; i >= 0; i--)
                {
                    _session.RemoveScenery(placed[i]);
                }
            }
            _session.ReplaceHand(Blank);
            return false;
        }

        private bool TryHoleTile(CellCoord hole, out Tile fitting)
        {
            var edges = new EdgeType[CellEdges.Count];
            for (int i = 0; i < CellEdges.Count; i++)
            {
                var direction = (CellEdge)i;
                if (!_session.Map.TryGetTile(hole.Neighbor(direction), out Tile neighbor))
                {
                    fitting = default;
                    return false;
                }
                edges[i] = neighbor[CellEdges.Opposite(direction)];
            }
            fitting = new Tile(edges[0], edges[1], edges[2], edges[3], edges[4]);
            return _session.Map.CheckPlacement(hole, fitting) == PlacementResult.Ok;
        }

        // Bir Line ucu kurar: komşu hücreye, hattı boş bir hücreye bakan karo; ele, o boş hücreye hattı sürdüren karo
        // (döndürülmüş verilir: oyuncu çevirip uydurur).
        private bool SetUpLine()
        {
            foreach (CellCoord cell in CandidateCells())
            {
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    var toward = (CellEdge)i;
                    CellCoord end = cell.Neighbor(toward);
                    if (_session.Map.IsOccupied(end) || !_session.PlaceScenery(cell, WithTracks(toward)))
                    {
                        continue;
                    }
                    CellEdge back = DirectionTo(end, cell);
                    for (int j = 0; j < CellEdges.Count; j++)
                    {
                        var onward = (CellEdge)j;
                        if (onward == back || _session.Map.IsOccupied(end.Neighbor(onward)))
                        {
                            continue;
                        }
                        Tile hand = WithTracks(back, onward);
                        if (_session.Map.CheckPlacement(end, hand) == PlacementResult.Ok)
                        {
                            SetFocus(end);
                            _session.ReplaceHand(hand.RotatedClockwise(2));
                            return true;
                        }
                    }
                    _session.RemoveScenery(cell);
                }
            }
            _session.ReplaceHand(Blank);
            return false;
        }

        private static Tile WithTracks(params CellEdge[] tracks)
        {
            var edges = new EdgeType[CellEdges.Count];
            for (int i = 0; i < edges.Length; i++)
            {
                edges[i] = Array.IndexOf(tracks, (CellEdge)i) >= 0 ? EdgeType.Track : EdgeType.Neutral;
            }
            return new Tile(edges[0], edges[1], edges[2], edges[3], edges[4]);
        }

        private static CellEdge DirectionTo(CellCoord from, CellCoord to)
        {
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (from.Neighbor((CellEdge)i) == to)
                {
                    return (CellEdge)i;
                }
            }
            throw new InvalidOperationException("Hücreler komşu değil.");
        }

        private bool CanPlaceSomeRotation(CellCoord cell, Tile tile)
        {
            for (int r = 0; r < CellEdges.Count; r++)
            {
                if (_session.Map.CheckPlacement(cell, tile.RotatedClockwise(r)) == PlacementResult.Ok)
                {
                    return true;
                }
            }
            return false;
        }

        private void SetFocus(CellCoord cell)
        {
            Focus = cell;
            HasFocus = true;
        }

        /// <summary>Sahne için aday boş hücreler: haritanın kenarındakiler, başlangıca yakından uzağa.</summary>
        public IEnumerable<CellCoord> CandidateCells()
        {
            CellMap map = _session.Map;
            var distance = new Dictionary<CellCoord, int> { [map.StartCell] = 0 };
            var queue = new Queue<CellCoord>();
            queue.Enqueue(map.StartCell);
            var frontier = new List<(CellCoord cell, int d)>();
            while (queue.Count > 0)
            {
                CellCoord cell = queue.Dequeue();
                int d = distance[cell];
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    CellCoord n = cell.Neighbor((CellEdge)i);
                    if (distance.ContainsKey(n))
                    {
                        continue;
                    }
                    distance[n] = d + 1;
                    if (map.IsOccupied(n))
                    {
                        queue.Enqueue(n);
                    }
                    else
                    {
                        frontier.Add((n, d + 1));
                    }
                }
            }
            frontier.Sort((a, b) => a.d != b.d ? a.d.CompareTo(b.d) : a.cell.CompareTo(b.cell));
            foreach ((CellCoord cell, int _) in frontier)
            {
                yield return cell;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// İlk oyunun dersleri (Ege, 2026-11-25: "tutorial = ilk oyun"; claude/Arastirma/2026-11-25-tutorial-arastirma.md).
    /// Sıra yoktur: her ders yeri gelince görünür, oyuncu yapınca öğrenilmiş sayılır.
    /// </summary>
    public enum TutorialStep
    {
        /// <summary>Şu an gösterilen ders yok.</summary>
        None = 0,
        Place = 1,
        Match = 2,
        Rotate = 3,
        Turn = 4,
        Quest = 5,
        Perfect = 6,
    }

    /// <summary>Ders kartında çizilen fare hareketi.</summary>
    public enum TutorialControl
    {
        None = 0,
        LeftClick = 1,
        RightClick = 2,
        MiddleDrag = 3,
    }

    /// <summary>
    /// Sonlu, sırası senaryodan gelen deste (testler): sıradaki karolar değiştirilebilir (<see cref="SetUpcoming"/>).
    /// Ödül karoları ve dolgu beyaz karodur. Yalnızca ücretsiz alta gönderme.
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
    /// Tutorial = ilk oyun (Ege, 2026-11-25; araştırma: Dorfromantik ayrı bir ders yerine oyunun kendisinde, yeri gelince
    /// öğretir). Ayrı bir oturum, haritaya kendiliğinden konan karo ya da kendi kendine dönen kamera yoktur: oyuncu
    /// gerçek ilk oyununu (Globle 1) oynar, dersler olay olunca tek satır ve fare/tuş çizimiyle görünür.
    /// <list type="bullet">
    /// <item>Place: oyun başında, ilk karo konana dek.</item>
    /// <item>Match: ilk karodan sonra, renkler ilk kez eşleşene dek.</item>
    /// <item>Rotate: elde renkli kenar varken, oyuncu ilk kez döndürene dek.</item>
    /// <item>Turn: üç karodan sonra, oyuncu gezegeni ilk kez çevirene dek.</item>
    /// <item>Quest: ilk görev haritadayken (ya da elde), ilk görev bitene dek; öbürlerinin önüne geçer.</item>
    /// <item>Perfect: elde bir deliğe beş kenarıyla uyan karo varken (isteğe bağlı ders, bitirme şartı değil).</item>
    /// </list>
    /// Her kart okunmalı (<see cref="Acknowledge"/>) ve ders o kart açıkken yapılmalı; önceden yapılan şey dersi atlatmaz. Öğrenilenler saklanır
    /// (<see cref="LearnedMask"/>): ilk oyun dersler bitmeden biterse sonraki oyun kalanlarla sürer. İlk birkaç el dost
    /// karolarla gelir ve dördüncü karodan sonra bir Büyütme görevi kesin çıkar (<see cref="PrepareHand"/>).
    /// </summary>
    public sealed class Tutorial
    {
        /// <summary>Gezegeni çevirme dersi için gereken çevirme süresi (saniye).</summary>
        public const float TurnSecondsNeeded = 0.8f;

        /// <summary>Çevirme dersinin görünmesi için konmuş karo sayısı (başlangıç hariç).</summary>
        public const int TurnAfterPlacements = 3;

        /// <summary>Kesin çıkan ilk görevin geldiği hamle (bu kadar karo konduktan sonraki el).</summary>
        public const int QuestAtPlacement = 3;

        /// <summary>Bitirme şartı olan dersler (Perfect isteğe bağlı).</summary>
        public static readonly TutorialStep[] Core =
        {
            TutorialStep.Place, TutorialStep.Match, TutorialStep.Rotate, TutorialStep.Turn, TutorialStep.Quest,
        };

        private static readonly Tile Neutral = Tile.Uniform(EdgeType.Neutral);

        /// <summary>
        /// İlk ellerin dost karoları: renkler kolay eşleşsin, döndürünce uysun; dördüncü el kare görevli karo, ardından
        /// görevi büyütecek kareler.
        /// </summary>
        public static readonly Tile[] FriendlyHands =
        {
            new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral),
            new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Triangle, EdgeType.Neutral, EdgeType.Neutral),
            new Tile(EdgeType.Triangle, EdgeType.Triangle, EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral),
            new Tile(EdgeType.Square, EdgeType.Square, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral),
            new Tile(EdgeType.Square, EdgeType.Square, EdgeType.Square, EdgeType.Neutral, EdgeType.Neutral),
            new Tile(EdgeType.Square, EdgeType.Square, EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral),
        };

        private readonly PlacementSession _session;
        private float _turned;
        private int _preparedFor = -1;

        public Tutorial(PlacementSession session, int learnedMask = 0)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            LearnedMask = learnedMask;
            Refresh();
        }

        /// <summary>Öğrenilen derslerin bit maskesi (1 &lt;&lt; ders); saklanır.</summary>
        public int LearnedMask { get; private set; }

        /// <summary>Şu an gösterilen ders; yoksa None.</summary>
        public TutorialStep Step { get; private set; }

        /// <summary>Dersin hedef hücresi (Perfect: delik); yoksa false. Kamera oraya kendiliğinden dönmez, yalnızca halka.</summary>
        public bool HasFocus { get; private set; }

        public CellCoord Focus { get; private set; }

        /// <summary>Gösterilen ders değişti.</summary>
        public event Action<TutorialStep> StepChanged;

        /// <summary>Bir ders öğrenildi (görünüm ✓ gösterir, ayar saklanır).</summary>
        public event Action<TutorialStep> Learned;

        public bool IsLearned(TutorialStep step) => step != TutorialStep.None && (LearnedMask & (1 << (int)step)) != 0;

        /// <summary>Bitirme şartı olan bütün dersler öğrenildi.</summary>
        public bool IsFinished
        {
            get
            {
                foreach (TutorialStep step in Core)
                {
                    if (!IsLearned(step))
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        /// <summary>Gezegeni çevirmeyi öğrendi mi (hatırlatma sayacı için).</summary>
        public bool LearnedTurn => IsLearned(TutorialStep.Turn);

        /// <summary>Görev elde ama haritada henüz görev yok: önce karoyu koy (görev dersinin ilk hâli).</summary>
        public const string QuestInHandText = "This tile has a little wish";

        /// <summary>Görev elde iken ikinci satır.</summary>
        public const string QuestInHandSubText = "Place it anywhere you like";

        private bool QuestOnlyInHand => Step == TutorialStep.Quest && _session.Quests != null && _session.Quests.OpenQuests.Count == 0;

        /// <summary>Kartın satırı (≤ 40 harf); ders yoksa boş.</summary>
        public string Line1 => QuestOnlyInHand ? QuestInHandText
            : Step == TutorialStep.Quest && TryGetMapQuest(out Quest quest) ? QuestText(quest)
            : Text(Step);

        /// <summary>Kartın küçük ikinci satırı (boş olabilir).</summary>
        public string Line2 => QuestOnlyInHand ? QuestInHandSub()
            : Step == TutorialStep.Quest && TryGetMapQuest(out Quest quest) ? QuestSubText(_session.Quests.ProgressNow(_session.Map, quest), quest.Target)
            : SubText(Step);

        /// <summary>
        /// Haritadaki görevin satırı: hangi renk alanı, kaça (oynanış turu, 2026-11-26: "this patch to the number" hangi
        /// alan, hangi sayı belli değildi). Örnek: "Quest: grow this square patch to 9".
        /// </summary>
        public static string QuestText(Quest quest)
        {
            string name = ShapeName(quest.Type);
            return quest.Kind == QuestKind.Grow && name.Length > 0 && quest.Target > 0
                ? "Let this " + name + " patch grow to " + quest.Target
                : Text(TutorialStep.Quest);
        }

        /// <summary>Haritadaki görevin ikinci satırı: şimdiki ilerleme. Örnek: "3/9 sides so far · add tiles to it".</summary>
        public static string QuestSubText(int progress, int target)
        {
            // Büyütme kenar sayar, karo değil (görsel tur, 2026-11-29: "9" karo sanılıyordu).
            return target > 0 ? progress + "/" + target + " sides so far · add tiles to it" : SubText(TutorialStep.Quest);
        }

        // Görev elde: hangi renk alanı, kaça ("Place it, then its square patch can grow").
        private string QuestInHandSub()
        {
            QuestBook quests = _session.Quests;
            if (quests != null && quests.TryGetHandQuest(out Quest quest) && quest.Kind == QuestKind.Grow
                && ShapeName(quest.Type).Length > 0 && quest.Target > 0)
            {
                return "It wants a " + ShapeName(quest.Type) + " patch of " + quest.Target + " sides";
            }
            return QuestInHandSubText;
        }

        /// <summary>Kenar türünün oyuncuya görünen adı (sembolün adı); renkli değilse boş.</summary>
        public static string ShapeName(EdgeType type)
        {
            switch (type)
            {
                case EdgeType.Circle: return "circle";
                case EdgeType.Triangle: return "triangle";
                case EdgeType.Square: return "square";
                case EdgeType.Cross: return "plus";
                default: return string.Empty;
            }
        }

        // Haritadaki ilk açık görev (derslerde tek görev vardır).
        private bool TryGetMapQuest(out Quest quest)
        {
            QuestBook quests = _session.Quests;
            if (quests != null)
            {
                foreach (Quest open in quests.OpenQuests)
                {
                    if (open.IsOnMap)
                    {
                        quest = open;
                        return true;
                    }
                }
            }
            quest = default;
            return false;
        }

        /// <summary>
        /// Kutuda gösterilecek sıradaki karo: dost eller sürerken onlar (el koyunca dost karoyla değiştirilir), sonra
        /// destenin sıradakileri. Her hamle desteden bir karo çeker; dost karo yalnızca onun yerini alır.
        /// </summary>
        public bool TryPeekUpcoming(int offset, out Tile tile)
        {
            if (!_session.TryPeekNext(offset, out tile))
            {
                return false;
            }
            int index = _session.PlacedCount + 1 + offset;
            if (!IsFinished && index < FriendlyHands.Length)
            {
                tile = FriendlyHands[index];
            }
            return true;
        }

        public static string Text(TutorialStep step)
        {
            // Kısa, büyük yazılır (Ege, 2026-12-08: "tutorial'ı daha iyi anlatıp başlangıcı netleştirelim"). İlk kart
            // oyunun amacını söyler; karo ekonomisi (kusursuz ve görev karo verir) Match ve Quest kartlarının ikinci satırında.
            // 2026-12-09 (Ege: "tutorial çok sert ... çok daha chill, ve sakin anlat"): emir yerine davet; sınır, bedel ve
            // sayı yok. Kurallar yine aynı sırayla gelir.
            switch (step)
            {
                case TutorialStep.Place: return "Hello! Fill this little planet";
                case TutorialStep.Match: return "Colors like their own color";
                case TutorialStep.Rotate: return "You can turn your tile";
                case TutorialStep.Turn: return "Have a look around";
                case TutorialStep.Quest: return "This tile has a little wish";
                case TutorialStep.Perfect: return "Your tile fits this hole";
                default: return string.Empty;
            }
        }

        public static string SubText(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.Place: return "Click any spot next to a tile · no rush";
                case TutorialStep.Match: return "Put a color next to the same color";
                case TutorialStep.Rotate: return "Right click or Q E until colors meet";
                case TutorialStep.Turn: return "Drag or W A S D to spin the planet";
                case TutorialStep.Quest: return "Grant it and get a few extra tiles";
                case TutorialStep.Perfect: return "Match all 5 sides for a free tile";
                default: return string.Empty;
            }
        }

        /// <summary>Dersler bitince verilen yedek karo (Ege, 2026-12-08: ilk gezegen rahat kaplansın).</summary>
        public const int FinishBonusTiles = 5;

        /// <summary>Dersin fare hareketi (kartta çizilir).</summary>
        public TutorialControl Control
        {
            get
            {
                switch (Step)
                {
                    case TutorialStep.Place: return TutorialControl.LeftClick;
                    case TutorialStep.Rotate: return TutorialControl.RightClick;
                    case TutorialStep.Turn: return TutorialControl.MiddleDrag;
                    default: return TutorialControl.None;
                }
            }
        }

        /// <summary>Dersin tuşları, boşlukla ayrılmış; yoksa boş.</summary>
        public string ControlKeys
        {
            get
            {
                switch (Step)
                {
                    case TutorialStep.Rotate: return "Q E";
                    case TutorialStep.Turn: return "W A S D";
                    default: return string.Empty;
                }
            }
        }

        // ---------- Olaylar ----------

        /// <summary>Bir hamle bitti: öğrenilenler işaretlenir, sıradaki el hazırlanır, gösterilen ders yenilenir.</summary>
        public void OnPlaced(MoveReport report)
        {
            if (report == null)
            {
                return;
            }
            LearnIfShown(TutorialStep.Place);
            if (HasColorMatch(report))
            {
                LearnIfShown(TutorialStep.Match);
            }
            if (report.TilesGained > 0)
            {
                LearnIfShown(TutorialStep.Perfect);
            }
            if (report.CompletedQuests.Count > 0)
            {
                LearnIfShown(TutorialStep.Quest);
            }
            PrepareHand();
            Refresh();
        }

        /// <summary>Oyuncu eldeki karoyu döndürdü.</summary>
        public void OnRotated()
        {
            LearnIfShown(TutorialStep.Rotate);
            Refresh();
        }

        /// <summary>Oyuncu gezegeni çevirdi (saniye cinsinden çevirme girdisi).</summary>
        public void OnTurned(float seconds)
        {
            if (Step != TutorialStep.Turn || _readStep != TutorialStep.Turn)
            {
                return; // yalnızca okunmuş çevirme dersi sırasında sayılır
            }
            _turned += seconds;
            if (_turned >= TurnSecondsNeeded)
            {
                LearnIfShown(TutorialStep.Turn);
                Refresh();
            }
        }

        /// <summary>Hamle geri alındı ya da karo alta gönderildi: el değişti, ders yenilenir.</summary>
        public void OnHandChanged()
        {
            PrepareHand(); // alta gönderince gelen yıldız da dost karoya döner
            Refresh();
        }

        // ---------- El hazırlığı ----------

        /// <summary>
        /// İlk elleri dost karolarla değiştirir (<see cref="FriendlyHands"/>); <see cref="QuestAtPlacement"/> karodan
        /// sonraki ele bir Büyütme görevi iliştirir. Her el bir kez hazırlanır; dersleri bitmiş oyuncuda bir şey yapmaz.
        /// </summary>
        public void PrepareHand()
        {
            int placed = _session.PlacedCount;
            // Dersler sürerken yıldız karo gelmez (Ege, 2026-12-08: anlatılmamış kural kafa karıştırıyordu); yıldız ilk
            // geldiğinde oyun içi ipucu kendini anlatır (HintCoach.Tip.Chameleon).
            if (!IsFinished && _session.HasHand && _session.Hand.IsAdaptive)
            {
                _session.ReplaceHand(FriendlyHands[(placed + 1) % FriendlyHands.Length]);
            }
            if (IsFinished || !_session.HasHand || placed >= FriendlyHands.Length || placed == _preparedFor)
            {
                return;
            }
            _preparedFor = placed;
            if (placed == QuestAtPlacement && !IsLearned(TutorialStep.Quest))
            {
                _session.Quests?.ScriptNext(3);
            }
            _session.ReplaceHand(FriendlyHands[placed]);
        }

        // ---------- Gösterilen ders ----------

        /// <summary>Şu an hangi dersin görüneceğini yeniden hesaplar (el, harita, öğrenilenler).</summary>
        public void Refresh()
        {
            TutorialStep next = Choose(out CellCoord focus, out bool hasFocus);
            bool focusMoved = hasFocus != HasFocus || (hasFocus && !focus.Equals(Focus));
            HasFocus = hasFocus;
            Focus = focus;
            if (next != Step)
            {
                Step = next;
                StepChanged?.Invoke(Step);
            }
            else if (focusMoved)
            {
                FocusChanged?.Invoke();
            }
        }

        /// <summary>Ders aynı kaldı ama hedef halkası yer değiştirdi ya da kalktı.</summary>
        public event Action FocusChanged;

        private TutorialStep Choose(out CellCoord focus, out bool hasFocus)
        {
            focus = default;
            hasFocus = false;
            if (_session.IsOver || !_session.HasHand)
            {
                return TutorialStep.None;
            }
            if (!IsLearned(TutorialStep.Place))
            {
                return TutorialStep.Place;
            }
            if (!IsLearned(TutorialStep.Quest) && HasQuest())
            {
                // Görev haritadaysa halka görevin karosunda: "this patch" hangisi belli olsun.
                if (TryGetMapQuest(out Quest quest))
                {
                    focus = quest.Cell;
                    hasFocus = true;
                }
                return TutorialStep.Quest;
            }
            if (!IsLearned(TutorialStep.Perfect) && HandFitsAHole(_session, out CellCoord hole))
            {
                focus = hole;
                hasFocus = true;
                return TutorialStep.Perfect;
            }
            if (!IsLearned(TutorialStep.Match))
            {
                // Halka, eldeki karonun bir rengi aynı renge değecek bir hücrede (oynanış turu, 2026-11-26: nereye
                // koyunca eşleşeceği görünmüyordu).
                if (FindColorMatch(_session, out CellCoord spot))
                {
                    focus = spot;
                    hasFocus = true;
                }
                return TutorialStep.Match;
            }
            if (!IsLearned(TutorialStep.Rotate) && HandHasColor())
            {
                return TutorialStep.Rotate;
            }
            if (!IsLearned(TutorialStep.Turn) && _session.PlacedCount >= TurnAfterPlacements)
            {
                return TutorialStep.Turn;
            }
            return TutorialStep.None;
        }


        // ---------- Okuma ve uygulama (Ege, 2026-12-09: "her anlatılan cümlenin okunduğundan ve uygulandığından emin
        // ol") ----------

        private string _readLine;
        private TutorialStep _readStep = TutorialStep.None; // en son okunan kartın dersi

        /// <summary>
        /// Gösterilen satır okundu mu: oyuncu kartı onayladı (<see cref="Acknowledge"/>). Satır değişince (yeni ders ya da
        /// görev karosu haritaya kondu) yeniden okunmalı. Ders yokken okunmuş sayılır.
        /// </summary>
        public bool IsRead => Step == TutorialStep.None || _readLine == Line1;

        /// <summary>Oyuncu gösterilen kartı okudu (tıkladı ya da tuşa bastı): ders artık uygulanabilir.</summary>
        public void Acknowledge()
        {
            _readLine = Line1;
            _readStep = Step;
        }

        // Ders yalnızca kartı okunmuşken ve gösterilirken yapılırsa öğrenilir: önceden ya da başka kart açıkken yapılan
        // şey sayılmaz (sonra kendi kartı gelir ve oyuncu onu da okuyup yapar).
        private void LearnIfShown(TutorialStep step)
        {
            if (Step == step && _readStep == step)
            {
                Learn(step);
            }
        }

        private void Learn(TutorialStep step)
        {
            if (IsLearned(step))
            {
                return;
            }
            LearnedMask |= 1 << (int)step;
            Learned?.Invoke(step);
        }

        private bool HasQuest()
        {
            QuestBook quests = _session.Quests;
            return quests != null && (quests.OpenQuests.Count > 0 || quests.TryGetHandQuest(out _));
        }

        private bool HandHasColor()
        {
            Tile hand = _session.Hand;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                EdgeType type = hand[(CellEdge)i];
                if (type != EdgeType.Neutral && type != EdgeType.Track && type != EdgeType.Adaptive)
                {
                    return true;
                }
            }
            return false;
        }

        // Konan karonun en az bir renkli kenarı komşusundaki aynı renge değiyor mu.
        private bool HasColorMatch(MoveReport report)
        {
            EdgeFit[] fits = _session.Map.GetEdgeFits(report.Cell, report.Placed);
            for (int i = 0; i < CellEdges.Count; i++)
            {
                EdgeType type = report.Placed[(CellEdge)i];
                if (fits[i] == EdgeFit.Match && type != EdgeType.Neutral && type != EdgeType.Track)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Eldeki karonun bir renkli kenarı aynı renge değecek bir hücre: önce şimdiki dönüşüyle (döndürmeden olsun),
        /// yoksa herhangi bir dönüşüyle. Yoksa false.
        /// </summary>
        public static bool FindColorMatch(PlacementSession session, out CellCoord spot)
        {
            spot = default;
            if (!session.HasHand)
            {
                return false;
            }
            Tile hand = session.Hand;
            for (int r = 0; r < CellEdges.Count; r++)
            {
                Tile turned = hand.RotatedClockwise(r);
                foreach (CellCoord cell in session.Map.GetFrontierSorted())
                {
                    if (session.Map.CheckPlacement(cell, turned) != PlacementResult.Ok)
                    {
                        continue;
                    }
                    EdgeFit[] fits = session.Map.GetEdgeFits(cell, turned);
                    for (int i = 0; i < CellEdges.Count; i++)
                    {
                        EdgeType type = turned[(CellEdge)i];
                        if (fits[i] == EdgeFit.Match && type != EdgeType.Neutral && type != EdgeType.Track && type != EdgeType.Adaptive)
                        {
                            spot = cell;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>Eldeki karo (bir dönüşüyle) beş komşusu dolu bir hücreye her kenarıyla uyuyor mu; uyuyorsa o hücre.</summary>
        public static bool HandFitsAHole(PlacementSession session, out CellCoord hole)
        {
            hole = default;
            Tile hand = session.Hand;
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                if (session.Map.OccupiedNeighborCount(cell) < CellEdges.Count)
                {
                    continue;
                }
                for (int r = 0; r < CellEdges.Count; r++)
                {
                    Tile turned = hand.RotatedClockwise(r);
                    if (session.Map.CheckPlacement(cell, turned) != PlacementResult.Ok)
                    {
                        continue;
                    }
                    bool all = true;
                    foreach (EdgeFit fit in session.Map.GetEdgeFits(cell, turned))
                    {
                        all &= fit == EdgeFit.Match;
                    }
                    if (all)
                    {
                        hole = cell;
                        return true;
                    }
                }
            }
            return false;
        }
    }
}

using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>Bir yerleştirmenin sonucu (Backlog M1-4: "sonuç olaylarla bildirilir").</summary>
    public sealed class MoveReport
    {
        public MoveReport(CellCoord cell, Tile placed, IReadOnlyList<CellCoord> perfectCells, int tilesGained, bool endedGame,
            IReadOnlyList<Quest> completedQuests = null, int questTilesGained = 0, IReadOnlyList<Quest> droppedQuests = null,
            int pointsGained = 0)
        {
            PointsGained = pointsGained;
            Cell = cell;
            Placed = placed;
            PerfectCells = perfectCells;
            TilesGained = tilesGained;
            EndedGame = endedGame;
            CompletedQuests = completedQuests ?? Array.Empty<Quest>();
            QuestTilesGained = questTilesGained;
            DroppedQuests = droppedQuests ?? Array.Empty<Quest>();
        }

        /// <summary>Bu hamlenin kazandırdığı puan (yerleştirme, kenarlar, kusursuz hücreler ve görevler).</summary>
        public int PointsGained { get; }

        /// <summary>Bu hamleyle grubu hedefe ulaşmadan kapandığı için düşen görevler.</summary>
        public IReadOnlyList<Quest> DroppedQuests { get; }

        /// <summary>Bu hamleyle tamamlanan görevler (Backlog M3-1).</summary>
        public IReadOnlyList<Quest> CompletedQuests { get; }

        /// <summary>Bu hamlede görevlerden desteye eklenen karo sayısı.</summary>
        public int QuestTilesGained { get; }

        /// <summary>Karonun konduğu hücre.</summary>
        public CellCoord Cell { get; }

        /// <summary>Konan karo (dönüşü uygulanmış haliyle).</summary>
        public Tile Placed { get; }

        /// <summary>Bu hamleyle kusursuz olan hücreler (yeni karo ya da komşuları); her biri bir kez ödül verir.</summary>
        public IReadOnlyList<CellCoord> PerfectCells { get; }

        /// <summary>Bu hamlede desteye eklenen karo sayısı.</summary>
        public int TilesGained { get; }

        /// <summary>Bu hamleyle oyun bitti mi (deste ve el boşaldı).</summary>
        public bool EndedGame { get; }
    }

    /// <summary>Geri alınabilir eylem türü (Backlog M1-6).</summary>
    public enum UndoKind
    {
        /// <summary>Karo yerleştirme.</summary>
        Place = 0,

        /// <summary>Eldeki karoyu destenin altına gönderme (Backlog M1-7).</summary>
        SendToBottom = 1,
    }

    /// <summary>Bir alta göndermenin sonucu.</summary>
    public sealed class SendReport
    {
        public SendReport(Tile sent, bool paid, Tile removed)
        {
            Sent = sent;
            Paid = paid;
            Removed = removed;
        }

        /// <summary>Destenin altına giden karo (döndürülmemiş, desteden geldiği haliyle).</summary>
        public Tile Sent { get; }

        /// <summary>Ücretli mi: bedel olarak bir karo oyundan çıktı (<see cref="Removed"/>).</summary>
        public bool Paid { get; }

        /// <summary>Bedel olarak çıkan karo (en alttaki, alta gönderilmemiş karo); ücretsizde anlamsız.</summary>
        public Tile Removed { get; }
    }

    /// <summary>Bir geri almanın sonucu: hangi eylem geri alındı ve görünümün neyi yenilemesi gerektiği.</summary>
    public sealed class UndoReport
    {
        public UndoReport(UndoKind kind, CellCoord cell, IReadOnlyList<CellCoord> revokedPerfectCells, int tilesRevoked)
        {
            Kind = kind;
            Cell = cell;
            RevokedPerfectCells = revokedPerfectCells;
            TilesRevoked = tilesRevoked;
        }

        public UndoKind Kind { get; }

        /// <summary>Boşalan hücre; yalnızca <see cref="HasCell"/> true ise (yerleştirme) anlamlıdır.</summary>
        public CellCoord Cell { get; }

        /// <summary>Geri alınan eylem bir hücreyi boşalttı mı (yalnızca yerleştirme).</summary>
        public bool HasCell => Kind == UndoKind.Place;

        /// <summary>Kusursuzluk ödülü geri alınan hücreler.</summary>
        public IReadOnlyList<CellCoord> RevokedPerfectCells { get; }

        /// <summary>Desteden geri çıkan ödül karosu sayısı (kusursuz ve görev ödülleri).</summary>
        public int TilesRevoked { get; }
    }

    /// <summary>
    /// Oyun oturumu (Backlog M1-3, M1-4): harita, deste, eldeki karo ve dönüşü, kusursuz yerleştirme ödülleri ve oyun
    /// sonu. Oyuncunun eylemleri: eldeki karoyu döndürmek, bir hücreye koymak ve oyunu bitirmek. Hamle tek komutla
    /// (<see cref="TryPlaceHand"/>) girer; sonuç <see cref="MoveCompleted"/> ve <see cref="GameEnded"/> olaylarıyla
    /// bildirilir. Kural kararını harita verir. Oyuncu karoyu koymak yerine destenin altına gönderebilir
    /// (<see cref="TrySendHandToBottom"/>, Backlog M1-7). Son eylem bir kez geri alınabilir (<see cref="TryUndo"/>, Backlog M1-6).
    /// Görevler (<see cref="Quests"/>, Backlog M3-1) karo ele gelince doğar, konunca bloğa bağlanır; ihtiyaçlar konmadan
    /// önizlenebilir (<see cref="TryPreviewNeeds"/>, Backlog M2-5).
    /// </summary>
    public sealed class PlacementSession
    {
        /// <summary>Kusursuz yerleştirmenin ödülü (GDD 9).</summary>
        public const int PerfectReward = 1;

        private readonly ITileSource _source;
        private readonly HashSet<CellCoord> _rewarded = new HashSet<CellCoord>();
        private readonly EdgeFit[] _scratch = new EdgeFit[CellEdges.Count];
        private readonly EdgeFit[] _fits = new EdgeFit[CellEdges.Count];
        private Tile _drawn;
        private int _rotation;
        private readonly List<UndoRecord> _undos = new List<UndoRecord>();

        /// <summary>Geri alınabilecek en çok adım (QoL, Ege 2026-12-07; önce 1).</summary>
        public const int UndoDepth = 3;

        // Yeni eylemin geri alma kaydı; en eskisi derinliği aşınca düşer.
        private void PushUndo(UndoRecord record)
        {
            _undos.Add(record);
            if (_undos.Count > UndoDepth)
            {
                _undos.RemoveAt(0);
            }
        }

        /// <summary>
        /// Oturumun haritası dışındaki bütün değişebilir durumu (gözden geçirme D4: geri alma tek yerde). Harita kendi
        /// günlüğüyle geri alınır (<see cref="CellMap.TryRemove"/>); kusursuz ödüllü hücreler eyleme özgü listede tutulur.
        /// </summary>
        private readonly struct Checkpoint
        {
            public Checkpoint(PlacementSession s)
            {
                Drawn = s._drawn;
                Rotation = s._rotation;
                HasHand = s.HasHand;
                Source = s._source.SaveState();
                Quests = s.Quests?.Save();
                PlacedCount = s.PlacedCount;
                TilesGained = s.TilesGained;
                QuestTilesGained = s.QuestTilesGained;
                FreeSendsLeft = s.FreeSendsLeft;
                Points = s.Points;
            }

            public int Points { get; }
            public Tile Drawn { get; }
            public int Rotation { get; }
            public bool HasHand { get; }
            public TileSourceState Source { get; }
            public QuestBook.State Quests { get; }
            public int PlacedCount { get; }
            public int TilesGained { get; }
            public int QuestTilesGained { get; }
            public int FreeSendsLeft { get; }

            public void RestoreInto(PlacementSession s)
            {
                s._drawn = Drawn;
                s._rotation = Rotation;
                s.HasHand = HasHand;
                s._source.RestoreState(Source);
                if (s.Quests != null)
                {
                    s.Quests.Restore(Quests);
                }
                s.PlacedCount = PlacedCount;
                s.TilesGained = TilesGained;
                s.QuestTilesGained = QuestTilesGained;
                s.FreeSendsLeft = FreeSendsLeft;
                s.Points = Points;
            }
        }

        /// <summary>Son eylemi geri almak için: eylemden önceki durum, eylemin türü ve haritadaki izi.</summary>
        private sealed class UndoRecord
        {
            public UndoKind Kind;
            public Checkpoint Before;
            public CellCoord Cell;
            public CellCoord[] RewardedCells;
        }

        /// <param name="source">Karo kaynağı (deste).</param>
        /// <param name="freeSends">Oyun başına ücretsiz alta gönderme hakkı (GDD: 5).</param>
        /// <param name="energyPercent">Enerjili grubun üretim çarpanı, yüzde (GDD: 200 = ×2).</param>
        /// <param name="quests">Görev kuralları (Backlog M3-1); null ise görev gelmez (testler ve deneme).</param>
        /// <summary>
        /// Gerçek oyun: oyun ayarlarının tamamı ve tohumla kurulmuş deste, alta gönderme hakkı, enerji çarpanı ve görevler
        /// (gözden geçirme D9: ayarlar oturuma parça parça geçmesin). Denetleyici, bot simülasyonu ve QA bunu kullanır.
        /// </summary>
        public static PlacementSession ForGame(GameConfig config, int seed)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            return new PlacementSession(new TileDeck(seed, config), config.FreeSends, config.EnergyPercent,
                QuestRules.From(config, seed), Planet.Get(config.PlanetSize), config.PlanetBonusPercent, config.HoleNeighbors);
        }

        /// <param name="planet">Gezegen; null ise varsayılan (96 hücre).</param>
        /// <param name="planetBonusPercent">Gezegen tamamen kaplanınca skor çarpanı, yüzde (150 = ×1,5).</param>
        public PlacementSession(ITileSource source, int freeSends = GameConfig.DefaultFreeSends,
            int energyPercent = GameConfig.DefaultEnergyPercent, QuestRules quests = null, Planet planet = null,
            int planetBonusPercent = GameConfig.DefaultPlanetBonusPercent, int holeNeighbors = CellMap.DefaultHoleNeighbors)
        {
            PlanetBonusPercent = planetBonusPercent;
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }
            GameConfig.ValidateEnergyPercent(energyPercent, nameof(energyPercent));
            EnergyPercent = energyPercent;
            if (freeSends < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(freeSends), freeSends, "Alta gönderme hakkı negatif olamaz.");
            }
            _source = source;
            FreeSendsLeft = freeSends;
            Quests = quests == null ? null : new QuestBook(quests);
            Map = new CellMap(planet ?? Planet.Get(Planet.DefaultSize), holeNeighbors);
            Draw();
            if (!HasHand)
            {
                IsOver = true; // boş desteyle başlayan oyun hemen biter
            }
        }

        /// <summary>Her başarılı yerleştirmeden sonra.</summary>
        public event Action<MoveReport> MoveCompleted;

        /// <summary>Eldeki karo destenin altına gönderildikten sonra (yeni karo ele gelmiştir).</summary>
        public event Action<SendReport> HandSentToBottom;

        /// <summary>Bir eylem geri alındıktan sonra. Çağrıldığında oturum zaten geri alınmış durumdadır.</summary>
        public event Action<UndoReport> MoveUndone;

        /// <summary>
        /// Oyun bittiğinde (deste ve el boşaldı ya da oyuncu bitirdi); skorla birlikte. Bir kez çağrılır. Çağrıldığında
        /// <see cref="IsOver"/> zaten true'dur. Boş desteyle kurulan oturum baştan bitmiştir ve olay çağrılmaz.
        /// </summary>
        public event Action<int> GameEnded;

        /// <summary>Harita; başlangıç karosuyla başlar.</summary>
        public CellMap Map { get; }

        /// <summary>Elde karo var mı. Deste bitince ya da oyun bitince false olur.</summary>
        public bool HasHand { get; private set; }

        /// <summary>Oyun bitti mi. Bittikten sonra hiçbir eylem durumu değiştirmez.</summary>
        public bool IsOver { get; private set; }

        /// <summary>Destede kalan karo sayısı (eldeki karo hariç); sınırsız kaynakta <see cref="TileSources.Unlimited"/>.</summary>
        public int DeckRemaining => _source.Remaining;

        /// <summary>
        /// Oyuncunun koyabileceği karo sayısı: destede kalanlar ve eldeki karo. Oyun başında başlangıç destesine
        /// eşittir (GDD: 40); arayüzdeki "kalan karo" bu sayıdır. Sınırsız kaynakta <see cref="TileSources.Unlimited"/>.
        /// </summary>
        public int TilesLeft => DeckRemaining == TileSources.Unlimited
            ? TileSources.Unlimited
            : DeckRemaining + (HasHand ? 1 : 0);

        /// <summary>Eldeki karonun saat yönünde kaç adım döndürüldüğü (0–5).</summary>
        public int HandRotation => _rotation;

        /// <summary>Eldeki karo, dönüşü uygulanmış haliyle. Elde karo yoksa InvalidOperationException fırlatır.</summary>
        public Tile Hand
        {
            get
            {
                if (!HasHand)
                {
                    throw new InvalidOperationException("Elde karo yok; deste bitti ya da oyun sona erdi.");
                }
                return _drawn.RotatedClockwise(_rotation);
            }
        }

        /// <summary>Oyuncunun yerleştirdiği karo sayısı (başlangıç karosu hariç).</summary>
        public int PlacedCount { get; private set; }

        /// <summary>Şimdiye kadar kusursuz olan karo sayısı.</summary>
        public int PerfectCount => _rewarded.Count;

        /// <summary>Kusursuz yerleştirmelerle kazanılan toplam karo.</summary>
        public int TilesGained { get; private set; }

        /// <summary>
        /// Şimdiki skor (Ege'nin kararı, 2026-11-19; kural sürümü 11): biriken puan (<see cref="Points"/>); gezegen
        /// tamamen kaplandıysa <see cref="PlanetBonusPercent"/> ile çarpılır (aşağı yuvarlanır).
        /// </summary>
        public int Score => ScoreRules.WithPlanetBonus(Points, Map, PlanetBonusPercent);

        /// <summary>Gezegen bonusu öncesi skor: biriken puan.</summary>
        public int BaseScore => Points;

        /// <summary>
        /// Biriken puan: her karo <see cref="ScoreRules.TilePoints"/>, değen kenarlar, kusursuz hücreler ve tamamlanan
        /// görevler (<see cref="ScoreRules"/>). Geri almayla geri döner.
        /// </summary>
        public int Points { get; private set; }

        /// <summary>Dört ihtiyacın en düşüğü (gösterge; kural sürümü 10'a kadar skor buydu).</summary>
        public int MinNeed => ScoreRules.Min(NeedValues());

        /// <summary>Gezegen tamamen kaplanınca skor çarpanı, yüzde.</summary>
        public int PlanetBonusPercent { get; }

        /// <summary>Enerjili grubun üretim çarpanı, yüzde (200 = ×2).</summary>
        public int EnergyPercent { get; }

        /// <summary>
        /// Dört ihtiyacın değeri (Daire, Üçgen, Kare, Artı; <see cref="ScoreRules.Needs"/> sırasıyla): o tipteki
        /// grupların üretimleri toplamı. Yalnızca bir eylem (yerleştirme ya da geri alma) değiştirir.
        /// </summary>
        public int[] NeedValues() => ScoreRules.NeedValues(Map, EnergyPercent);

        /// <summary>
        /// Kusursuz önizlemesi (UX turu; Dorfromantik'in "koymadan önce gör" döngüsü): eldeki karo (şimdiki dönüşüyle)
        /// hücreye konsaydı kaç kenarı komşusuyla uyardı ve kaç hücre kusursuz olup desteye karo kazandırırdı (yeni karo
        /// ve ödülü henüz verilmemiş komşuları). Harita değişmez. Elde karo yoksa ya da oraya konamıyorsa false.
        /// </summary>
        public bool TryPreviewPlacement(CellCoord cell, out PlacementPreview preview)
        {
            return TryPreviewPlacement(cell, out preview, null);
        }

        /// <summary>
        /// Önizleme; <paramref name="finished"/> verilirse bu hamleyle tamamlanacak görevlerin kimlikleri eklenir (eldeki
        /// görev de olabilir). Görevler hamle denenip geri sarılarak bulunur: harita, görevler ve oturum değişmez.
        /// </summary>
        public bool TryPreviewPlacement(CellCoord cell, out PlacementPreview preview, List<int> finished)
        {
            return TryPreviewPlacement(cell, out preview, finished, null);
        }

        /// <summary>
        /// Önizleme; <paramref name="changes"/> verilirse ilerlemesi değişen, tamamlanan ya da bozulan her açık görev eklenir
        /// (Ege, 2026-11-20: rozette artış ve QUEST BREAKER uyarısı). Harita, görevler ve oturum değişmez.
        /// </summary>
        public bool TryPreviewPlacement(CellCoord cell, out PlacementPreview preview, List<int> finished, List<QuestChange> changes)
        {
            preview = default;
            if (!HasHand || IsOver || Map.CheckPlacement(cell, Hand) != PlacementResult.Ok)
            {
                return false;
            }
            Tile hand = Hand;
            var fits = new EdgeFit[CellEdges.Count];
            Map.GetEdgeFits(cell, hand, fits);
            int matches = 0, neighbors = 0;
            foreach (EdgeFit fit in fits)
            {
                if (fit != EdgeFit.Open) neighbors++;
                if (fit == EdgeFit.Match) matches++;
            }
            int perfect = matches == CellEdges.Count ? 1 : 0;
            var neighborFits = new EdgeFit[CellEdges.Count];
            for (int d = 0; d < CellEdges.Count; d++)
            {
                CellCoord neighbor = cell.Neighbor((CellEdge)d);
                if (fits[d] != EdgeFit.Match || _rewarded.Contains(neighbor) || !Map.TryGetTile(neighbor, out Tile tile))
                {
                    continue;
                }
                // Komşunun bu hücreye bakan kenarı şimdi açık; karo konunca uyumu fits[d]'dir (uyum simetrik).
                Map.GetEdgeFits(neighbor, tile, neighborFits);
                bool all = true;
                int toward = (int)CellEdges.Opposite((CellEdge)d);
                for (int k = 0; k < CellEdges.Count && all; k++)
                {
                    all = k == toward || neighborFits[k] == EdgeFit.Match;
                }
                if (all)
                {
                    perfect++;
                }
            }
            PreviewMove(cell, hand, fits, finished, changes, out int questsDone, out int questTiles, out int movePoints,
                out int questsDropped);
            int points = movePoints + perfect * ScoreRules.PerfectPoints;
            preview = new PlacementPreview(matches, neighbors, perfect * PerfectReward, questsDone, questTiles, points, questsDropped);
            return true;
        }

        // Hamle önizlemesi: karo haritaya konur, yerleştirme puanı (enerji ve hat haritaya bağlı) ve görevler değerlendirilir,
        // sonra hepsi geri sarılır (geri almadaki gibi). points: yerleştirme ve görev puanı (kusursuz hariç).
        private void PreviewMove(CellCoord cell, Tile hand, EdgeFit[] fits, List<int> finished, List<QuestChange> changes,
            out int count, out int tiles, out int points, out int dropped)
        {
            count = 0;
            tiles = 0;
            points = 0;
            dropped = 0;
            // Açık görevler ve (istenirse) hamleden önceki ilerlemeleri (karo konmadan ölçülür). İlerleme yalnızca arayüz
            // istediğinde ölçülür; botların önizlemesi hızlı kalsın.
            List<(Quest quest, int before)> open = null;
            if (Quests != null)
            {
                open = new List<(Quest, int)>(Quests.OpenQuests.Count);
                foreach (Quest quest in Quests.OpenQuests)
                {
                    open.Add((quest, changes != null ? Quests.ProgressNow(Map, quest) : 0));
                }
            }
            if (Map.TryPlace(cell, hand) != PlacementResult.Ok)
            {
                return;
            }
            QuestBook.State saved = Quests?.Save();
            try
            {
                Map.TryGetTile(cell, out Tile onMap); // bukalemun karo komşularının tipini aldı
                points = ScoreRules.PlacementPoints(Map, cell, onMap, fits);
                if (Quests == null)
                {
                    return;
                }
                var completed = new List<Quest>();
                var broken = new List<Quest>();
                Quests.OnPlaced(Map, cell, _rotation, PlacedCount);
                // Sonraki ilerleme Settle'dan önce: tamamlanan ve düşen görevler listeden çıkmadan ölçülür.
                var after = new List<int>();
                if (changes != null)
                {
                    foreach ((Quest quest, int _) in open)
                    {
                        after.Add(Quests.ProgressNow(Map, quest));
                    }
                }
                Quests.Settle(Map, completed, broken);
                foreach (Quest quest in completed)
                {
                    tiles += Quests.Rules.RewardFor(quest, PlacedCount + 1);
                    points += ScoreRules.QuestPoints(quest);
                    finished?.Add(quest.Id);
                }
                count = completed.Count;
                // Yalnızca önceden açık olan görevler sayılır (eldeki görev konunca anında düşebilir; bozulan bir şey yok).
                for (int i = 0; i < open.Count; i++)
                {
                    Quest quest = open[i].quest;
                    bool breaks = broken.Exists(q => q.Id == quest.Id);
                    if (breaks)
                    {
                        dropped++;
                    }
                    if (changes == null)
                    {
                        continue;
                    }
                    bool completes = completed.Exists(q => q.Id == quest.Id);
                    if (completes || breaks || after[i] != open[i].before)
                    {
                        changes.Add(new QuestChange(quest.Id, open[i].before, after[i], completes, breaks));
                    }
                }
            }
            finally
            {
                if (Quests != null)
                {
                    Quests.Restore(saved);
                }
                Map.TryRemove(cell);
            }
        }

        /// <summary>
        /// Önizleme (Backlog M2-5): eldeki karo (şimdiki dönüşüyle) hücreye konsaydı dört ihtiyaç ne olurdu. Oturum ve
        /// harita değişmez. Elde karo yoksa ya da oraya konamıyorsa false.
        /// </summary>
        public bool TryPreviewNeeds(CellCoord cell, int[] into)
        {
            return HasHand && !IsOver && ScoreRules.TryPreviewNeeds(Map, cell, Hand, EnergyPercent, into);
        }

        /// <summary>
        /// Son eylem geri alınabilir mi: bir yerleştirme ya da alta gönderme yapılmış, ardından geri alınmamış ve oyun bitmemiş olmalı.
        /// Geri alma tek adımdır; doğal oyun sonu (son karo) ve menüden bitirme kesindir.
        /// </summary>
        public bool CanUndo => _undos.Count > 0 && !IsOver;

        /// <summary>Kaç adım geri alınabilir (0..<see cref="UndoDepth"/>; oyun bittiyse 0). Undo düğmesinde yazar (QoL, 2026-12-08).</summary>
        public int UndoCount => IsOver ? 0 : _undos.Count;

        /// <summary>
        /// Çekmeden, eldeki karodan sonra gelecek karolara bakar (0 = sıradaki). O kadar karo yoksa false. Arayüzdeki
        /// "sıradaki iki karo" için.
        /// </summary>
        public bool TryPeekNext(int offset, out Tile tile) => _source.TryPeek(offset, out tile);

        /// <summary>Görevler (Backlog M3-1); görevsiz oturumda null.</summary>
        public QuestBook Quests { get; }

        /// <summary>Tamamlanan görevlerle kazanılan toplam karo.</summary>
        public int QuestTilesGained { get; private set; }

        /// <summary>Kalan ücretsiz alta gönderme hakkı.</summary>
        public int FreeSendsLeft { get; private set; }

        /// <summary>Şimdi alta göndermenin bedeli (karo): haklar varken 0, bitince 1 (GDD: "−1 karo").</summary>
        public int SendCost => FreeSendsLeft > 0 ? 0 : 1;

        /// <summary>
        /// Alta gönderilebilir mi: elde karo var, oyun sürüyor, deste sınırlı ve destede eldekinden başka ücretsizde en
        /// az 1, ücretlide en az 2 karo ve bedel olabilecek (daha önce alta gönderilmemiş) bir karo var. Karonun
        /// konabilir olup olmadığına bakılmaz.
        /// </summary>
        public bool CanSendToBottom => HasHand && !IsOver && _source.CanSendToBottom(SendCost > 0);

        /// <summary>Deste sınırlı mı (gerçek deste); sınırsız deneme kaynaklarında sayaç ve alta gönderme yoktur.</summary>
        public bool HasFiniteDeck => DeckRemaining != TileSources.Unlimited;

        /// <summary>Hücre kusursuzluk ödülünü almış mı.</summary>
        public bool IsRewarded(CellCoord cell) => _rewarded.Contains(cell);

        /// <summary>
        /// Oturumun durum sürümü: her yerleştirme, geri alma, alta gönderme ve oyun sonunda 1 artar (döndürme haritayı
        /// değiştirmez, saymaz). Görünümler "değişti mi" sorusunu buna sorar (gözden geçirme D5).
        /// </summary>
        public int Version { get; private set; }

        /// <summary>Eldeki karoyu saat yönünde 60° döndürür. Elde karo yoksa bir şey yapmaz.</summary>
        public void RotateHandClockwise()
        {
            if (HasHand)
            {
                _rotation = (_rotation + 1) % CellEdges.Count;
            }
        }

        /// <summary>Eldeki karoyu saat yönünün tersine 60° döndürür. Elde karo yoksa bir şey yapmaz.</summary>
        public void RotateHandCounterClockwise()
        {
            if (HasHand)
            {
                _rotation = (_rotation + CellEdges.Count - 1) % CellEdges.Count;
            }
        }

        /// <summary>
        /// Eldeki karoyu (mevcut dönüşüyle) hücreye koymayı dener. Başarılıysa: yeni karo ve komşuları arasında kusursuz
        /// olanlar bir kez ödül verir (desteye +1), sonra desteden yeni karo ele gelir. Aynı hamlede kazanılan karo bu
        /// yüzden oyun sonunu önler. Deste ve el boşalırsa oyun biter. Reddedilirse hiçbir şey değişmez.
        /// </summary>
        public PlacementResult TryPlaceHand(CellCoord cell)
        {
            if (!HasHand || IsOver)
            {
                return PlacementResult.NoHand;
            }
            Tile placed = Hand;
            int rotation = _rotation;
            var before = new Checkpoint(this);
            Map.GetEdgeFits(cell, placed, _fits); // puan için: konmadan önce komşulara göre kenarlar
            PlacementResult result = Map.TryPlace(cell, placed);
            if (result != PlacementResult.Ok)
            {
                return result;
            }
            Map.TryGetTile(cell, out placed); // bukalemun karo komşularının tipini aldı

            var perfect = new List<CellCoord>();
            var completed = new List<Quest>();
            var dropped = new List<Quest>();
            int gained;
            int questGained = 0;
            int pointsGained;
            try
            {
                PlacedCount++;
                pointsGained = ScoreRules.PlacementPoints(Map, cell, placed, _fits);
                CheckPerfect(cell, perfect);
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    CheckPerfect(cell.Neighbor((CellEdge)i), perfect);
                }
                gained = perfect.Count * PerfectReward;
                pointsGained += perfect.Count * ScoreRules.PerfectPoints;
                if (gained > 0)
                {
                    _source.AddTiles(gained);
                    TilesGained += gained;
                }

                // Görevler: eldeki karonun görevi bloğuna bağlanır, hedefe ulaşan görevler tamamlanır (ödül desteye; kusursuz
                // ödülü gibi bu da yeni karo çekilmeden önce eklenir, oyun sonunu önleyebilir).
                if (Quests != null)
                {
                    Quests.OnPlaced(Map, cell, _rotation, PlacedCount - 1); // çekişteki hedefle aynı sayım (bu karo henüz sayılmadan)
                    Quests.Settle(Map, completed, dropped);
                    foreach (Quest quest in completed)
                    {
                        questGained += Quests.Rules.RewardFor(quest, PlacedCount);
                        pointsGained += ScoreRules.QuestPoints(quest);
                    }
                    if (questGained > 0)
                    {
                        _source.AddTiles(questGained);
                        QuestTilesGained += questGained;
                    }
                }

                Points += pointsGained;
                if (Map.IsFull)
                {
                    HasHand = false; // gezegen doldu: oyun biter (destede kalan karolar oynanmaz)
                }
                else
                {
                    Draw();
                }
            }
            catch
            {
                // Hata güvenliği (gözden geçirme D4): yarım kalan hamle tamamen geri alınır, oturum tutarlı kalır;
                // haritadan kaldırma da hata verirse oturum durumu yine geri sarılır.
                try
                {
                    Map.TryRemove(cell);
                    foreach (CellCoord rewarded in perfect)
                    {
                        _rewarded.Remove(rewarded);
                    }
                }
                finally
                {
                    before.RestoreInto(this);
                }
                throw;
            }
            PushUndo(new UndoRecord
            {
                Kind = UndoKind.Place,
                Before = before,
                Cell = cell,
                RewardedCells = perfect.ToArray(), // rapordaki liste abonelere açık; kayıt kendi kopyasını tutar
            });
            _actions.Add(PlaceAction(cell, rotation));
            bool ended = !HasHand;
            if (ended)
            {
                IsOver = true; // durum olaylardan önce kurulur; aboneler tutarlı bir oturum görür
            }
            Version++;
            MoveCompleted?.Invoke(new MoveReport(cell, placed, perfect, gained, ended, completed, questGained, dropped, pointsGained));
            if (ended)
            {
                RaiseGameEnded();
            }
            return result;
        }

        /// <summary>
        /// Eldeki karoyu destenin en altına gönderir (Backlog M1-7); sıradaki karo ele gelir. Haklar varken ücretsizdir
        /// ve deste sayısı değişmez; haklar bitince destede en alttaki, daha önce alta gönderilmemiş karo oyundan çıkar
        /// (kalan karo 1 azalır; Ege'nin kararı: saklanan karolar kaybolmaz). Gönderilen karo, önündeki karolar oynandıktan sonra aynı kenarlarla geri gelir. Gönderilemiyorsa
        /// (<see cref="CanSendToBottom"/>) hiçbir şey değişmez ve false döner. Geri alınabilir.
        /// </summary>
        public bool TrySendHandToBottom()
        {
            if (!CanSendToBottom)
            {
                return false;
            }
            bool paid = SendCost > 0;
            Tile sent = _drawn;
            var before = new Checkpoint(this);
            Tile removed;
            try
            {
                if (!_source.TrySendDrawnToBottom(paid, out removed, out int newEntry))
                {
                    return false;
                }
                Quests?.OnSent(newEntry); // görev karoyla birlikte destenin altına gider
                if (!paid)
                {
                    FreeSendsLeft--;
                }
                Draw();
                if (!HasHand)
                {
                    throw new InvalidOperationException("Alta gönderdikten sonra elde karo olmalı; kaynak tutarsız.");
                }
            }
            catch
            {
                before.RestoreInto(this); // hata güvenliği: deste, görevler ve hak eski haline
                throw;
            }
            PushUndo(new UndoRecord
            {
                Kind = UndoKind.SendToBottom,
                Before = before,
                RewardedCells = Array.Empty<CellCoord>(),
            });
            _actions.Add(SendAction);
            Version++;
            HandSentToBottom?.Invoke(new SendReport(sent, paid, removed));
            return true;
        }

        /// <summary>
        /// Son eylemi geri alır (Backlog M1-6). Alta göndermede karo aynı dönüşüyle ele döner; hak ya da bedel olarak
        /// çıkan karo iade edilir. Yerleştirmede karo haritadan kalkar ve aynı dönüşüyle ele döner; deste sırası
        /// ve sayısı, kusursuzluk ödülleri ve eklenen ödül karoları hamleden önceki haline döner. Yeniden konan karo
        /// ödülü yeniden kazanır ve ödül karosu aynıdır (üreteç geri sarılır). Geri alınacak bir şey yoksa false.
        /// </summary>
        public bool TryUndo()
        {
            return TryUndo(out UndoReport _);
        }

        /// <summary><see cref="TryUndo()"/>; geri alınanı rapor olarak da verir (görünüm yenilemesi için).</summary>
        public bool TryUndo(out UndoReport report)
        {
            report = null;
            if (!CanUndo)
            {
                return false;
            }
            UndoRecord undo = _undos[_undos.Count - 1];
            _undos.RemoveAt(_undos.Count - 1);
            int revoked = TilesGained + QuestTilesGained - undo.Before.TilesGained - undo.Before.QuestTilesGained;
            switch (undo.Kind)
            {
                case UndoKind.Place:
                    if (!Map.TryRemove(undo.Cell))
                    {
                        throw new InvalidOperationException("Geri alınacak karo haritada yok; oturum tutarsız.");
                    }
                    foreach (CellCoord rewarded in undo.RewardedCells)
                    {
                        _rewarded.Remove(rewarded);
                    }
                    break;
                case UndoKind.SendToBottom:
                    break; // hak ya da bedel olarak çıkan karo (destede) kayıt noktasıyla iade edilir
                default:
                    throw new InvalidOperationException("Bilinmeyen eylem türü: " + undo.Kind);
            }
            undo.Before.RestoreInto(this); // deste, görevler, el, dönüş ve sayaçlar tek yerden
            if (_actions.Count > 0)
            {
                _actions.RemoveAt(_actions.Count - 1); // geri alınan eylem kayıttan da çıkar
            }
            report = new UndoReport(undo.Kind, undo.Cell, undo.RewardedCells, revoked);
            Version++;
            MoveUndone?.Invoke(report);
            return true;
        }

        // ---------- Tutorial (Ege, 2026-11-24): adımın durumunu kurmak için ----------

        /// <summary>
        /// Tutorial sahnesi: karoyu oyuncunun hamlesi saymadan haritaya koyar (puan, görev, kusursuz ödülü yok). Geri alma
        /// kaydı silinir: oyuncu sahneden önceki hamleyi geri alamaz. Konamıyorsa false.
        /// </summary>
        public bool PlaceScenery(CellCoord cell, Tile tile)
        {
            if (IsOver || Map.TryPlace(cell, tile) != PlacementResult.Ok)
            {
                return false;
            }
            _undos.Clear();
            IsReplayable = false;
            Version++;
            return true;
        }

        /// <summary>Tutorial sahnesi: <see cref="PlaceScenery"/> ile konan karoyu kaldırır (kurulamayan sahne geri sarılır).</summary>
        public bool RemoveScenery(CellCoord cell)
        {
            if (!Map.TryRemove(cell))
            {
                return false;
            }
            _undos.Clear();
            IsReplayable = false;
            Version++;
            return true;
        }

        /// <summary>
        /// Tutorial: eldeki karoyu verilen karoyla değiştirir (dönüşsüz). Görev zarı yeniden atılır (tutorial görevleri
        /// <see cref="QuestBook.ScriptNext"/> ile gelir). Geri alma kaydı silinir.
        /// </summary>
        /// <summary>
        /// Tutorial: desteye hediye karo ekler (dersler bitince, ilk gezegen rahat kaplansın). Geri alma kaydı silinir
        /// (hediye geri alınmasın); oyun kayda göre yeniden kurulamaz.
        /// </summary>
        public void GrantTiles(int count)
        {
            if (count <= 0 || IsOver)
            {
                return;
            }
            _source.AddTiles(count);
            _undos.Clear();
            IsReplayable = false;
            Version++;
        }

        public void ReplaceHand(Tile tile)
        {
            if (!HasHand || IsOver)
            {
                return;
            }
            _drawn = tile;
            _rotation = 0;
            Quests?.OnDrawn(-1, tile, Map, PlacedCount);
            _undos.Clear();
            IsReplayable = false;
            Version++;
        }

        // ---------- Kayıt ve devam (Ege, 2026-11-29: "Save and Continue") ----------

        private readonly List<int> _actions = new List<int>();

        /// <summary>Kayıtta alta göndermenin kodu.</summary>
        public const int SendAction = -1;

        /// <summary>Kayıtta yerleştirmenin kodu: hücre indeksi ve dönüş (≥ 0).</summary>
        public static int PlaceAction(CellCoord cell, int rotation) => cell.Index * CellEdges.Count + rotation;

        /// <summary>
        /// Oyunun eylemleri sırayla (yerleştirme ve alta gönderme; geri alınan eylem çıkar). Aynı ayar ve tohumla kurulan
        /// oturumda <see cref="Replay"/> aynı oyunu verir: deste, görevler ve ödüller tohumdan gelir.
        /// </summary>
        public IReadOnlyList<int> Actions => _actions;

        /// <summary>
        /// Eylem kaydı oyunu yeniden kurabilir mi: tutorial eli ya da haritayı kendisi değiştirdiyse (dost karo, sahne)
        /// hayır; o oyun kaydedilmez.
        /// </summary>
        public bool IsReplayable { get; private set; } = true;

        /// <summary>
        /// Kaydedilmiş eylemleri sırayla oynar. Biri oynanamazsa (kural değişti, kayıt bozuk) durur ve false döner;
        /// oturum o eylemden önceki halde kalır.
        /// </summary>
        public bool Replay(IReadOnlyList<int> actions)
        {
            if (actions == null)
            {
                return false;
            }
            foreach (int action in actions)
            {
                if (IsOver || !HasHand)
                {
                    return false;
                }
                if (action == SendAction)
                {
                    if (!TrySendHandToBottom())
                    {
                        return false;
                    }
                    continue;
                }
                int index = action / CellEdges.Count, rotation = action % CellEdges.Count;
                if (action < 0 || index >= Map.Planet.CellCount)
                {
                    return false;
                }
                while (_rotation != rotation)
                {
                    RotateHandClockwise();
                }
                if (TryPlaceHand(new CellCoord(Map.Planet.Size, index)) != PlacementResult.Ok)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Kayıttaki son yerleştirmenin hücresi; yerleştirme yoksa başlangıç hücresi.</summary>
        public CellCoord LastPlacedCell
        {
            get
            {
                for (int i = _actions.Count - 1; i >= 0; i--)
                {
                    if (_actions[i] >= 0)
                    {
                        return new CellCoord(Map.Planet.Size, _actions[i] / CellEdges.Count);
                    }
                }
                return Map.StartCell;
            }
        }

        /// <summary>
        /// Oyunu oyuncunun isteğiyle bitirir (GDD 3: menüden "oyunu bitir"); o andaki skor kaydedilir. Bitmiş oyunda
        /// bir şey yapmaz.
        /// </summary>
        public void EndGame()
        {
            if (IsOver)
            {
                return;
            }
            HasHand = false;
            IsOver = true;
            RaiseGameEnded();
        }

        /// <summary>
        /// Eldeki karonun (mevcut dönüşüyle) hücreye konup konamayacağını haritayı değiştirmeden söyler; vurgu
        /// için. Elde karo yoksa <see cref="PlacementResult.NoHand"/>.
        /// </summary>
        public PlacementResult CheckHand(CellCoord cell)
        {
            return HasHand ? Map.CheckPlacement(cell, Hand) : PlacementResult.NoHand;
        }

        /// <summary>Eldeki karo hücreye konsaydı kenarlarının komşularıyla durumu. Elde karo yoksa null.</summary>
        public EdgeFit[] GetHandEdgeFits(CellCoord cell)
        {
            return HasHand ? Map.GetEdgeFits(cell, Hand) : null;
        }

        private void CheckPerfect(CellCoord cell, List<CellCoord> found)
        {
            // Başlangıç karosu da kusursuz olabilir (GDD bir istisna koymaz); ödül hücreye bağlıdır, bir kez verilir.
            if (!_rewarded.Contains(cell) && Map.IsPerfect(cell, _scratch))
            {
                _rewarded.Add(cell);
                found.Add(cell);
            }
        }

        private bool _endAnnounced;

        private void RaiseGameEnded()
        {
            if (_endAnnounced)
            {
                return; // bir abone EndGame çağırsa da olay bir kez
            }
            _endAnnounced = true;
            Version++;
            GameEnded?.Invoke(Score);
        }

        private void Draw()
        {
            HasHand = _source.TryDraw(out _drawn);
            _rotation = 0;
            if (HasHand && Quests != null)
            {
                Quests.OnDrawn(_source.DrawnIndex, _drawn, Map, PlacedCount);
            }
        }
    }
}

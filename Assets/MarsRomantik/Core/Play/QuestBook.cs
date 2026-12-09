using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>Görevlerin ayarlanabilir sayıları (GDD bölüm 10; Backlog M3-1, M3-2, M3-3).</summary>
    public sealed class QuestRules
    {
        /// <param name="seed">Görevlerin kendi üretecinin tohumu (destenin dizisini kaydırmaz).</param>
        /// <param name="chancePercent">Karo başına görev olasılığı, yüzde (GDD: 20).</param>
        /// <param name="decayPercent">Açık her görevin olasılığa çarpanı, yüzde (GDD: 85 = ×0,85).</param>
        /// <param name="growBase">Büyütme hedefinin başlangıç tabanı (GDD: 4).</param>
        /// <param name="growBaseStep">Büyütme tabanı her bu kadar yerleştirilen karoda 1 artar (GDD: 25).</param>
        /// <param name="reward">Tamamlanan görevin ödülü, karo (GDD: 5).</param>
        /// <param name="trackBase">Hat görevi hedefinin başlangıç tabanı (GDD: 2).</param>
        /// <param name="trackBaseStep">Hat tabanı her bu kadar yerleştirilen karoda 1 artar (GDD: 40).</param>
        /// <param name="energyPercent">İhtiyaç bloğuna gelen görevin Enerji görevi olma olasılığı, yüzde (GDD: 20).</param>
        /// <param name="flagPercent">Büyütme/Hat tamamlanınca bayrak doğma olasılığı, yüzde (GDD: 50).</param>
        public QuestRules(int seed, int chancePercent = GameConfig.DefaultQuestChancePercent,
            int decayPercent = GameConfig.DefaultQuestDecayPercent, int growBase = GameConfig.DefaultGrowBase,
            int growBaseStep = GameConfig.DefaultGrowBaseStep, int reward = GameConfig.DefaultQuestReward,
            int trackBase = GameConfig.DefaultTrackQuestBase, int trackBaseStep = GameConfig.DefaultTrackQuestBaseStep,
            int energyPercent = GameConfig.DefaultEnergyQuestPercent, int flagPercent = GameConfig.DefaultFlagPercent,
            QuestVariant variant = null, int maxQuests = 0)
        {
            if (maxQuests < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxQuests), maxQuests, "Görev sınırı negatif olamaz (0 sınırsız).");
            }
            MaxQuests = maxQuests;
            GameConfig.ValidateQuests(chancePercent, decayPercent, growBase, growBaseStep, reward);
            GameConfig.ValidateQuestKinds(trackBase, trackBaseStep, energyPercent, flagPercent);
            Seed = seed;
            ChancePercent = chancePercent;
            DecayPercent = decayPercent;
            GrowBase = growBase;
            GrowBaseStep = growBaseStep;
            Reward = reward;
            TrackBase = trackBase;
            TrackBaseStep = trackBaseStep;
            EnergyPercent = energyPercent;
            FlagPercent = flagPercent;
            Variant = variant ?? QuestVariant.None;
        }

        /// <summary>Yapılandırmadaki görev sayılarıyla, verilen tohumdan.</summary>
        public static QuestRules From(GameConfig config, int seed)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            return new QuestRules(seed, config.QuestChancePercent, config.QuestDecayPercent, config.GrowBase,
                config.GrowBaseStep, config.QuestReward, config.TrackQuestBase, config.TrackQuestBaseStep,
                config.EnergyQuestPercent, config.FlagPercent, config.QuestVariant, config.MaxQuests);
        }

        public int Seed { get; }
        public int ChancePercent { get; }
        public int DecayPercent { get; }
        public int GrowBase { get; }
        public int GrowBaseStep { get; }
        public int Reward { get; }
        public int TrackBase { get; }
        public int TrackBaseStep { get; }
        public int EnergyPercent { get; }
        public int FlagPercent { get; }

        /// <summary>Bir oyunda doğabilecek en çok görev (bayraklar dahil); 0 sınırsız.</summary>
        public int MaxQuests { get; }

        /// <summary>Görev kuralı denemeleri (denge laboratuvarı); oyunda kapalı.</summary>
        public QuestVariant Variant { get; }

        /// <summary>Tamamlanan görevin ödülü (denemeler kapalıyken herkese <see cref="Reward"/>).</summary>
        public int RewardFor(Quest quest, int placedCount) => Variant.RewardFor(quest.Kind, Reward, placedCount);

        /// <summary>Büyütme hedefinin tabanı: başlangıç tabanı, yerleştirilen her <see cref="GrowBaseStep"/> karoda +1.</summary>
        public int GrowBaseAt(int placedCount) => GrowBase + placedCount / GrowBaseStep;

        /// <summary>Hat hedefinin tabanı: başlangıç tabanı, yerleştirilen her <see cref="TrackBaseStep"/> karoda +1.</summary>
        public int TrackBaseAt(int placedCount) => TrackBase + placedCount / TrackBaseStep;
    }

    /// <summary>Görev türü (GDD 10).</summary>
    public enum QuestKind
    {
        /// <summary>Büyütme ("N+"): göreve bağlı element grubu en az hedef kadar kenara ulaşır.</summary>
        Grow = 0,

        /// <summary>Hat ("N+"): göreve bağlı hat en az hedef kadar karoya ulaşır.</summary>
        Track = 1,

        /// <summary>Enerji: göreve bağlı grup enerjili olur.</summary>
        Energy = 2,

        /// <summary>Kapatma (bayrak): göreve bağlı grubun açık kenarı ya da hattın açık ucu kalmaz.</summary>
        Close = 3,
    }

    /// <summary>
    /// Bir görev (GDD 10). Desteden çekilen karonun bir element bloğuna ya da hattına iliştirilir; hedef (Büyütme, Hat)
    /// karo ele geldiği anda hesaplanır (alta gönderilip geri gelirse yeniden; Ege'nin kararı, 2026-11-16) ve elde
    /// değişmez. Karo konunca görev bir bağlantıya bağlanır: element görevleri blok kimliğine, hat görevleri hat
    /// düğümüne. İkisi de haritada kalıcıdır (yalnızca sona eklenir); grup ve hat kimlikleri değildir. Değer tipidir.
    /// </summary>
    public readonly struct Quest
    {
        public Quest(int id, QuestKind kind, EdgeType type, int target, int edge, int anchor, CellCoord cell, int mapEdge)
        {
            Id = id;
            Kind = kind;
            Type = type;
            Target = target;
            Edge = edge;
            Anchor = anchor;
            Cell = cell;
            MapEdge = mapEdge;
        }

        /// <summary>Oyun içinde benzersiz sıra numarası.</summary>
        public int Id { get; }

        public QuestKind Kind { get; }

        /// <summary>Göreve bağlı bloğun elementi; hat görevinde (ve hat bayrağında) Hat.</summary>
        public EdgeType Type { get; }

        /// <summary>Hedef ("N+"): Büyütmede kenar, Hatta karo sayısı; Enerji ve Kapatmada 0.</summary>
        public int Target { get; }

        /// <summary>Karonun desteden geldiği (döndürülmemiş) halinde görevin bağlı olduğu kenar.</summary>
        public int Edge { get; }

        /// <summary>Haritadaki bağlantı: blok kimliği ya da hat düğümü (<see cref="IsTrack"/>); konmadıysa −1.</summary>
        public int Anchor { get; }

        /// <summary>Karonun konduğu hücre (görev haritadaysa; görev arayüzü için).</summary>
        public CellCoord Cell { get; }

        /// <summary>Görevin bağlı olduğu kenarın haritadaki yönü (dönüş uygulanmış); haritada değilse −1.</summary>
        public int MapEdge { get; }

        /// <summary>Görev haritada mı (karosu kondu).</summary>
        public bool IsOnMap => Anchor >= 0;

        /// <summary>Görev bir hatta mı bağlı (Hat görevi ya da hat bayrağı).</summary>
        public bool IsTrack => Type == EdgeType.Track;

        internal Quest WithTarget(int target) => new Quest(Id, Kind, Type, target, Edge, Anchor, Cell, MapEdge);

        internal Quest PlacedAt(int anchor, CellCoord cell, int mapEdge) =>
            new Quest(Id, Kind, Type, Target, Edge, anchor, cell, mapEdge);

        internal Quest FlagOf(int id) => new Quest(id, QuestKind.Close, Type, 0, Edge, Anchor, Cell, MapEdge);
    }

    /// <summary>
    /// Görevler (Backlog M3-1, M3-2, M3-3; GDD bölüm 10): karo ele gelince görev zarı ve tür seçimi, eldeki karonun görevi,
    /// alta gönderilen karolarla destede bekleyenler, haritadaki açık görevler, tamamlananlar ve düşenler. Kendi tohumlu
    /// üreteci vardır; destenin dizisini kaydırmaz. Bütün durum <see cref="Save"/> ile alınıp <see cref="Restore"/> ile
    /// geri yüklenir (geri alma). Kural kararlarını oturum çağırır; görünüm yalnızca okur.
    /// <para>
    /// Akış: zar (olasılık) → aday seçimi (karonun element bloklarından ya da hattından biri, eşit olasılıkla) → tür
    /// (hat → Hat; Şimşek taşımayan karonun ihtiyaç bloğu → %20 Enerji, yoksa Büyütme; Şimşek bloğu → Büyütme) → hedef.
    /// Bayraklar da açık görev sayılır ve olasılığı düşürür (Ege'nin kararı, 2026-11-16). Büyütme ya da Hat görevi
    /// tamamlanınca %50 olasılıkla aynı grup/hat için bayrak (Kapatma) doğar; birden çok bayrak birikebilir.
    /// </para>
    /// <para>
    /// Ege'nin kararları (2026-11-16): her karo için yalnızca bir kez zar atılır; görevli karo geri gelince hedef o anki
    /// haritaya göre yeniden kurulur; grubu hedefe ulaşmadan kapanan Büyütme görevi ceza olmadan düşer. Aynısı hattı
    /// hedefe ulaşmadan kapanan Hat görevine (yorum: kapalı hat uzayamaz) ve grubu kapanmış, artık hiç enerjilenemeyen
    /// Enerji görevine (Ege'nin kararı) uygulanır.
    /// </para>
    /// </summary>
    public sealed class QuestBook
    {
        /// <summary>Olasılığın tam sayı birimi: milyonda bir (zar platformdan bağımsız, tam sayı aritmetiğiyle atılır).</summary>
        public const int ChanceScale = 1000000;

        private readonly SeededRandom _random;
        private readonly List<Quest> _open = new List<Quest>();
        private readonly Dictionary<int, Quest> _waiting = new Dictionary<int, Quest>(); // deste girdisi → görev
        private readonly HashSet<int> _rolled = new HashSet<int>(); // görevsiz gönderilmiş girdiler: zar yeniden atılmaz
        private readonly List<ElementGroup> _groups = new List<ElementGroup>();
        private readonly int[] _blocks = new int[CellEdges.Count];
        private bool _hasHand;
        private Quest _hand;
        private int _nextId = 1;
        private int _scriptedExtra;

        /// <summary>
        /// Tutorial: ele gelecek bir sonraki element taşıyan karoya zarsız bir Büyütme görevi iliştirilir; hedef, görevin
        /// bloğunun kenar sayısı + <paramref name="extraEdges"/>.
        /// </summary>
        public void ScriptNext(int extraEdges)
        {
            if (extraEdges <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(extraEdges), extraEdges, "Hedef bloktan büyük olmalı.");
            }
            _scriptedExtra = extraEdges;
        }

        /// <summary>Görev sınırına ulaşıldı: yeni görev (ya da bayrak) doğmaz.</summary>
        public bool AtQuestLimit => Rules.MaxQuests > 0 && _nextId - 1 >= Rules.MaxQuests;

        public QuestBook(QuestRules rules)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            // Destenin üretecinden ayrı bir dizi: aynı tohum, karıştırılmış başlangıç.
            _random = new SeededRandom(unchecked(rules.Seed ^ 0x2545F491));
        }

        public QuestRules Rules { get; }

        /// <summary>Haritadaki açık görevler (karosu kondu; tamamlanmadı, düşmedi). Bayraklar da buradadır.</summary>
        public IReadOnlyList<Quest> OpenQuests => _open;

        /// <summary>Alta gönderilen karolarla destede bekleyen görev sayısı.</summary>
        public int WaitingCount => _waiting.Count;

        /// <summary>Tamamlanan görev sayısı (bayraklar dahil).</summary>
        public int CompletedCount { get; private set; }

        /// <summary>Grubu ya da hattı hedefe ulaşmadan kapandığı için düşen görev sayısı.</summary>
        public int DroppedCount { get; private set; }

        /// <summary>Eldeki karonun görevi.</summary>
        public bool TryGetHandQuest(out Quest quest)
        {
            quest = _hand;
            return _hasHand;
        }

        /// <summary>
        /// Açık görev sayısı (GDD: "açık her görev olasılığı düşürür"): haritadakiler (bayraklar dahil) ve alta gönderilen
        /// karolarla destede bekleyenler. Eldeki karonun görevi zar atılırken henüz yoktur.
        /// </summary>
        public int OpenCount => _open.Count + _waiting.Count;

        /// <summary>Şimdi gelecek bir karonun görev taşıma olasılığı, milyonda bir (tam sayı).</summary>
        public int ChancePpm
        {
            get
            {
                long ppm = (long)Rules.ChancePercent * (ChanceScale / 100);
                for (int i = 0; i < OpenCount && ppm > 0; i++)
                {
                    ppm = ppm * Rules.DecayPercent / 100;
                }
                return (int)ppm;
            }
        }

        /// <summary>Şimdi gelecek bir karonun görev taşıma olasılığı (0..1; gösterim için).</summary>
        public double ChanceNow => ChancePpm / (double)ChanceScale;

        /// <summary>Karo ele geldi: geri dönen görev yeniden hedeflenir; yeni karoda zar atılır (akış sınıf belgesinde).</summary>
        /// <param name="entry">Karonun deste girdisi (girdisi olmayan kaynakta −1).</param>
        internal void OnDrawn(int entry, Tile drawn, CellMap map, int placedCount)
        {
            _hasHand = false;
            if (entry >= 0 && _waiting.TryGetValue(entry, out Quest returning))
            {
                _waiting.Remove(entry);
                _hand = returning.WithTarget(TargetFor(returning.Kind, returning.Type, map, placedCount,
                    BlockSize(drawn, returning.Edge)));
                _hasHand = true;
                return;
            }
            if (entry >= 0 && _rolled.Remove(entry))
            {
                return; // bu karonun zarı ilk gelişinde atıldı
            }
            int blockCount = ElementGroups.ComputeBlocks(drawn, _blocks);
            int trackEdge = -1;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (drawn[(CellEdge)i] == EdgeType.Track)
                {
                    trackEdge = i;
                    break;
                }
            }
            int candidates = blockCount + (trackEdge >= 0 ? 1 : 0);
            if (candidates == 0)
            {
                return; // yalnızca Nötr taşıyan karoya görev gelmez
            }
            if (AtQuestLimit)
            {
                _scriptedExtra = 0;
                return;
            }
            if (_scriptedExtra > 0 && blockCount > 0)
            {
                // Tutorial (2026-11-24): zar atılmadan, karonun ilk element bloğuna Büyütme görevi; hedef blok + fazlası.
                int scriptedEdge = Array.IndexOf(_blocks, 0);
                _hand = new Quest(_nextId++, QuestKind.Grow, drawn[(CellEdge)scriptedEdge],
                    BlockSize(drawn, scriptedEdge) + _scriptedExtra, scriptedEdge, -1, default, -1);
                _hasHand = true;
                _scriptedExtra = 0;
                return;
            }
            // Zar karonun deste girdisinden türer (Ege'nin kararı, 2026-11-17): geri alıp başka yere koymak aynı karonun
            // zarını yeniden attırmaz. Olasılık eşiği yine açık görev sayısına bağlıdır.
            SeededRandom dice = entry >= 0 ? DiceFor(entry) : _random;
            if (dice.NextInt(ChanceScale) >= ChancePpm)
            {
                return;
            }
            int chosen = dice.NextInt(candidates);
            QuestKind kind;
            EdgeType type;
            int edge;
            if (chosen == blockCount)
            {
                kind = QuestKind.Track;
                type = EdgeType.Track;
                edge = trackEdge;
            }
            else
            {
                edge = Array.IndexOf(_blocks, chosen);
                type = drawn[(CellEdge)edge];
                // Enerji görevi yalnızca Şimşek taşımayan karonun ihtiyaç bloğuna gelir (Ege'nin kararı, 2026-11-16: GDD'deki
                // "blok enerjili değilse" böyle okunur; karo kendi kendini enerjileyip bedava ödül almasın).
                bool energyAllowed = EdgeTypes.IsNeed(type) && drawn.CountOf(EdgeType.Bolt) == 0;
                kind = energyAllowed && dice.NextInt(100) < Rules.EnergyPercent ? QuestKind.Energy : QuestKind.Grow;
            }
            _hand = new Quest(_nextId++, kind, type, TargetFor(kind, type, map, placedCount, BlockSize(drawn, edge)), edge, -1,
                default, -1);
            _hasHand = true;
        }

        // Deste girdisine özgü zar: tohum ve girdiden türetilir, hamle geçmişine bağlı değildir.
        private SeededRandom DiceFor(int entry)
        {
            unchecked
            {
                return new SeededRandom(Avalanche(Rules.Seed ^ Avalanche(entry ^ 0x2545F491)));
            }
        }

        // Tam sayı karıştırma: yakın tohumlar (ardışık girdiler, kimlikler) ilişkisiz zarlar versin.
        private static int Avalanche(int value)
        {
            unchecked
            {
                uint h = (uint)value;
                h ^= h >> 16;
                h *= 0x7FEB352Du;
                h ^= h >> 15;
                h *= 0x846CA68Bu;
                h ^= h >> 16;
                return (int)h;
            }
        }

        // Görevin bağlı olduğu bloğun kenar sayısı (hatta 0: hat hedefi kendi kuralıyla).
        private int BlockSize(Tile tile, int edge)
        {
            if (edge < 0 || tile[(CellEdge)edge] == EdgeType.Track)
            {
                return 0;
            }
            ElementGroups.ComputeBlocks(tile, _blocks);
            int block = _blocks[edge];
            int size = 0;
            foreach (int b in _blocks)
            {
                size += b == block && block >= 0 ? 1 : 0;
            }
            return size;
        }

        /// <summary>
        /// Eldeki karo alta gönderildi: görevi o karonun yeni deste girdisinde bekler; görevsizse karo geri gelince zar
        /// yeniden atılmaz.
        /// </summary>
        internal void OnSent(int newEntry)
        {
            if (newEntry < 0)
            {
                throw new InvalidOperationException("Gönderilen karonun deste girdisi yok; kaynak tutarsız.");
            }
            if (_hasHand)
            {
                _waiting.Add(newEntry, _hand);
                _hasHand = false;
            }
            else
            {
                _rolled.Add(newEntry);
            }
        }

        /// <summary>Eldeki karo kondu: görevi karodaki bloğa ya da hat düğümüne bağlanır (dönüş hesaba katılır).</summary>
        internal void OnPlaced(CellMap map, CellCoord cell, int rotation, int placedCount)
        {
            if (!_hasHand)
            {
                return;
            }
            int mapEdge = (_hand.Edge + rotation) % CellEdges.Count;
            int anchor = _hand.IsTrack ? map.Tracks.NodeAt(cell) : map.Groups.BlockAt(cell, (CellEdge)mapEdge);
            if (anchor < 0)
            {
                throw new InvalidOperationException("Görevin bağlantısı haritada bulunamadı; oturum tutarsız.");
            }
            Quest placed = _hand.IsTrack && _hand.Kind == QuestKind.Track
                ? _hand.WithTarget(map.Tracks.LineOfNode(anchor).Length + _hand.Target)
                : _hand;
            if (placed.Kind == QuestKind.Energy && IsEnergyDone(map, anchor))
            {
                // Zaten enerjili gruba kondu (Ege'nin kararı, 2026-11-17): bedava +5 yerine Büyütme görevi olur (enerjisiz bir
                // grubu enerjili grupla birleştirmek de sayılır: görevin bloğu enerjili gruba katılmıştır); grubun şimdiki
                // büyüklüğü + taban kadar büyütülmeli.
                placed = new Quest(placed.Id, QuestKind.Grow, placed.Type,
                    map.Groups.GroupOfBlock(anchor).Size + Rules.GrowBaseAt(placedCount), placed.Edge, -1, default, -1);
            }
            _open.Add(placed.PlacedAt(anchor, cell, mapEdge));
            _hasHand = false;
        }

        /// <summary>
        /// Haritadaki görevleri değerlendirir. Tamamlananlar (Büyütme/Hat hedefe ulaştı, Enerji enerjilendi, Kapatma kapandı)
        /// ve düşenler (Büyütme/Hat hedefe ulaşmadan kapandı) listeden çıkar. Büyütme ya da Hat tamamlanınca olasılıkla
        /// bayrak doğar; aynı turda değerlendirilir (grup zaten kapalıysa hemen tamamlanır).
        /// </summary>
        internal void Settle(CellMap map, List<Quest> completed, List<Quest> dropped)
        {
            for (int i = 0; i < _open.Count; i++)
            {
                Quest quest = _open[i];
                bool closed = IsClosed(map, quest);
                bool isSealed = IsSealed(map, quest);
                // Bukalemun karo hiçbir görevi bozmaz (Ege, 2026-12-03): alan onun yüzünden kapandıysa görev başarılmış sayılır.
                bool rescued = isSealed && quest.Kind != QuestKind.Close && SealedByAdaptive(map, quest);
                bool done;
                switch (quest.Kind)
                {
                    case QuestKind.Grow:
                    case QuestKind.Track:
                        done = Progress(map, quest) >= quest.Target;
                        break;
                    case QuestKind.Energy:
                        done = IsEnergyDone(map, quest.Anchor);
                        break;
                    case QuestKind.Close:
                        done = closed;
                        break;
                    default:
                        throw new InvalidOperationException("Bilinmeyen görev türü: " + quest.Kind);
                }
                if (done || rescued)
                {
                    completed.Add(quest);
                    // Bayrak zarı görevin kimliğinden türer: aynı görev için ortak üretecin akışından bağımsızdır. Sınır: geri alıp
                    // başka yol seçmek sonraki görevlerin kimliğini kaydırabilir (konsey, kabul edildi).
                    if (done && (quest.Kind == QuestKind.Grow || quest.Kind == QuestKind.Track)
                        && !AtQuestLimit && new SeededRandom(Avalanche(Rules.Seed ^ Avalanche(quest.Id ^ 0x165667B1))).NextInt(100) < Rules.FlagPercent)
                    {
                        _open.Add(quest.FlagOf(_nextId++)); // sonra bu döngüde değerlendirilir
                    }
                }
                else if (isSealed && (quest.Kind == QuestKind.Grow || quest.Kind == QuestKind.Track
                    || (quest.Kind == QuestKind.Energy && !map.Groups.CanStillBeEnergized(quest.Anchor))))
                {
                    dropped.Add(quest); // hedefe ulaşamaz: ceza yok, olasılığı düşürmez
                }
                else
                {
                    continue;
                }
                _open.RemoveAt(i);
                i--;
            }
            CompletedCount += completed.Count;
            DroppedCount += dropped.Count;
        }

        /// <summary>Enerji görevi tamam mı: grup enerjili; yumuşak koşulda grubun bir karosunda Şimşek kenarı da yeter.</summary>
        private bool IsEnergyDone(CellMap map, int anchor)
        {
            return map.Groups.GroupOfBlock(anchor).IsEnergized || (Rules.Variant.SoftEnergy && GroupTouchesBolt(map, anchor));
        }

        /// <summary>Bloğun grubunun kenarı bulunan karolardan birinde Şimşek kenarı var mı (aktif olması gerekmez).</summary>
        public static bool GroupTouchesBolt(CellMap map, int anchor)
        {
            int root = map.Groups.GroupOfBlock(anchor).Id;
            foreach (CellCoord cell in map.OccupiedCells)
            {
                if (!map.TryGetTile(cell, out Tile tile) || tile.CountOf(EdgeType.Bolt) == 0)
                {
                    continue;
                }
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    int block = map.Groups.BlockAt(cell, (CellEdge)i);
                    if (block >= 0 && map.Groups.GroupOfBlock(block).Id == root)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>Görevin ilerlemesi, bu görev defterinin kurallarıyla (yumuşak Enerji koşulu dahil).</summary>
        public int ProgressNow(CellMap map, Quest quest)
        {
            if (quest.IsOnMap && quest.Kind == QuestKind.Energy)
            {
                return IsEnergyDone(map, quest.Anchor) ? 1 : 0;
            }
            return Progress(map, quest);
        }

        /// <summary>
        /// Görevin ilerlemesi: Büyütmede grup büyüklüğü, Hatta hat uzunluğu, Enerjide enerjiliyse 1, Kapatmada kalan açık
        /// kenar ya da uç sayısı. Karosu konmadıysa 0.
        /// </summary>
        public static int Progress(CellMap map, Quest quest)
        {
            if (!quest.IsOnMap)
            {
                return 0;
            }
            switch (quest.Kind)
            {
                case QuestKind.Grow:
                    return map.Groups.GroupOfBlock(quest.Anchor).Size;
                case QuestKind.Track:
                    return map.Tracks.LineOfNode(quest.Anchor).Length;
                case QuestKind.Energy:
                    return map.Groups.GroupOfBlock(quest.Anchor).IsEnergized ? 1 : 0;
                case QuestKind.Close:
                    return quest.IsTrack ? map.Tracks.LineOfNode(quest.Anchor).OpenEnds
                        : map.Groups.GroupOfBlock(quest.Anchor).OpenEdges;
                default:
                    throw new InvalidOperationException("Bilinmeyen görev türü: " + quest.Kind);
            }
        }

        /// <summary>
        /// Görevin bağlı olduğu grubun açık kenarları ya da hattın açık uçları (Backlog M3-4: görev işaretinin üzerine
        /// gelince vurgulanır). Karosu konmamış görev için bir şey eklemez.
        /// </summary>
        public static void GetOpenEdges(CellMap map, Quest quest, List<(CellCoord cell, CellEdge edge)> into)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }
            if (!quest.IsOnMap)
            {
                return;
            }
            if (quest.IsTrack)
            {
                map.Tracks.GetOpenEnds(quest.Anchor, into, quest.Kind != QuestKind.Close);
            }
            else
            {
                map.Groups.GetOpenEdges(quest.Anchor, into, quest.Kind != QuestKind.Close); // bukalemundan da büyür
            }
        }

        private static bool IsClosed(CellMap map, Quest quest)
        {
            return quest.IsTrack ? map.Tracks.LineOfNode(quest.Anchor).IsClosed : map.Groups.GroupOfBlock(quest.Anchor).IsClosed;
        }

        // Alan artık hiç büyüyemez (bukalemun karodaki boş kenarlar da dolu).
        private static bool IsSealed(CellMap map, Quest quest)
        {
            return quest.IsTrack ? map.Tracks.LineOfNode(quest.Anchor).IsSealed : map.Groups.GroupOfBlock(quest.Anchor).IsSealed;
        }

        // Son hamlede konan karo ya da komşusu, alana değen bir bukalemun mu: kapanma onun yerini doldurmasından geldi.
        private static bool SealedByAdaptive(CellMap map, Quest quest)
        {
            CellCoord last = map.LastPlaced;
            if (quest.Cell == last)
            {
                return false; // görevli karo şimdi kondu: zaten kapalı bir deliğe koymak bedava ödül olmasın
            }
            for (int i = -1; i < CellEdges.Count; i++)
            {
                CellCoord cell = i < 0 ? last : last.Neighbor((CellEdge)i);
                if (!map.IsAdaptive(cell))
                {
                    continue;
                }
                if (quest.IsTrack
                    ? map.Tracks.NodeAt(cell) >= 0 && map.Tracks.LineOfNode(map.Tracks.NodeAt(cell)).Id == map.Tracks.LineOfNode(quest.Anchor).Id
                    : map.Groups.TouchesGroup(cell, quest.Anchor))
                {
                    return true;
                }
            }
            return false;
        }

        private int TargetFor(QuestKind kind, EdgeType type, CellMap map, int placedCount, int blockSize)
        {
            switch (kind)
            {
                case QuestKind.Grow:
                    // Ege'nin kararı (2026-11-17): görevli blok da sayılır; görev her zaman en az taban kadar büyütme ister
                    // (yoksa açık grup yokken 4'lü blok hedefi tek başına tutturup bedava +5 veriyordu).
                    return LargestOpenGroup(map, type) + blockSize + Rules.GrowBaseAt(placedCount);
                case QuestKind.Track:
                    // Ege'nin kararı (2026-11-17): hedef görevin kendi hattına göre. Elde göreli (hattı N karo uzat);
                    // karo konunca hattın o anki uzunluğuna eklenerek mutlak olur (OnPlaced).
                    return Rules.TrackBaseAt(placedCount);
                default:
                    return 0;
            }
        }

        private int LargestOpenGroup(CellMap map, EdgeType type)
        {
            _groups.Clear();
            map.Groups.GetGroups(_groups);
            int largest = 0;
            foreach (ElementGroup group in _groups)
            {
                if (group.Type == type && !group.IsSealed && group.Size > largest)
                {
                    largest = group.Size;
                }
            }
            return largest;
        }


        /// <summary>Geri alma için bütün durumun kopyası.</summary>
        internal State Save()
        {
            return new State(_open.ToArray(), new Dictionary<int, Quest>(_waiting), new HashSet<int>(_rolled), _hasHand,
                _hand, _nextId, CompletedCount, DroppedCount, _random.State);
        }

        /// <summary><see cref="Save"/> ile alınmış duruma döner.</summary>
        internal void Restore(State state)
        {
            _open.Clear();
            _open.AddRange(state.Open);
            _waiting.Clear();
            foreach (KeyValuePair<int, Quest> pair in state.Waiting)
            {
                _waiting.Add(pair.Key, pair.Value);
            }
            _rolled.Clear();
            _rolled.UnionWith(state.Rolled);
            _hasHand = state.HasHand;
            _hand = state.Hand;
            _nextId = state.NextId;
            CompletedCount = state.Completed;
            DroppedCount = state.Dropped;
            _random.Restore(state.Random);
        }

        /// <summary>Görevlerin geri yüklenebilir durumu (değişmez kopya).</summary>
        internal sealed class State
        {
            public State(Quest[] open, Dictionary<int, Quest> waiting, HashSet<int> rolled, bool hasHand, Quest hand,
                int nextId, int completed, int dropped, uint random)
            {
                Open = open;
                Waiting = waiting;
                Rolled = rolled;
                HasHand = hasHand;
                Hand = hand;
                NextId = nextId;
                Completed = completed;
                Dropped = dropped;
                Random = random;
            }

            public Quest[] Open { get; }
            public Dictionary<int, Quest> Waiting { get; }
            public HashSet<int> Rolled { get; }
            public bool HasHand { get; }
            public Quest Hand { get; }
            public int NextId { get; }
            public int Completed { get; }
            public int Dropped { get; }
            public uint Random { get; }
        }
    }
}

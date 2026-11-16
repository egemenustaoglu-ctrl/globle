using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>Görevlerin ayarlanabilir sayıları (GDD bölüm 10; Backlog M3-1).</summary>
    public sealed class QuestRules
    {
        /// <param name="seed">Görevlerin kendi üretecinin tohumu (destenin dizisini kaydırmaz).</param>
        /// <param name="chancePercent">Karo başına görev olasılığı, yüzde (GDD: 15).</param>
        /// <param name="decayPercent">Açık her görevin olasılığa çarpanı, yüzde (GDD: 85 = ×0,85).</param>
        /// <param name="growBase">Büyütme hedefinin başlangıç tabanı (GDD: 4).</param>
        /// <param name="growBaseStep">Taban her bu kadar yerleştirilen karoda 1 artar (GDD: 25).</param>
        /// <param name="reward">Tamamlanan görevin ödülü, karo (GDD: 5).</param>
        public QuestRules(int seed, int chancePercent = GameConfig.DefaultQuestChancePercent,
            int decayPercent = GameConfig.DefaultQuestDecayPercent, int growBase = GameConfig.DefaultGrowBase,
            int growBaseStep = GameConfig.DefaultGrowBaseStep, int reward = GameConfig.DefaultQuestReward)
        {
            GameConfig.ValidateQuests(chancePercent, decayPercent, growBase, growBaseStep, reward);
            Seed = seed;
            ChancePercent = chancePercent;
            DecayPercent = decayPercent;
            GrowBase = growBase;
            GrowBaseStep = growBaseStep;
            Reward = reward;
        }

        /// <summary>Yapılandırmadaki görev sayılarıyla, verilen tohumdan.</summary>
        public static QuestRules From(GameConfig config, int seed)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            return new QuestRules(seed, config.QuestChancePercent, config.QuestDecayPercent, config.GrowBase,
                config.GrowBaseStep, config.QuestReward);
        }

        public int Seed { get; }
        public int ChancePercent { get; }
        public int DecayPercent { get; }
        public int GrowBase { get; }
        public int GrowBaseStep { get; }
        public int Reward { get; }

        /// <summary>Büyütme hedefinin tabanı: başlangıç tabanı, yerleştirilen her <see cref="GrowBaseStep"/> karoda +1.</summary>
        public int GrowBaseAt(int placedCount) => GrowBase + placedCount / GrowBaseStep;
    }

    /// <summary>Görev türü. Bu sürümde yalnızca Büyütme var; Hat, Enerji ve Kapatma Parça 17'de gelir.</summary>
    public enum QuestKind
    {
        /// <summary>Göreve bağlı element grubu en az hedef kadar kenara ulaşır.</summary>
        Grow = 0,
    }

    /// <summary>
    /// Bir görev (GDD 10). Desteden çekilen karonun bir element bloğuna iliştirilir; hedef karo ele geldiği anda
    /// hesaplanır (alta gönderilip geri gelirse yeniden; Ege'nin kararı, 2026-11-16) ve elde değişmez. Karo konunca görev
    /// o bloğa bağlanır; blok kimliği haritada kalıcıdır (bloklar yalnızca sona eklenir), grup kimliği değildir. Değer
    /// tipidir; durum değişince yeni bir kopyası tutulur.
    /// </summary>
    public readonly struct Quest
    {
        public Quest(int id, QuestKind kind, EdgeType type, int target, int edge, int block, HexCoord cell, int mapEdge)
        {
            Id = id;
            Kind = kind;
            Type = type;
            Target = target;
            Edge = edge;
            Block = block;
            Cell = cell;
            MapEdge = mapEdge;
        }

        /// <summary>Oyun içinde benzersiz sıra numarası.</summary>
        public int Id { get; }

        public QuestKind Kind { get; }

        /// <summary>Göreve bağlı bloğun elementi.</summary>
        public EdgeType Type { get; }

        /// <summary>Hedef: grubun ulaşması gereken kenar sayısı ("N+").</summary>
        public int Target { get; }

        /// <summary>Karonun desteden geldiği (döndürülmemiş) halinde, görevin bağlı olduğu bloğun bir kenarı.</summary>
        public int Edge { get; }

        /// <summary>Haritadaki blok kimliği; karo henüz konmadıysa −1.</summary>
        public int Block { get; }

        /// <summary>Karonun konduğu hücre (görev haritadaysa; görev arayüzü için).</summary>
        public HexCoord Cell { get; }

        /// <summary>Görevin bağlı olduğu kenarın haritadaki yönü (dönüş uygulanmış); haritada değilse −1.</summary>
        public int MapEdge { get; }

        /// <summary>Görev haritada mı (karosu kondu).</summary>
        public bool IsOnMap => Block >= 0;

        internal Quest WithTarget(int target) => new Quest(Id, Kind, Type, target, Edge, Block, Cell, MapEdge);

        internal Quest PlacedAt(int block, HexCoord cell, int mapEdge) =>
            new Quest(Id, Kind, Type, Target, Edge, block, cell, mapEdge);
    }

    /// <summary>
    /// Görevler (Backlog M3-1, GDD bölüm 10): karo ele gelince görev zarı, eldeki karonun görevi, alta gönderilen
    /// karolarla destede bekleyenler, haritadaki açık görevler, tamamlananlar ve düşenler. Kendi tohumlu üreteci vardır;
    /// destenin dizisini kaydırmaz. Bütün durum <see cref="Save"/> ile alınıp <see cref="Restore"/> ile geri yüklenir
    /// (geri alma). Kural kararlarını oturum çağırır; görünüm yalnızca okur.
    /// <para>
    /// Ege'nin kararları (2026-11-16): her karo için yalnızca bir kez zar atılır (görevsiz karo alta gönderilip geri gelince
    /// yeniden atılmaz); görevli karo geri gelince hedef o anki haritaya göre yeniden kurulur; grubu hedefe ulaşmadan
    /// kapanan görev ceza olmadan düşer ve olasılığı düşürmeye devam etmez.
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
        private readonly int[] _blocks = new int[HexDirections.Count];
        private bool _hasHand;
        private Quest _hand;
        private int _nextId = 1;

        public QuestBook(QuestRules rules)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            // Destenin üretecinden ayrı bir dizi: aynı tohum, karıştırılmış başlangıç.
            _random = new SeededRandom(unchecked(rules.Seed ^ 0x2545F491));
        }

        public QuestRules Rules { get; }

        /// <summary>Haritadaki açık görevler (karosu kondu, hedefe ulaşılmadı, grubu kapanmadı).</summary>
        public IReadOnlyList<Quest> OpenQuests => _open;

        /// <summary>Alta gönderilen karolarla destede bekleyen görev sayısı.</summary>
        public int WaitingCount => _waiting.Count;

        /// <summary>Tamamlanan görev sayısı.</summary>
        public int CompletedCount { get; private set; }

        /// <summary>Grubu hedefe ulaşmadan kapandığı için düşen görev sayısı.</summary>
        public int DroppedCount { get; private set; }

        /// <summary>Eldeki karonun görevi.</summary>
        public bool TryGetHandQuest(out Quest quest)
        {
            quest = _hand;
            return _hasHand;
        }

        /// <summary>
        /// Açık görev sayısı (GDD: "açık her görev olasılığı düşürür"): haritadakiler ve alta gönderilen karolarla
        /// destede bekleyenler. Eldeki karonun görevi zar atılırken henüz yoktur.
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

        /// <summary>
        /// Karo ele geldi. Alta gönderilip geri gelen karo görevini geri alır, hedefi o anki haritaya göre yeniden kurulur;
        /// görevsiz gönderilmişse görevsiz kalır. Yeni karoda görev zarı atılır (olasılık <see cref="ChancePpm"/>);
        /// tutarsa karonun element bloklarından biri eşit olasılıkla seçilir ve hedef "o tipteki en büyük açık grubun
        /// büyüklüğü + taban" olur. Yalnızca Nötr ve hat taşıyan karoya görev gelmez (hat görevi Parça 17'de).
        /// </summary>
        /// <param name="entry">Karonun deste girdisi (girdisi olmayan kaynakta −1).</param>
        internal void OnDrawn(int entry, Tile drawn, HexMap map, int placedCount)
        {
            _hasHand = false;
            if (entry >= 0 && _waiting.TryGetValue(entry, out Quest returning))
            {
                _waiting.Remove(entry);
                _hand = returning.WithTarget(GrowTarget(map, returning.Type, placedCount));
                _hasHand = true;
                return;
            }
            if (entry >= 0 && _rolled.Remove(entry))
            {
                return; // bu karonun zarı ilk gelişinde atıldı
            }
            int blockCount = ElementGroups.ComputeBlocks(drawn, _blocks);
            if (blockCount == 0)
            {
                return;
            }
            if (_random.NextInt(ChanceScale) >= ChancePpm)
            {
                return;
            }
            int chosen = _random.NextInt(blockCount);
            int edge = Array.IndexOf(_blocks, chosen);
            EdgeType type = drawn[(HexDirection)edge];
            _hand = new Quest(_nextId++, QuestKind.Grow, type, GrowTarget(map, type, placedCount), edge, -1, default, -1);
            _hasHand = true;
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

        /// <summary>Eldeki karo kondu: görevi karodaki bloğa bağlanır (dönüş hesaba katılır).</summary>
        internal void OnPlaced(HexMap map, HexCoord cell, int rotation)
        {
            if (!_hasHand)
            {
                return;
            }
            int mapEdge = (_hand.Edge + rotation) % HexDirections.Count;
            int block = map.Groups.BlockAt(cell, (HexDirection)mapEdge);
            if (block < 0)
            {
                throw new InvalidOperationException("Görevin bloğu haritada bulunamadı; oturum tutarsız.");
            }
            _open.Add(_hand.PlacedAt(block, cell, mapEdge));
            _hasHand = false;
        }

        /// <summary>
        /// Haritadaki görevleri değerlendirir: hedefe ulaşanlar tamamlanır (aşmak da sayılır); grubu hedefe ulaşmadan
        /// kapananlar düşer. İkisi de listeden çıkar.
        /// </summary>
        internal void Settle(HexMap map, List<Quest> completed, List<Quest> dropped)
        {
            for (int i = 0; i < _open.Count; i++)
            {
                ElementGroup group = map.Groups.GroupOfBlock(_open[i].Block);
                if (group.Size >= _open[i].Target)
                {
                    completed.Add(_open[i]);
                }
                else if (group.IsClosed)
                {
                    dropped.Add(_open[i]);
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

        /// <summary>Görevin ilerlemesi: bağlı grubun büyüklüğü (karosu konmadıysa 0).</summary>
        public static int Progress(HexMap map, Quest quest)
        {
            return quest.IsOnMap ? map.Groups.GroupOfBlock(quest.Block).Size : 0;
        }

        private int GrowTarget(HexMap map, EdgeType type, int placedCount)
        {
            _groups.Clear();
            map.Groups.GetGroups(_groups);
            int largest = 0;
            foreach (ElementGroup group in _groups)
            {
                if (group.Type == type && !group.IsClosed && group.Size > largest)
                {
                    largest = group.Size;
                }
            }
            return largest + Rules.GrowBaseAt(placedCount);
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
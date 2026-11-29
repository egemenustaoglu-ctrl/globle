using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>Ele gelecek karoları sırayla veren kaynak.</summary>
    public interface ITileSource
    {
        /// <summary>Kaynakta kalan karo sayısı; sınırsız kaynakta <see cref="TileSources.Unlimited"/>.</summary>
        int Remaining { get; }

        /// <summary>Sıradaki karoyu (döndürülmemiş haliyle) çeker; kaynak bittiyse false döner.</summary>
        bool TryDraw(out Tile tile);

        /// <summary>Ödül olarak destenin sonuna karo ekler (kusursuz +1, görev +5). Sınırsız kaynakta etkisizdir.</summary>
        void AddTiles(int count);

        /// <summary>
        /// Çekmeden, <paramref name="offset"/> sonraki karoya bakar (0 = sıradaki). O kadar karo yoksa false. Arayüzdeki
        /// "sıradaki iki karo" (Backlog M1-5). Bakmak kaynağın durumunu değiştirmez.
        /// </summary>
        bool TryPeek(int offset, out Tile tile);

        /// <summary>Kaynağın şimdiki durumu; geri alma için (Backlog M1-6).</summary>
        TileSourceState SaveState();

        /// <summary>
        /// Kaynağı <see cref="SaveState"/> ile alınmış duruma döndürür: çekilen karolar geri gelir, sonradan eklenen ödül
        /// karoları çıkar, üreteç aynı noktaya sarılır. Yalnızca aynı kaynaktan ve şimdikinden önce alınmış durum verilir.
        /// </summary>
        void RestoreState(TileSourceState state);

        /// <summary>
        /// Son çekilen karo (eldeki) şimdi destenin altına gönderilebilir mi: ücretsizde destede en az 1, ücretlide en
        /// az 2 karo ve bedel olabilecek bir karo olmalıdır. Sınırsız kaynakta false.
        /// </summary>
        bool CanSendToBottom(bool paid);

        /// <summary>
        /// Alta gönderme (Backlog M1-7): son çekilen karo (eldeki) destenin en altına eklenir; değer değil deste girdisi
        /// taşınır. <paramref name="paid"/> ise bedel olarak en alttaki, daha önce alta gönderilmemiş karo oyundan çıkar
        /// (<paramref name="removed"/>). <paramref name="newEntry"/> gönderilen karonun yeni deste girdisidir (görevi onunla
        /// gider). Gönderilemiyorsa hiçbir şey değişmez ve false döner.
        /// </summary>
        bool TrySendDrawnToBottom(bool paid, out Tile removed, out int newEntry);

        /// <summary>
        /// Son çekilen karonun (eldeki) deste girdisi; alta gönderilen karo bununla izlenir (görevi onunla gider).
        /// Girdisi olmayan kaynakta −1.
        /// </summary>
        int DrawnIndex { get; }

    }

    /// <summary>
    /// Bir karo kaynağının geri yüklenebilir durumu. Alanların anlamı kaynağa özgüdür (destede sıradaki karonun yeri,
    /// toplam karo ve üreteç durumu); dışarıdan yorumlanmaz, yalnızca aynı kaynağa geri verilir.
    /// </summary>
    public readonly struct TileSourceState
    {
        public TileSourceState(int next, int count, uint random, int removed = 0)
        {
            Next = next;
            Count = count;
            Random = random;
            Removed = removed;
        }

        public int Next { get; }

        public int Count { get; }

        public uint Random { get; }

        /// <summary>O ana kadar bedel olarak oyundan çıkan karo sayısı (destede).</summary>
        public int Removed { get; }
    }

    /// <summary>Karo kaynaklarının ortak değerleri.</summary>
    public static class TileSources
    {
        /// <summary>Sınırsız kaynağın <see cref="ITileSource.Remaining"/> değeri.</summary>
        public const int Unlimited = int.MaxValue;
    }

    /// <summary>
    /// Tohumlu deste (Backlog M1-1). Başlangıçta yapılandırmadaki sayıda karo, GDD bölüm 9'daki kurala göre
    /// üretilir; aynı tohum ve yapılandırma aynı diziyi verir. Her çekiş desteyi 1 azaltır. Deste bitince
    /// <see cref="TryDraw"/> false döner. Ödül karoları destenin sonuna aynı üreteçten eklenir; geri alma
    /// durumu (<see cref="SaveState"/>) geri yükler. Alta gönderilen karo sona eklenir; ücretli gönderimin bedeli
    /// (en alttaki, alta gönderilmemiş karo) silinmez, çıkarıldı diye işaretlenir ve çekilirken atlanır.
    /// </summary>
    public sealed class TileDeck : ITileSource
    {
        private readonly List<Tile> _tiles;
        private readonly SeededRandom _random;
        // Bedel olarak çıkan karoların yerleri, çıkış sırasıyla (geri alma sondan siler) ve hızlı bakış için küme.
        private readonly List<int> _removed = new List<int>();
        private readonly HashSet<int> _removedSet = new HashSet<int>();
        // Alta gönderilerek sona eklenmiş karoların yerleri; bedel olarak seçilmezler.
        private readonly HashSet<int> _sentSet = new HashSet<int>();
        private int _next;

        public TileDeck(int seed, GameConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            Seed = seed;
            Config = config;
            // Destenin kendi üreteci; dışarı açılmaz. Görevler gibi başka sistemler ayrı bir akış kullanmalı,
            // yoksa deste dizisi kayar. Ödül karoları bu üreteçten devam eder; geri alma üreteci geri sarar.
            _random = new SeededRandom(seed);
            _tiles = new List<Tile>(config.StartingDeckSize);
            for (int i = 0; i < config.StartingDeckSize; i++)
            {
                _tiles.Add(Generate());
            }
        }

        // Deste dengesi açıksa o ana kadar üretilen (alta gönderilen kopyalar hariç) karoların ihtiyaç kenarları sayılır;
        // sayım her seferinde listeden yapıldığı için geri alma (liste kısalır) ayrıca durum gerektirmez.
        private Tile Generate()
        {
            // Şanslı beşgen (Ege, 2026-11-29): her LuckyEvery karoluk dilimde bir tane, yeri tohuma göre rastgele.
            if (IsLuckyIndex(Seed, _tiles.Count, Config.LuckyEvery))
            {
                return EdgeTypes.LuckyTile;
            }
            if (Config.DeckBalancePercent == 0)
            {
                return TileGenerator.Generate(_random, Config);
            }
            var needEdges = new int[4];
            for (int i = 0; i < _tiles.Count; i++)
            {
                if (!_sentSet.Contains(i))
                {
                    TileGenerator.CountNeedEdges(_tiles[i], needEdges);
                }
            }
            return TileGenerator.Generate(_random, Config, needEdges);
        }

        /// <summary>
        /// Destenin <paramref name="index"/>. karosu şanslı beşgen mi (Ege, 2026-11-29: "yeri de mantıklı bir randomize'de
        /// olsun"). Deste <paramref name="every"/> karoluk dilimlere bölünür; her dilimde tam bir şanslı karo, dilimin orta
        /// yarısında (12'de: 4.–9. karo) tohuma ve dilime göre rastgele bir yerde. Böylece ortalama aynı kalır, iki şanslı
        /// karo art arda gelmez (en az yarım dilim arayla) ve bir buçuk dilimden uzun beklenmez. Destenin üretecini
        /// kullanmaz (öbür karolar kaymaz, geri alma ve kayıt aynı desteyi kurar). <paramref name="every"/> 0 ise kapalı.
        /// </summary>
        public static bool IsLuckyIndex(int seed, int index, int every)
        {
            if (every <= 0 || index < 0)
            {
                return false;
            }
            int block = index / every;
            int low = every / 4, span = Math.Max(1, every - 2 * low);
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (uint)block * 0x85EBCA77u ^ 0x27D4EB2Fu;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return index % every == low + (int)(h % (uint)span);
            }
        }

        /// <summary>Destenin tohumu.</summary>
        public int Seed { get; }

        public GameConfig Config { get; }


        public int Remaining
        {
            get
            {
                int remaining = 0;
                for (int i = NextLive(_next); i < _tiles.Count; i = NextLive(i + 1))
                {
                    remaining++;
                }
                return remaining;
            }
        }

        /// <summary>Çekilmeden sıradaki karoya bakar. O kadar karo yoksa ArgumentOutOfRangeException.</summary>
        public Tile Peek(int offset)
        {
            if (!TryPeek(offset, out Tile tile))
            {
                throw new ArgumentOutOfRangeException(nameof(offset), offset, "Destede o kadar karo yok.");
            }
            return tile;
        }

        public bool TryPeek(int offset, out Tile tile)
        {
            tile = default;
            if (offset < 0)
            {
                return false;
            }
            for (int i = NextLive(_next); i < _tiles.Count; i = NextLive(i + 1))
            {
                if (offset == 0)
                {
                    tile = _tiles[i];
                    return true;
                }
                offset--;
            }
            return false;
        }

        // from'dan başlayarak bedel olarak çıkmamış ilk karonun yeri; yoksa _tiles.Count. Çekme, bakma ve sayma bunu
        // kullanır, böylece işaretli karoyu atlama kuralı tek yerdedir.
        private int NextLive(int from)
        {
            int index = from;
            while (index < _tiles.Count && _removedSet.Contains(index))
            {
                index++;
            }
            return index;
        }

        public TileSourceState SaveState()
        {
            return new TileSourceState(_next, _tiles.Count, _random.State, _removed.Count);
        }

        public void RestoreState(TileSourceState state)
        {
            if (state.Count > _tiles.Count || state.Next < 0 || state.Next > state.Count || state.Next > _next
                || state.Removed < 0 || state.Removed > _removed.Count)
            {
                throw new ArgumentException("Bu desteye ait, şimdikinden önceki bir durum değil.", nameof(state));
            }
            // Değişmez: deste listesi yalnızca sona eklenerek büyür, hiçbir karo silinmez ya da değişmez. Alta gönderme
            // eli sona ekler; ücretli gönderimin bedeli bir işarettir (_removed). Geri yükleme bu yüzden yalnızca sondaki
            // karoları atar, sonradan konan işaretleri kaldırır ve _next'i geri alır. Ödül karoları üreteçten sırayla
            // üretildiği için, sonradan eklenenler atılıp üreteç geri sarılınca yeniden kazanılan ödül aynı karo olur.
            for (int i = _removed.Count - 1; i >= state.Removed; i--)
            {
                _removedSet.Remove(_removed[i]);
                _removed.RemoveAt(i);
            }
            for (int i = state.Count; i < _tiles.Count; i++)
            {
                _sentSet.Remove(i);
            }
            _tiles.RemoveRange(state.Count, _tiles.Count - state.Count);
            _next = state.Next;
            _random.Restore(state.Random);
        }

        /// <summary>
        /// Destenin sonuna, aynı üreteçten devam ederek yeni karolar üretir (GDD 9: deste yalnızca kusursuz
        /// yerleştirme ve görevlerle büyür).
        /// </summary>
        public void AddTiles(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Eklenecek karo sayısı negatif olamaz.");
            }
            for (int i = 0; i < count; i++)
            {
                _tiles.Add(Generate());
            }
        }

        public bool TryDraw(out Tile tile)
        {
            _next = NextLive(_next); // bedel olarak çıkan karo atlanır
            if (_next >= _tiles.Count)
            {
                tile = default;
                return false;
            }
            tile = _tiles[_next];
            _next++;
            return true;
        }

        public int DrawnIndex => _next - 1;

        public bool CanSendToBottom(bool paid)
        {
            return _next > 0 && (paid ? Remaining >= 2 && CostIndex() >= 0 : Remaining >= 1);
        }

        public bool TrySendDrawnToBottom(bool paid, out Tile removed, out int newEntry)
        {
            removed = default;
            newEntry = -1;
            if (!CanSendToBottom(paid))
            {
                return false;
            }
            if (paid)
            {
                int cost = CostIndex();
                removed = _tiles[cost];
                _removed.Add(cost);
                _removedSet.Add(cost);
            }
            // Son çekilen karo (eldeki) girdisiyle sona eklenir; M3'te karoya bağlı görev de böylece onunla gider.
            newEntry = _tiles.Count;
            _sentSet.Add(newEntry);
            _tiles.Add(_tiles[_next - 1]);
            return true;
        }

        // Ücretli gönderimin bedeli (Ege'nin kararı, 2026-11-15): destede en alttaki, daha önce alta gönderilmemiş karo.
        // Saklanan karolar kaybolmaz; ödül karoları sıradan deste karosudur. Uygun karo yoksa -1.
        private int CostIndex()
        {
            for (int i = _tiles.Count - 1; i >= _next; i--)
            {
                if (!_removedSet.Contains(i) && !_sentSet.Contains(i))
                {
                    return i;
                }
            }
            return -1;
        }
    }

    /// <summary>
    /// M0'ın geçici, tohumlu, sınırsız rastgele karo kaynağı. Hat kenarı üretmez. Oyun artık
    /// <see cref="TileDeck"/> kullanır; bu kaynak testler ve deneme için kalır.
    /// </summary>
    public sealed class RandomTileSource : ITileSource
    {
        private static readonly EdgeType[] Elements =
        {
            EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt,
        };

        private readonly SeededRandom _random;

        public RandomTileSource(int seed)
        {
            _random = new SeededRandom(seed);
        }

        public int Remaining => TileSources.Unlimited;

        /// <summary>Sınırsız kaynak: ödül karosu bir şey değiştirmez.</summary>
        public void AddTiles(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Eklenecek karo sayısı negatif olamaz.");
            }
        }

        public bool TryDraw(out Tile tile)
        {
            var edges = new EdgeType[CellEdges.Count]; // hepsi Nötr

            int roll = _random.NextInt(100);
            int typeCount = roll < 10 ? 0 : roll < 60 ? 1 : roll < 90 ? 2 : 3;
            int maxArc = typeCount == 1 ? CellEdges.Count : 3;

            for (int t = 0; t < typeCount; t++)
            {
                EdgeType type = Elements[_random.NextInt(Elements.Length)];
                int start = _random.NextInt(CellEdges.Count);
                int length = 1 + _random.NextInt(maxArc);
                for (int k = 0; k < length; k++)
                {
                    int index = (start + k) % CellEdges.Count;
                    if (edges[index] == EdgeType.Neutral)
                    {
                        edges[index] = type;
                    }
                }
            }

            tile = Tile.FromEdges(edges);
            return true;
        }

        public bool TryPeek(int offset, out Tile tile)
        {
            if (offset < 0)
            {
                tile = default;
                return false;
            }
            uint saved = _random.State;
            tile = default;
            for (int i = 0; i <= offset; i++)
            {
                TryDraw(out tile);
            }
            _random.Restore(saved);
            return true;
        }

        public TileSourceState SaveState() => new TileSourceState(0, 0, _random.State);

        public void RestoreState(TileSourceState state) => _random.Restore(state.Random);

        /// <summary>Sınırsız kaynakta alta gönderme ve deste girdisi yoktur.</summary>
        public bool CanSendToBottom(bool paid) => false;

        public int DrawnIndex => -1;

        public bool TrySendDrawnToBottom(bool paid, out Tile removed, out int newEntry)
        {
            removed = default;
            newEntry = -1;
            return false;
        }
    }

    /// <summary>Verilen karoları sırayla, bitince baştan veren sınırsız kaynak (test ve deneme için).</summary>
    public sealed class FixedTileSource : ITileSource
    {
        private readonly Tile[] _tiles;
        private int _next;

        public FixedTileSource(params Tile[] tiles)
        {
            if (tiles == null)
            {
                throw new ArgumentNullException(nameof(tiles));
            }
            if (tiles.Length == 0)
            {
                throw new ArgumentException("En az bir karo gerekir.", nameof(tiles));
            }
            _tiles = (Tile[])tiles.Clone();
        }

        public int Remaining => TileSources.Unlimited;

        /// <summary>Sınırsız kaynak: ödül karosu bir şey değiştirmez.</summary>
        public void AddTiles(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Eklenecek karo sayısı negatif olamaz.");
            }
        }

        public bool TryDraw(out Tile tile)
        {
            tile = _tiles[_next];
            _next = (_next + 1) % _tiles.Length;
            return true;
        }

        public bool TryPeek(int offset, out Tile tile)
        {
            if (offset < 0)
            {
                tile = default;
                return false;
            }
            tile = _tiles[(_next + offset) % _tiles.Length];
            return true;
        }

        public TileSourceState SaveState() => new TileSourceState(_next, _tiles.Length, 1u);

        public void RestoreState(TileSourceState state)
        {
            if (state.Next < 0 || state.Next >= _tiles.Length)
            {
                throw new ArgumentException("Bu kaynağa ait bir durum değil.", nameof(state));
            }
            _next = state.Next;
        }

        /// <summary>Sınırsız kaynakta alta gönderme ve deste girdisi yoktur.</summary>
        public bool CanSendToBottom(bool paid) => false;

        public int DrawnIndex => -1;

        public bool TrySendDrawnToBottom(bool paid, out Tile removed, out int newEntry)
        {
            removed = default;
            newEntry = -1;
            return false;
        }
    }
}

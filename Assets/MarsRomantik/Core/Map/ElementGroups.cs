using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Map
{
    /// <summary>Bir element grubunun o anki durumu (GDD bölüm 6).</summary>
    public readonly struct ElementGroup
    {
        public ElementGroup(int id, EdgeType type, int size, int openEdges, int blockCount)
        {
            Id = id;
            Type = type;
            Size = size;
            OpenEdges = openEdges;
            BlockCount = blockCount;
        }

        /// <summary>
        /// Grubun o anki kimliği. Gruplar birleşince kimlik değişebilir; yalnızca aynı anda sorulan iki kenarın aynı
        /// grupta olup olmadığını karşılaştırmak için kullanılır, saklanmaz.
        /// </summary>
        public int Id { get; }

        /// <summary>Grubun elementi (Daire, Üçgen, Kare, Artı ya da Şimşek).</summary>
        public EdgeType Type { get; }

        /// <summary>Grup büyüklüğü: gruptaki kenar sayısı.</summary>
        public int Size { get; }

        /// <summary>Grubun boş hücreye bakan kenar sayısı.</summary>
        public int OpenEdges { get; }

        /// <summary>Gruptaki blok sayısı.</summary>
        public int BlockCount { get; }

        /// <summary>Açık kenarı kalmayan grup kapalıdır.</summary>
        public bool IsClosed => OpenEdges == 0;
    }

    /// <summary>
    /// Element blokları ve grupları (Backlog M2-1, GDD bölüm 6). Bir karoda bitişik duran aynı element kenarları bir
    /// bloktur (5 ile 0 bitişiktir); uyumlu iki kenarın blokları aynı gruptadır. Nötr ve hat blok oluşturmaz.
    /// <para>
    /// Harita her yerleştirmede <see cref="OnPlaced"/> çağırır; güncelleme yalnızca yeni karoya ve altı komşusuna
    /// bakar (artımlı, haritanın tamamı taranmaz). Gruplar ağaç olarak tutulur (birleşimde küçük grup büyüğün altına
    /// girer, yol sıkıştırılmaz); böylece her değişiklik bir günlüğe yazılır ve son yerleştirme
    /// (<see cref="OnRemoved"/>, geri alma) günlük geri sarılarak birebir geri alınır.
    /// </para>
    /// <para>
    /// Grup kimliği (<see cref="ElementGroup.Id"/>) kök bloğun numarasıdır; birleşmede değişir, saklanmaz. Yerleştirmeden
    /// önce değişimi önizlemek (M2-5) ve bir hamlenin hangi grupları büyüttüğünü ya da kapattığını bildirmek (M3
    /// görevleri) ihtiyaç doğunca bu sınıfa eklenecek (konsey, Parça 12).
    /// </para>
    /// </summary>
    public sealed class ElementGroups
    {
        // Blok başına (blok kimliği = dizin). Kök bloklar grubun toplamlarını tutar.
        private readonly List<int> _parent = new List<int>();
        private readonly List<int> _size = new List<int>();
        private readonly List<int> _open = new List<int>();
        private readonly List<int> _blocks = new List<int>();
        private readonly List<EdgeType> _type = new List<EdgeType>();

        // Hücre → altı kenarın blok kimliği (element olmayan kenar −1).
        private readonly Dictionary<HexCoord, int[]> _edgeBlocks = new Dictionary<HexCoord, int[]>();

        // Geri sarma günlüğü: her değişiklikten önce eski değer yazılır. Her yerleştirme bir çerçeve açar. Oyun yalnızca
        // tek adım geri alır, ama günlük bilerek kırpılmaz: hamle başına birkaç düzine kayıt, blok listeleriyle aynı
        // mertebede büyür. İleride kaydet/yükle gelirse günlüğü sıfırlayan bir nokta eklenir.
        private readonly List<LogEntry> _log = new List<LogEntry>();
        private readonly List<Frame> _frames = new List<Frame>();
        private readonly int[] _scratch = new int[HexDirections.Count];

        private enum Field : byte
        {
            Parent,
            Size,
            Open,
            Blocks,
        }

        private readonly struct LogEntry
        {
            public LogEntry(Field field, int block, int old)
            {
                Field = field;
                Block = block;
                Old = old;
            }

            public Field Field { get; }
            public int Block { get; }
            public int Old { get; }
        }

        private readonly struct Frame
        {
            public Frame(HexCoord cell, int blockCount, int logCount, int groupCount)
            {
                Cell = cell;
                BlockCount = blockCount;
                LogCount = logCount;
                GroupCount = groupCount;
            }

            public HexCoord Cell { get; }
            public int BlockCount { get; }
            public int LogCount { get; }
            public int GroupCount { get; }
        }

        /// <summary>Haritadaki element grubu sayısı.</summary>
        public int GroupCount { get; private set; }

        /// <summary>Haritadaki blok sayısı.</summary>
        public int BlockCount => _parent.Count;

        /// <summary>
        /// Karonun bloklarını hesaplar (GDD 6): <paramref name="blockOfEdge"/>'in her kenarına karodaki blok sırası
        /// (0'dan başlar) yazılır, element olmayan kenara −1. Blok sayısını döndürür. Altı kenarı aynı element olan karo
        /// tek bloktur; bitişik olmayan aynı tip kenarlar ayrı bloklardır; 5 ile 0 bitişiktir.
        /// </summary>
        public static int ComputeBlocks(Tile tile, int[] blockOfEdge)
        {
            if (blockOfEdge == null || blockOfEdge.Length != HexDirections.Count)
            {
                throw new ArgumentException("Altı elemanlı dizi gerekir.", nameof(blockOfEdge));
            }
            const int n = HexDirections.Count;
            // Bir bloğun ortasından başlamamak için tipin değiştiği bir kenardan başla; hepsi aynıysa 0'dan.
            int start = 0;
            for (int i = 0; i < n; i++)
            {
                if (tile[(HexDirection)i] != tile[(HexDirection)((i + n - 1) % n)])
                {
                    start = i;
                    break;
                }
            }
            int count = 0;
            EdgeType previous = EdgeType.Neutral;
            for (int k = 0; k < n; k++)
            {
                int i = (start + k) % n;
                EdgeType type = tile[(HexDirection)i];
                if (!EdgeTypes.IsElement(type))
                {
                    blockOfEdge[i] = -1;
                }
                else if (k > 0 && type == previous)
                {
                    blockOfEdge[i] = count - 1; // önceki kenarın bloğu sürer
                }
                else
                {
                    blockOfEdge[i] = count++;
                }
                previous = type;
            }
            return count;
        }

        /// <summary>Hücredeki karonun bu kenarı bir element grubundaysa grubunu verir.</summary>
        public bool TryGetGroup(HexCoord cell, HexDirection edge, out ElementGroup group)
        {
            group = default;
            if (!_edgeBlocks.TryGetValue(cell, out int[] blocks))
            {
                return false;
            }
            int block = blocks[(int)edge];
            if (block < 0)
            {
                return false;
            }
            group = Describe(Find(block));
            return true;
        }

        /// <summary>Hücredeki karonun bu kenarının karodaki bloğunun kimliği; element değilse −1. Boş hücrede −1.</summary>
        public int BlockAt(HexCoord cell, HexDirection edge)
        {
            return _edgeBlocks.TryGetValue(cell, out int[] blocks) ? blocks[(int)edge] : -1;
        }

        /// <summary>Tüm gruplar, kimliğe göre sıralı (yeni bir liste).</summary>
        public List<ElementGroup> GetGroups()
        {
            var groups = new List<ElementGroup>(GroupCount);
            for (int block = 0; block < _parent.Count; block++)
            {
                if (_parent[block] == block)
                {
                    groups.Add(Describe(block));
                }
            }
            return groups;
        }

        /// <summary>
        /// Karo hücreye kondu (harita çağırır). Yalnızca yeni karo ve altı komşusu işlenir. Dolu hücreler (başlangıç
        /// karosu dahil) bu yapıda kayıtlı olduğu için haritaya sorulmaz.
        /// </summary>
        internal void OnPlaced(HexCoord cell, Tile tile)
        {
            _frames.Add(new Frame(cell, _parent.Count, _log.Count, GroupCount));

            int localCount = ComputeBlocks(tile, _scratch);
            int first = _parent.Count;
            var edgeBlocks = new int[HexDirections.Count];
            for (int b = 0; b < localCount; b++)
            {
                _parent.Add(first + b);
                _size.Add(0);
                _open.Add(0);
                _blocks.Add(1);
                _type.Add(EdgeType.Neutral);
            }
            for (int i = 0; i < HexDirections.Count; i++)
            {
                int local = _scratch[i];
                edgeBlocks[i] = local < 0 ? -1 : first + local;
                if (local >= 0)
                {
                    _size[first + local]++; // yeni bloklar henüz günlüğe girmez; geri almada tümüyle atılır
                    _type[first + local] = tile[(HexDirection)i];
                }
            }
            _edgeBlocks.Add(cell, edgeBlocks);
            GroupCount += localCount;

            for (int i = 0; i < HexDirections.Count; i++)
            {
                var direction = (HexDirection)i;
                int mine = edgeBlocks[i];
                HexCoord neighborCell = cell.Neighbor(direction);
                if (!_edgeBlocks.TryGetValue(neighborCell, out int[] neighborBlocks))
                {
                    if (mine >= 0)
                    {
                        AddOpen(Find(mine), 1); // boş hücreye bakan kenar açıktır
                    }
                    continue;
                }

                // Komşunun bu hücreye bakan kenarı az önce boşa bakıyordu (açıktı); artık kapandı.
                int theirs = neighborBlocks[(int)HexDirections.Opposite(direction)];
                if (theirs >= 0)
                {
                    AddOpen(Find(theirs), -1);
                }
                if (mine >= 0 && theirs >= 0 && _type[mine] == _type[theirs])
                {
                    Union(mine, theirs);
                }
            }
        }

        /// <summary>
        /// Son konan karo kaldırıldı (geri alma; harita çağırır). Yalnızca en son yerleştirme geri alınabilir.
        /// </summary>
        internal void OnRemoved(HexCoord cell)
        {
            if (_frames.Count == 0 || _frames[_frames.Count - 1].Cell != cell)
            {
                throw new InvalidOperationException("Gruplar yalnızca son yerleştirmeyi geri alabilir.");
            }
            Frame frame = _frames[_frames.Count - 1];
            _frames.RemoveAt(_frames.Count - 1);
            for (int i = _log.Count - 1; i >= frame.LogCount; i--)
            {
                LogEntry entry = _log[i];
                switch (entry.Field)
                {
                    case Field.Parent:
                        _parent[entry.Block] = entry.Old;
                        break;
                    case Field.Size:
                        _size[entry.Block] = entry.Old;
                        break;
                    case Field.Open:
                        _open[entry.Block] = entry.Old;
                        break;
                    case Field.Blocks:
                        _blocks[entry.Block] = entry.Old;
                        break;
                    default:
                        throw new InvalidOperationException("Bilinmeyen alan: " + entry.Field);
                }
            }
            _log.RemoveRange(frame.LogCount, _log.Count - frame.LogCount);
            int removed = _parent.Count - frame.BlockCount;
            _parent.RemoveRange(frame.BlockCount, removed);
            _size.RemoveRange(frame.BlockCount, removed);
            _open.RemoveRange(frame.BlockCount, removed);
            _blocks.RemoveRange(frame.BlockCount, removed);
            _type.RemoveRange(frame.BlockCount, removed);
            _edgeBlocks.Remove(cell);
            GroupCount = frame.GroupCount;
        }

        private ElementGroup Describe(int root)
        {
            return new ElementGroup(root, _type[root], _size[root], _open[root], _blocks[root]);
        }

        private int Find(int block)
        {
            while (_parent[block] != block)
            {
                block = _parent[block];
            }
            return block;
        }

        private void AddOpen(int root, int delta)
        {
            Set(Field.Open, root, _open[root] + delta);
        }

        private void Union(int a, int b)
        {
            int rootA = Find(a);
            int rootB = Find(b);
            if (rootA == rootB)
            {
                return; // başka bir kenardan zaten birleşmiş (ör. aynı karonun iki kenarı aynı bloğa bakıyor)
            }
            if (_size[rootA] < _size[rootB])
            {
                (rootA, rootB) = (rootB, rootA);
            }
            Set(Field.Parent, rootB, rootA);
            Set(Field.Size, rootA, _size[rootA] + _size[rootB]);
            Set(Field.Open, rootA, _open[rootA] + _open[rootB]);
            Set(Field.Blocks, rootA, _blocks[rootA] + _blocks[rootB]);
            GroupCount--;
        }

        private void Set(Field field, int block, int value)
        {
            List<int> list;
            switch (field)
            {
                case Field.Parent:
                    list = _parent;
                    break;
                case Field.Size:
                    list = _size;
                    break;
                case Field.Open:
                    list = _open;
                    break;
                case Field.Blocks:
                    list = _blocks;
                    break;
                default:
                    throw new InvalidOperationException("Bilinmeyen alan: " + field);
            }
            _log.Add(new LogEntry(field, block, list[block]));
            list[block] = value;
        }
    }
}

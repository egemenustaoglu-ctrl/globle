using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Map
{
    /// <summary>Bir element grubunun o anki durumu (GDD bölüm 6–7).</summary>
    public readonly struct ElementGroup
    {
        public ElementGroup(int id, EdgeType type, int size, int openEdges, int blockCount, bool isEnergized, int adaptiveOpen = 0)
        {
            AdaptiveOpen = adaptiveOpen;
            Id = id;
            Type = type;
            Size = size;
            OpenEdges = openEdges;
            BlockCount = blockCount;
            IsEnergized = isEnergized;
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

        /// <summary>
        /// Grup enerjili mi (GDD 7, Backlog M2-3): grubun kenarı bulunan karolardan en az biri aktif Şimşek kenarı
        /// taşıyor. Enerji grubun tamamına yayılır.
        /// </summary>
        public bool IsEnergized { get; }

        /// <summary>Açık kenarı kalmayan grup kapalıdır.</summary>
        public bool IsClosed => OpenEdges == 0;

        /// <summary>
        /// Grubun değdiği bukalemun karoların boş hücreye bakan kenarları: grup oradan da büyüyebilir. Kapatma görevine
        /// yük olmasın diye <see cref="OpenEdges"/>'e katılmaz.
        /// </summary>
        public int AdaptiveOpen { get; }

        /// <summary>Grup artık hiç büyüyemez: ne kendi açık kenarı ne de bukalemun karoda boş kenarı kaldı.</summary>
        public bool IsSealed => OpenEdges == 0 && AdaptiveOpen == 0;
    }

    /// <summary>
    /// Element blokları ve grupları (Backlog M2-1, GDD bölüm 6) ve enerji (Backlog M2-3, GDD bölüm 7). Bir karoda bitişik
    /// duran aynı element kenarları bir bloktur (5 ile 0 bitişiktir); uyumlu iki kenarın blokları aynı gruptadır. Nötr
    /// ve hat blok oluşturmaz (hatlar <see cref="TrackNetwork"/>'te).
    /// <para>
    /// <b>Enerji:</b> Şimşek kenarı başka bir Şimşek kenarıyla uyumlu olunca aktiftir; aktif Şimşek kenarı taşıyan karo
    /// enerjilidir. Enerjili karoda kenarı bulunan her grup enerjilidir. Kök, grubunun enerjili karo bağlantısı sayısını
    /// tutar (birleşimde toplanır); sıfırdan büyükse grup enerjilidir. Aktif kenar bir daha pasifleşmez (karo kalkmaz,
    /// yalnızca geri alınır).
    /// </para>
    /// <para>
    /// Harita her yerleştirmede <see cref="OnPlaced"/> çağırır; güncelleme yalnızca yeni karoya ve beş komşusuna bakar
    /// (artımlı). Değişiklikler <see cref="RollbackForest"/> günlüğüne yazılır; son yerleştirme (<see cref="OnRemoved"/>,
    /// geri alma) birebir geri alınır.
    /// </para>
    /// <para>
    /// Grup kimliği (<see cref="ElementGroup.Id"/>) kök bloğun numarasıdır; birleşmede değişir, saklanmaz. Yerleştirmeden
    /// önce değişimi önizlemek (M2-5) ve bir hamlenin hangi grupları büyüttüğünü ya da kapattığını bildirmek (M3
    /// görevleri) ihtiyaç doğunca bu sınıfa eklenecek (konsey, Parça 12).
    /// </para>
    /// </summary>
    public sealed class ElementGroups
    {
        private readonly RollbackForest _forest = new RollbackForest();
        private readonly List<EdgeType> _type = new List<EdgeType>(); // blok başına

        // Hücre → beş kenarın blok kimliği (element olmayan kenar −1). Başlangıç karosu dahil her dolu hücre kayıtlı.
        private readonly Dictionary<CellCoord, int[]> _edgeBlocks = new Dictionary<CellCoord, int[]>();

        // Enerjili karolar ve hangi yerleştirmede enerjilendikleri (geri almada sondan silinir).
        private readonly HashSet<CellCoord> _energized = new HashSet<CellCoord>();
        private readonly HashSet<CellCoord> _adaptive = new HashSet<CellCoord>(); // bukalemun karolar
        private readonly List<CellCoord> _energizedLog = new List<CellCoord>();
        private readonly List<Frame> _frames = new List<Frame>();
        private readonly int[] _scratch = new int[CellEdges.Count];
        private readonly List<CellCoord> _newlyEnergized = new List<CellCoord>();
        private readonly List<int> _roots = new List<int>();

        private readonly struct Frame
        {
            public Frame(CellCoord cell, int energizedCount)
            {
                Cell = cell;
                EnergizedCount = energizedCount;
            }

            public CellCoord Cell { get; }
            public int EnergizedCount { get; }
        }

        /// <summary>Haritadaki element grubu sayısı.</summary>
        public int GroupCount => _forest.RootCount;

        /// <summary>Haritadaki blok sayısı.</summary>
        public int BlockCount => _forest.NodeCount;

        /// <summary>Enerjili karo sayısı (aktif Şimşek kenarı taşıyan karolar).</summary>
        public int EnergizedTileCount => _energized.Count;

        /// <summary>
        /// Karonun bloklarını hesaplar (GDD 6): <paramref name="blockOfEdge"/>'in her kenarına karodaki blok sırası
        /// (0'dan başlar) yazılır, element olmayan kenara −1. Blok sayısını döndürür. Beş kenarı aynı element olan karo
        /// tek bloktur; bitişik olmayan aynı tip kenarlar ayrı bloklardır; 5 ile 0 bitişiktir.
        /// </summary>
        public static int ComputeBlocks(Tile tile, int[] blockOfEdge)
        {
            if (blockOfEdge == null || blockOfEdge.Length != CellEdges.Count)
            {
                throw new ArgumentException("Beş elemanlı dizi gerekir.", nameof(blockOfEdge));
            }
            const int n = CellEdges.Count;
            // Bir bloğun ortasından başlamamak için tipin değiştiği bir kenardan başla; hepsi aynıysa 0'dan.
            int start = 0;
            for (int i = 0; i < n; i++)
            {
                if (tile[(CellEdge)i] != tile[(CellEdge)((i + n - 1) % n)])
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
                EdgeType type = tile[(CellEdge)i];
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
        public bool TryGetGroup(CellCoord cell, CellEdge edge, out ElementGroup group)
        {
            group = default;
            int block = BlockAt(cell, edge);
            if (block < 0)
            {
                return false;
            }
            group = Describe(_forest.Find(block));
            return true;
        }

        /// <summary>Bloğun (kimliği haritada kalıcıdır) şimdiki grubu; görevler buna bağlanır.</summary>
        public ElementGroup GroupOfBlock(int block)
        {
            if (block < 0 || block >= _forest.NodeCount)
            {
                throw new ArgumentOutOfRangeException(nameof(block), block, "Haritada böyle bir blok yok.");
            }
            return Describe(_forest.Find(block));
        }

        /// <summary>
        /// Bloğun grubu bundan sonra enerjilenebilir mi: zaten enerjili, ya da grubun kenarı bulunan karolardan birinde boş
        /// hücreye bakan bir Şimşek kenarı var (oraya gelecek bir Şimşek o karoyu enerjiler). Haritanın tamamına bakar;
        /// yalnızca grup kapandığında (Enerji görevinin düşmesi için) çağrılır.
        /// </summary>
        public bool CanStillBeEnergized(int block)
        {
            int root = GroupOfBlock(block).Id;
            if (_forest.Mark(root) > 0)
            {
                return true;
            }
            foreach (KeyValuePair<CellCoord, int[]> pair in _edgeBlocks)
            {
                int[] blocks = pair.Value;
                bool inGroup = false;
                foreach (int b in blocks)
                {
                    if (b >= 0 && _forest.Find(b) == root)
                    {
                        inGroup = true;
                        break;
                    }
                }
                if (!inGroup)
                {
                    continue;
                }
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    if (blocks[i] >= 0 && _type[blocks[i]] == EdgeType.Bolt
                        && !_edgeBlocks.ContainsKey(pair.Key.Neighbor((CellEdge)i)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Bloğun grubunun açık kenarları (boş hücreye bakan kenarlar), hücre ve kenar sırasıyla listeye eklenir (Backlog
        /// M3-4: görev işaretinin üzerine gelince vurgulanır). Sayısı <see cref="ElementGroup.OpenEdges"/>'e eşittir.
        /// Haritanın tamamına bakar; yalnızca vurgu değişince çağrılır.
        /// </summary>
        /// <param name="includeAdaptive">Grubun değdiği bukalemun karoların boş kenarları da eklensin mi (grup oradan büyüyebilir).</param>
        public void GetOpenEdges(int block, List<(CellCoord cell, CellEdge edge)> into, bool includeAdaptive = false)
        {
            if (into == null)
            {
                throw new ArgumentNullException(nameof(into));
            }
            int root = GroupOfBlock(block).Id;
            var cells = new List<CellCoord>(_edgeBlocks.Keys);
            cells.Sort((a, b) => a.CompareTo(b)); // sözlük sırasına güvenilmez
            foreach (CellCoord cell in cells)
            {
                int[] blocks = _edgeBlocks[cell];
                bool throughAdaptive = includeAdaptive && _adaptive.Contains(cell) && IsInGroup(blocks, root);
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    if ((throughAdaptive || (blocks[i] >= 0 && _forest.Find(blocks[i]) == root))
                        && !_edgeBlocks.ContainsKey(cell.Neighbor((CellEdge)i)))
                    {
                        into.Add((cell, (CellEdge)i));
                    }
                }
            }
        }

        private bool IsInGroup(int[] blocks, int root)
        {
            foreach (int block in blocks)
            {
                if (block >= 0 && _forest.Find(block) == root)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Hücredeki karonun bir kenarı bu bloğun grubunda mı.</summary>
        public bool TouchesGroup(CellCoord cell, int block)
        {
            return _edgeBlocks.TryGetValue(cell, out int[] blocks) && IsInGroup(blocks, GroupOfBlock(block).Id);
        }

        /// <summary>Hücredeki karonun bu kenarının bloğunun kimliği; element değilse ya da hücre boşsa −1.</summary>
        public int BlockAt(CellCoord cell, CellEdge edge)
        {
            return _edgeBlocks.TryGetValue(cell, out int[] blocks) ? blocks[(int)edge] : -1;
        }

        /// <summary>Hücredeki karo enerjili mi (aktif Şimşek kenarı taşıyor).</summary>
        public bool IsEnergizedTile(CellCoord cell) => _energized.Contains(cell);

        /// <summary>Tüm gruplar, kimliğe göre sıralı (yeni bir liste).</summary>
        public List<ElementGroup> GetGroups()
        {
            var groups = new List<ElementGroup>(GroupCount);
            GetGroups(groups);
            return groups;
        }

        /// <summary>Tüm grupları verilen listeye ekler (bellek ayırmaz).</summary>
        public void GetGroups(List<ElementGroup> into)
        {
            for (int block = 0; block < _forest.NodeCount; block++)
            {
                if (_forest.IsRoot(block))
                {
                    into.Add(Describe(block));
                }
            }
        }

        /// <summary>
        /// Karo hücreye kondu (harita çağırır). Yalnızca yeni karo ve beş komşusu işlenir. Dolu hücreler (başlangıç
        /// karosu dahil) bu yapıda kayıtlı olduğu için haritaya sorulmaz.
        /// </summary>
        internal void OnPlaced(CellCoord cell, Tile tile)
        {
            _forest.BeginFrame();
            _frames.Add(new Frame(cell, _energizedLog.Count));

            int localCount = ComputeBlocks(tile, _scratch);
            var localSize = new int[localCount];
            var localType = new EdgeType[localCount];
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (_scratch[i] >= 0)
                {
                    localSize[_scratch[i]]++;
                    localType[_scratch[i]] = tile[(CellEdge)i];
                }
            }
            int first = _forest.NodeCount;
            for (int b = 0; b < localCount; b++)
            {
                _forest.Add(localSize[b]);
                _type.Add(localType[b]);
            }
            var edgeBlocks = new int[CellEdges.Count];
            for (int i = 0; i < CellEdges.Count; i++)
            {
                edgeBlocks[i] = _scratch[i] < 0 ? -1 : first + _scratch[i];
            }
            _edgeBlocks.Add(cell, edgeBlocks);
            AdaptEdges(cell, edgeBlocks, tile.IsAdaptive);

            _newlyEnergized.Clear();
            for (int i = 0; i < CellEdges.Count; i++)
            {
                var direction = (CellEdge)i;
                int mine = edgeBlocks[i];
                CellCoord neighborCell = cell.Neighbor(direction);
                if (!_edgeBlocks.TryGetValue(neighborCell, out int[] neighborBlocks))
                {
                    if (mine >= 0)
                    {
                        _forest.AddOpen(_forest.Find(mine), 1); // boş hücreye bakan kenar açıktır
                    }
                    continue;
                }

                // Komşunun bu hücreye bakan kenarı az önce boşa bakıyordu (açıktı); artık kapandı.
                int theirs = neighborBlocks[(int)CellEdges.Opposite(direction)];
                if (theirs >= 0 && !_adaptive.Contains(neighborCell)) // bukalemunun bu kenarı açık sayılmıyordu
                {
                    _forest.AddOpen(_forest.Find(theirs), -1);
                }
                if (mine >= 0 && theirs >= 0 && _type[mine] == _type[theirs])
                {
                    _forest.Union(mine, theirs);
                    if (_type[mine] == EdgeType.Bolt)
                    {
                        // İki Şimşek kenarı uyumlu: ikisi de aktif, iki karo da enerjili.
                        AddEnergized(cell);
                        AddEnergized(neighborCell);
                    }
                }
            }

            // Birleşimlerden sonra: yeni enerjilenen her karo, kenarı bulunan her grubu bir kez işaretler.
            foreach (CellCoord energized in _newlyEnergized)
            {
                _roots.Clear();
                foreach (int block in _edgeBlocks[energized])
                {
                    if (block < 0)
                    {
                        continue;
                    }
                    int root = _forest.Find(block);
                    if (!_roots.Contains(root))
                    {
                        _roots.Add(root);
                        _forest.AddMark(root, 1);
                    }
                }
            }
        }

        // Bukalemun karo (Ege, 2026-12-03): yeni karonun ve komşularının bukalemun kenarları karşılarındaki tipi alır. Aynı
        // karoda aynı tipteki bütün kenarlar, bitişik olmasalar da tek bloktur (renk karonun içinden geçer).
        private void AdaptEdges(CellCoord cell, int[] edgeBlocks, bool isAdaptive)
        {
            if (isAdaptive)
            {
                _adaptive.Add(cell);
            }
            else if (_adaptive.Count == 0)
            {
                return;
            }
            for (int i = 0; i < CellEdges.Count; i++)
            {
                CellCoord neighbor = cell.Neighbor((CellEdge)i);
                if (!_edgeBlocks.TryGetValue(neighbor, out int[] theirs))
                {
                    continue;
                }
                int back = (int)CellEdges.Opposite((CellEdge)i);
                if (_adaptive.Contains(neighbor))
                {
                    // Komşu bukalemunun bir boş kenarı doldu: ona değen her grup bir çıkış kaybeder.
                    for (int k = 0; k < CellEdges.Count; k++)
                    {
                        if (theirs[k] >= 0 && Array.IndexOf(theirs, theirs[k]) == k)
                        {
                            _forest.AddAdaptiveOpen(_forest.Find(theirs[k]), -1);
                        }
                    }
                    if (edgeBlocks[i] >= 0)
                    {
                        Adapt(neighbor, theirs, back, _type[edgeBlocks[i]]);
                    }
                }
                else if (isAdaptive && theirs[back] >= 0)
                {
                    Adapt(cell, edgeBlocks, i, _type[theirs[back]]);
                }
            }
        }

        private void Adapt(CellCoord cell, int[] blocks, int edge, EdgeType type)
        {
            foreach (int block in blocks)
            {
                if (block >= 0 && _type[block] == type)
                {
                    blocks[edge] = block;
                    _forest.AddSize(_forest.Find(block), 1);
                    return;
                }
            }
            int added = _forest.Add(1);
            _type.Add(type);
            blocks[edge] = added;
            int open = 0;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                open += _edgeBlocks.ContainsKey(cell.Neighbor((CellEdge)i)) ? 0 : 1;
            }
            _forest.AddAdaptiveOpen(added, open);
            if (_energized.Contains(cell))
            {
                _forest.AddMark(added, 1);
            }
        }

        private void AddEnergized(CellCoord cell)
        {
            if (_energized.Add(cell))
            {
                _energizedLog.Add(cell);
                _newlyEnergized.Add(cell);
            }
        }

        /// <summary>
        /// Son konan karo kaldırıldı (geri alma; harita çağırır). Yalnızca en son yerleştirme geri alınabilir.
        /// </summary>
        internal void OnRemoved(CellCoord cell)
        {
            if (_frames.Count == 0 || _frames[_frames.Count - 1].Cell != cell)
            {
                throw new InvalidOperationException("Gruplar yalnızca son yerleştirmeyi geri alabilir.");
            }
            Frame frame = _frames[_frames.Count - 1];
            _frames.RemoveAt(_frames.Count - 1);
            _forest.RollbackFrame();
            _type.RemoveRange(_forest.NodeCount, _type.Count - _forest.NodeCount);
            for (int i = _energizedLog.Count - 1; i >= frame.EnergizedCount; i--)
            {
                _energized.Remove(_energizedLog[i]);
            }
            _energizedLog.RemoveRange(frame.EnergizedCount, _energizedLog.Count - frame.EnergizedCount);
            _edgeBlocks.Remove(cell);
            _adaptive.Remove(cell);
            for (int i = 0; i < CellEdges.Count && _adaptive.Count > 0; i++)
            {
                CellCoord neighbor = cell.Neighbor((CellEdge)i);
                if (_adaptive.Contains(neighbor))
                {
                    _edgeBlocks[neighbor][(int)CellEdges.Opposite((CellEdge)i)] = -1; // kenar yeniden renksiz
                }
            }
        }

        private ElementGroup Describe(int root)
        {
            return new ElementGroup(root, _type[root], _forest.Size(root), _forest.Open(root), _forest.Count(root),
                _forest.Mark(root) > 0, _forest.AdaptiveOpen(root));
        }
    }
}

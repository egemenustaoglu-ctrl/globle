using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Map
{
    /// <summary>Bir hattın o anki durumu (GDD bölüm 6).</summary>
    public readonly struct TrackLine
    {
        public TrackLine(int id, int length, int openEnds, int adaptiveOpen = 0)
        {
            AdaptiveOpen = adaptiveOpen;
            Id = id;
            Length = length;
            OpenEnds = openEnds;
        }

        /// <summary>Hattın o anki kimliği; birleşmede değişebilir, saklanmaz.</summary>
        public int Id { get; }

        /// <summary>Hat uzunluğu: hattaki karo sayısı (kenar sayısı değil).</summary>
        public int Length { get; }

        /// <summary>Açık uç sayısı: hattın boş hücreye bakan hat kenarları.</summary>
        public int OpenEnds { get; }

        /// <summary>Açık ucu kalmayan hat kapalıdır.</summary>
        public bool IsClosed => OpenEnds == 0;

        /// <summary>Hattın geçtiği bukalemun karoların boş hücreye bakan kenarları: hat oradan da uzayabilir.</summary>
        public int AdaptiveOpen { get; }

        /// <summary>Hat artık hiç uzayamaz.</summary>
        public bool IsSealed => OpenEnds == 0 && AdaptiveOpen == 0;
    }

    /// <summary>
    /// Hatlar (Backlog M2-2, GDD bölüm 6). Hat karonun içinden geçer: aynı karodaki tüm hat kenarları, bitişik olsun
    /// olmasın, birbirine bağlıdır; bu yüzden her hat karosu tek bir düğümdür. Uyumlu hat kenarlarıyla bağlanan karolar
    /// tek hattır. Hat üretmez; skora girmez.
    /// <para>
    /// Hat kısıtı (bir hat kenarının karşısına yalnızca hat kenarı gelir) harita tarafından yerleştirmeden önce
    /// denetlenir; bu yüzden bir hat kenarının karşısı ya boş hücre ya da başka bir hat kenarıdır. Güncelleme artımlıdır;
    /// son yerleştirme <see cref="RollbackForest"/> ile birebir geri alınır.
    /// </para>
    /// </summary>
    public sealed class TrackNetwork
    {
        private readonly RollbackForest _forest = new RollbackForest();
        private readonly Dictionary<CellCoord, int> _nodeOf = new Dictionary<CellCoord, int>();
        private readonly Dictionary<CellCoord, int> _trackMask = new Dictionary<CellCoord, int>();
        private readonly HashSet<CellCoord> _adaptive = new HashSet<CellCoord>(); // bukalemun karolar
        private readonly List<CellCoord> _frames = new List<CellCoord>();
        private readonly Func<CellCoord, bool> _isOccupied;

        /// <param name="isOccupied">
        /// Hücre dolu mu (harita verir). Delik kuralında (beş komşusu dolu delikte hat kısıtı aranmaz) bir hat kenarı dolu
        /// ama hatsız bir karoya bakabilir: o uç kapanmıştır, açık sayılmaz.
        /// </param>
        public TrackNetwork(Func<CellCoord, bool> isOccupied = null)
        {
            _isOccupied = isOccupied ?? (_ => false);
        }

        /// <summary>Haritadaki hat sayısı.</summary>
        public int LineCount => _forest.RootCount;

        /// <summary>Hat taşıyan karo sayısı.</summary>
        public int TrackTileCount => _forest.NodeCount;

        /// <summary>Hücredeki karonun hat düğümü (kimliği haritada kalıcıdır; görevler buna bağlanır); hat yoksa −1.</summary>
        public int NodeAt(CellCoord cell) => _nodeOf.TryGetValue(cell, out int node) ? node : -1;

        /// <summary>Düğümün şimdiki hattı.</summary>
        public TrackLine LineOfNode(int node)
        {
            if (node < 0 || node >= _forest.NodeCount)
            {
                throw new ArgumentOutOfRangeException(nameof(node), node, "Haritada böyle bir hat düğümü yok.");
            }
            return Describe(_forest.Find(node));
        }

        /// <summary>Hücredeki karo hat taşıyorsa hattını verir.</summary>
        public bool TryGetLine(CellCoord cell, out TrackLine line)
        {
            line = default;
            if (!_nodeOf.TryGetValue(cell, out int node))
            {
                return false;
            }
            line = Describe(_forest.Find(node));
            return true;
        }

        /// <summary>
        /// Düğümün hattının açık uçları (boş hücreye bakan hat kenarları), hücre ve kenar sırasıyla listeye eklenir (Backlog
        /// M3-4). Sayısı <see cref="TrackLine.OpenEnds"/>'e eşittir. Hat kısıtı gereği hat kenarının karşısı ya boş hücre ya
        /// da başka bir hat kenarıdır.
        /// </summary>
        /// <param name="includeAdaptive">Hattın geçtiği bukalemun karoların boş kenarları da eklensin mi.</param>
        public void GetOpenEnds(int node, List<(CellCoord cell, CellEdge edge)> into, bool includeAdaptive = false)
        {
            if (into == null)
            {
                throw new ArgumentNullException(nameof(into));
            }
            int root = _forest.Find(LineOfNode(node).Id);
            var cells = new List<CellCoord>(_trackMask.Keys);
            cells.Sort((a, b) => a.CompareTo(b));
            foreach (CellCoord cell in cells)
            {
                if (_forest.Find(_nodeOf[cell]) != root)
                {
                    continue;
                }
                int mask = includeAdaptive && _adaptive.Contains(cell) ? (1 << CellEdges.Count) - 1 : _trackMask[cell];
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    if ((mask & (1 << i)) != 0 && !_trackMask.ContainsKey(cell.Neighbor((CellEdge)i)) && !_isOccupied(cell.Neighbor((CellEdge)i)))
                    {
                        into.Add((cell, (CellEdge)i));
                    }
                }
            }
        }

        /// <summary>Tüm hatlar (yeni bir liste).</summary>
        public List<TrackLine> GetLines()
        {
            var lines = new List<TrackLine>(LineCount);
            for (int node = 0; node < _forest.NodeCount; node++)
            {
                if (_forest.IsRoot(node))
                {
                    lines.Add(Describe(node));
                }
            }
            return lines;
        }

        /// <summary>Karo hücreye kondu (harita çağırır, hat kısıtı denetlendikten sonra).</summary>
        internal void OnPlaced(CellCoord cell, Tile tile)
        {
            _forest.BeginFrame();
            _frames.Add(cell);

            int mask = 0;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (tile.IsAdaptive ? FacesHere(cell.Neighbor((CellEdge)i), (CellEdge)i) : tile[(CellEdge)i] == EdgeType.Track)
                {
                    mask |= 1 << i; // bukalemun karo, karşısındaki hattı sürdürür
                }
            }
            if (tile.IsAdaptive)
            {
                _adaptive.Add(cell);
            }
            int node = -1;
            if (mask != 0)
            {
                node = _forest.Add(1); // büyüklük = karo sayısı
                _nodeOf.Add(cell, node);
                _trackMask.Add(cell, mask);
                if (tile.IsAdaptive)
                {
                    _forest.AddAdaptiveOpen(node, OpenSides(cell, cell));
                }
            }
            for (int i = 0; i < CellEdges.Count && _adaptive.Count > 0; i++)
            {
                CellCoord neighbor = cell.Neighbor((CellEdge)i);
                if (_adaptive.Contains(neighbor))
                {
                    AdaptNeighbor(neighbor, (int)CellEdges.Opposite((CellEdge)i), (mask & (1 << i)) != 0, cell);
                }
            }

            for (int i = 0; i < CellEdges.Count; i++)
            {
                var direction = (CellEdge)i;
                CellCoord neighborCell = cell.Neighbor(direction);
                bool neighborFacesHere = FacesHere(neighborCell, direction);
                if (neighborFacesHere && !_adaptive.Contains(neighborCell)) // bukalemunun bu kenarı açık sayılmıyordu
                {
                    // Komşunun bu hücreye bakan hat ucu artık açık değil.
                    _forest.AddOpen(_forest.Find(_nodeOf[neighborCell]), -1);
                }
                if ((mask & (1 << i)) == 0)
                {
                    continue;
                }
                if (neighborFacesHere)
                {
                    _forest.Union(node, _nodeOf[neighborCell]);
                }
                else if (!_isOccupied(neighborCell))
                {
                    // Komşu hücre boş: açık uç. (Dolu ama hatsız komşu yalnızca delik kuralında olur: uç kapanmıştır.)
                    _forest.AddOpen(_forest.Find(node), 1);
                }
            }
        }

        private bool FacesHere(CellCoord neighbor, CellEdge direction)
        {
            return _trackMask.TryGetValue(neighbor, out int mask) && (mask & (1 << (int)CellEdges.Opposite(direction))) != 0;
        }

        // Karonun boş hücreye bakan kenarları; şimdi konan hücre (haritada henüz yok) dolu sayılır.
        private int OpenSides(CellCoord cell, CellCoord placing)
        {
            int open = 0;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                CellCoord neighbor = cell.Neighbor((CellEdge)i);
                open += neighbor == placing || _isOccupied(neighbor) ? 0 : 1;
            }
            return open;
        }

        // Komşu bukalemunun boş bir kenarı doldu; yeni karonun hat kenarı geldiyse hat onun içinden sürer.
        private void AdaptNeighbor(CellCoord neighbor, int edge, bool track, CellCoord placing)
        {
            if (_nodeOf.TryGetValue(neighbor, out int node))
            {
                _forest.AddAdaptiveOpen(_forest.Find(node), -1);
            }
            if (!track)
            {
                return;
            }
            if (!_trackMask.TryGetValue(neighbor, out int mask))
            {
                node = _forest.Add(1);
                _nodeOf.Add(neighbor, node);
                _forest.AddAdaptiveOpen(node, OpenSides(neighbor, placing));
            }
            _trackMask[neighbor] = mask | (1 << edge);
        }

        /// <summary>Son konan karo kaldırıldı (geri alma; harita çağırır).</summary>
        internal void OnRemoved(CellCoord cell)
        {
            if (_frames.Count == 0 || _frames[_frames.Count - 1] != cell)
            {
                throw new InvalidOperationException("Hatlar yalnızca son yerleştirmeyi geri alabilir.");
            }
            _frames.RemoveAt(_frames.Count - 1);
            _forest.RollbackFrame();
            _nodeOf.Remove(cell);
            _trackMask.Remove(cell);
            _adaptive.Remove(cell);
            for (int i = 0; i < CellEdges.Count && _adaptive.Count > 0; i++)
            {
                CellCoord neighbor = cell.Neighbor((CellEdge)i);
                if (!_adaptive.Contains(neighbor) || !_trackMask.TryGetValue(neighbor, out int mask))
                {
                    continue;
                }
                mask &= ~(1 << (int)CellEdges.Opposite((CellEdge)i)); // kenar yeniden boşa bakıyor
                if (mask != 0)
                {
                    _trackMask[neighbor] = mask;
                }
                else
                {
                    _trackMask.Remove(neighbor); // hattı bu hamle getirmişti
                    _nodeOf.Remove(neighbor);
                }
            }
        }

        private TrackLine Describe(int root)
        {
            return new TrackLine(root, _forest.Size(root), _forest.Open(root), _forest.AdaptiveOpen(root));
        }
    }
}

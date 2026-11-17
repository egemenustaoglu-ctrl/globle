using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Map
{
    /// <summary>Bir hattın o anki durumu (GDD bölüm 6).</summary>
    public readonly struct TrackLine
    {
        public TrackLine(int id, int length, int openEnds)
        {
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
        private readonly Dictionary<HexCoord, int> _nodeOf = new Dictionary<HexCoord, int>();
        private readonly Dictionary<HexCoord, int> _trackMask = new Dictionary<HexCoord, int>();
        private readonly List<HexCoord> _frames = new List<HexCoord>();

        /// <summary>Haritadaki hat sayısı.</summary>
        public int LineCount => _forest.RootCount;

        /// <summary>Hat taşıyan karo sayısı.</summary>
        public int TrackTileCount => _forest.NodeCount;

        /// <summary>Hücredeki karonun hat düğümü (kimliği haritada kalıcıdır; görevler buna bağlanır); hat yoksa −1.</summary>
        public int NodeAt(HexCoord cell) => _nodeOf.TryGetValue(cell, out int node) ? node : -1;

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
        public bool TryGetLine(HexCoord cell, out TrackLine line)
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
        public void GetOpenEnds(int node, List<(HexCoord cell, HexDirection edge)> into)
        {
            if (into == null)
            {
                throw new ArgumentNullException(nameof(into));
            }
            int root = _forest.Find(LineOfNode(node).Id);
            var cells = new List<HexCoord>(_trackMask.Keys);
            cells.Sort((a, b) => a.Q != b.Q ? a.Q.CompareTo(b.Q) : a.R.CompareTo(b.R));
            foreach (HexCoord cell in cells)
            {
                if (_forest.Find(_nodeOf[cell]) != root)
                {
                    continue;
                }
                int mask = _trackMask[cell];
                for (int i = 0; i < HexDirections.Count; i++)
                {
                    if ((mask & (1 << i)) != 0 && !_trackMask.ContainsKey(cell.Neighbor((HexDirection)i)))
                    {
                        into.Add((cell, (HexDirection)i));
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
        internal void OnPlaced(HexCoord cell, Tile tile)
        {
            _forest.BeginFrame();
            _frames.Add(cell);

            int mask = 0;
            for (int i = 0; i < HexDirections.Count; i++)
            {
                if (tile[(HexDirection)i] == EdgeType.Track)
                {
                    mask |= 1 << i;
                }
            }
            int node = -1;
            if (mask != 0)
            {
                node = _forest.Add(1); // büyüklük = karo sayısı
                _nodeOf.Add(cell, node);
                _trackMask.Add(cell, mask);
            }

            for (int i = 0; i < HexDirections.Count; i++)
            {
                var direction = (HexDirection)i;
                HexCoord neighborCell = cell.Neighbor(direction);
                bool neighborFacesHere = _trackMask.TryGetValue(neighborCell, out int neighborMask)
                    && (neighborMask & (1 << (int)HexDirections.Opposite(direction))) != 0;
                if (neighborFacesHere)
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
                else
                {
                    // Hat kısıtı gereği komşu hücre boştur: açık uç.
                    _forest.AddOpen(_forest.Find(node), 1);
                }
            }
        }

        /// <summary>Son konan karo kaldırıldı (geri alma; harita çağırır).</summary>
        internal void OnRemoved(HexCoord cell)
        {
            if (_frames.Count == 0 || _frames[_frames.Count - 1] != cell)
            {
                throw new InvalidOperationException("Hatlar yalnızca son yerleştirmeyi geri alabilir.");
            }
            _frames.RemoveAt(_frames.Count - 1);
            _forest.RollbackFrame();
            _nodeOf.Remove(cell);
            _trackMask.Remove(cell);
        }

        private TrackLine Describe(int root)
        {
            return new TrackLine(root, _forest.Size(root), _forest.Open(root));
        }
    }
}

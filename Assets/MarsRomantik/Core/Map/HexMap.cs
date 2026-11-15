using System.Collections;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Map
{
    /// <summary>Yerleştirme denemesinin sonucu.</summary>
    public enum PlacementResult
    {
        /// <summary>Yerleştirme geçerli (TryPlace'te: karo yerleştirildi).</summary>
        Ok = 0,

        /// <summary>Hücre dolu.</summary>
        Occupied = 1,

        /// <summary>Hücrenin dolu komşusu yok.</summary>
        NoNeighbor = 2,

        /// <summary>Oturumda elde karo yok (deste bitti); harita bu sonucu vermez.</summary>
        NoHand = 3,
    }

    /// <summary>
    /// Sonsuz harita: koordinat → karo sözlüğü, sabit boyutu yok (GDD bölüm 3 ve 5).
    /// <para>
    /// Harita, (0, 0) hücresinde altı kenarı Nötr olan başlangıç karosuyla başlar. Başlangıç karosu
    /// kenarlarından değil koordinatından tanınır. Boş hücre yalnızca <see cref="TryGetTile"/> ve
    /// <see cref="IsOccupied"/> ile sorulur; boş hücre için varsayılan bir karo döndürülmez.
    /// </para>
    /// <para>
    /// Bu parçada (M0) yerleştirme yalnızca iki koşulla reddedilir: hücre doluysa ya da dolu komşusu
    /// yoksa. Hat kısıtı Parça 8'de eklenir; bu yüzden kontrol karoyu (dönüşü uygulanmış haliyle) da alır.
    /// </para>
    /// <para>
    /// Dışarı açılan koleksiyonlar salt okunurdur ve canlıdır: üzerlerinde dolaşırken TryPlace
    /// çağrılmaz; önce kopya alınır (ör. <see cref="GetFrontierSorted"/>).
    /// </para>
    /// </summary>
    public sealed class HexMap
    {
        /// <summary>Başlangıç karosunun hücresi.</summary>
        public static readonly HexCoord StartCell = HexCoord.Origin;

        /// <summary>Başlangıç karosu: altı kenarı Nötr.</summary>
        public static readonly Tile StartTile = Tile.Uniform(EdgeType.Neutral);

        private readonly Dictionary<HexCoord, Tile> _tiles = new Dictionary<HexCoord, Tile>();
        private readonly HashSet<HexCoord> _frontier = new HashSet<HexCoord>();
        private readonly ReadOnlySetView _frontierView;

        /// <summary>Başlangıç karosuyla başlayan yeni harita.</summary>
        public HexMap()
        {
            _frontierView = new ReadOnlySetView(_frontier);
            AddTile(StartCell, StartTile);
        }

        /// <summary>Haritadaki karo sayısı (başlangıç karosu dahil).</summary>
        public int Count => _tiles.Count;

        /// <summary>Dolu hücreler. Sıra tanımsızdır; sıra önemliyse çağıran sıralar.</summary>
        public IReadOnlyCollection<HexCoord> OccupiedCells => _tiles.Keys;

        /// <summary>
        /// Konulabilir sınır hücreleri: en az bir dolu komşusu olan boş hücreler. Her yerleştirmede
        /// artımlı güncellenir. Sıra tanımsızdır; sıra önemliyse çağıran sıralar.
        /// </summary>
        public IReadOnlyCollection<HexCoord> FrontierCells => _frontierView;

        /// <summary>Hücre konulabilir sınır hücresi mi (boş ve en az bir dolu komşulu).</summary>
        public bool IsFrontier(HexCoord cell) => _frontier.Contains(cell);

        /// <summary>Sınır hücrelerinin q, sonra r'ye göre sıralı kopyası; sıra her zaman aynıdır.</summary>
        public HexCoord[] GetFrontierSorted()
        {
            var result = new HexCoord[_frontier.Count];
            _frontier.CopyTo(result);
            System.Array.Sort(result, CompareCells);
            return result;
        }

        private static int CompareCells(HexCoord a, HexCoord b)
        {
            int byQ = a.Q.CompareTo(b.Q);
            return byQ != 0 ? byQ : a.R.CompareTo(b.R);
        }

        /// <summary>Hücre başlangıç karosunun hücresi mi.</summary>
        public static bool IsStartCell(HexCoord cell) => cell == StartCell;

        /// <summary>Hücrede karo var mı.</summary>
        public bool IsOccupied(HexCoord cell) => _tiles.ContainsKey(cell);

        /// <summary>Hücredeki karoyu verir; hücre boşsa false döner.</summary>
        public bool TryGetTile(HexCoord cell, out Tile tile) => _tiles.TryGetValue(cell, out tile);

        /// <summary>Hücrenin en az bir dolu komşusu var mı.</summary>
        public bool HasOccupiedNeighbor(HexCoord cell)
        {
            for (int i = 0; i < HexDirections.Count; i++)
            {
                if (_tiles.ContainsKey(cell.Neighbor((HexDirection)i)))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Haritayı değiştirmeden, karonun (dönüşü uygulanmış haliyle) hücreye konup konamayacağını söyler.
        /// M0'da karonun kenarları sonucu etkilemez; hat kısıtı Parça 8'de buraya eklenir.
        /// </summary>
        public PlacementResult CheckPlacement(HexCoord cell, Tile tile)
        {
            if (_tiles.ContainsKey(cell))
            {
                return PlacementResult.Occupied;
            }
            if (!HasOccupiedNeighbor(cell))
            {
                return PlacementResult.NoNeighbor;
            }
            return PlacementResult.Ok;
        }

        /// <summary>
        /// Karoyu (dönüşü uygulanmış haliyle) hücreye koymayı dener. Reddedilirse harita değişmez.
        /// </summary>
        public PlacementResult TryPlace(HexCoord cell, Tile tile)
        {
            var result = CheckPlacement(cell, tile);
            if (result == PlacementResult.Ok)
            {
                AddTile(cell, tile);
            }
            return result;
        }

        private void AddTile(HexCoord cell, Tile tile)
        {
            _tiles.Add(cell, tile);
            _frontier.Remove(cell);
            for (int i = 0; i < HexDirections.Count; i++)
            {
                var neighbor = cell.Neighbor((HexDirection)i);
                if (!_tiles.ContainsKey(neighbor))
                {
                    _frontier.Add(neighbor);
                }
            }
        }

        // Geri alma (Parça 10) için not: karo silinirken silinen hücre dolu komşusu varsa sınıra döner,
        // başka dolu komşusu kalmayan boş komşular sınırdan çıkar, başlangıç hücresi hiçbir zaman silinmez.

        /// <summary>HashSet'i türe dönüştürülüp değiştirilemeyecek biçimde dışarı açar.</summary>
        private sealed class ReadOnlySetView : IReadOnlyCollection<HexCoord>
        {
            private readonly HashSet<HexCoord> _set;

            public ReadOnlySetView(HashSet<HexCoord> set)
            {
                _set = set;
            }

            public int Count => _set.Count;

            public IEnumerator<HexCoord> GetEnumerator() => _set.GetEnumerator();

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }
}

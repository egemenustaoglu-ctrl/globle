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

        /// <summary>Hat kısıtı: bir hat kenarı hat olmayan bir kenara bakıyor (iki yönde de).</summary>
        TrackMismatch = 4,
    }

    /// <summary>
    /// Sonsuz harita: koordinat → karo sözlüğü, sabit boyutu yok (GDD bölüm 3 ve 5).
    /// <para>
    /// Harita, (0, 0) hücresinde altı kenarı Nötr olan başlangıç karosuyla başlar. Başlangıç karosu
    /// kenarlarından değil koordinatından tanınır. Boş hücre yalnızca <see cref="TryGetTile"/> ve
    /// <see cref="IsOccupied"/> ile sorulur; boş hücre için varsayılan bir karo döndürülmez.
    /// </para>
    /// <para>
    /// Yerleştirme üç koşulla reddedilir (GDD bölüm 5): hücre doluysa, dolu komşusu yoksa ya da hat kısıtı
    /// bozuluyorsa (hat kenarının karşısına yalnızca hat kenarı gelebilir; boş hücreye bakan hat serbesttir).
    /// Beş element ve Nötr için uyumsuzluk yerleştirmeyi engellemez.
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
        // Konuş sırası (başlangıç karosu dahil); yalnızca en son konan karo kaldırılabilir.
        private readonly List<HexCoord> _placed = new List<HexCoord>();
        private readonly ReadOnlySetView _frontierView;

        /// <summary>Başlangıç karosuyla başlayan yeni harita.</summary>
        public HexMap()
        {
            _frontierView = new ReadOnlySetView(_frontier);
            Groups = new ElementGroups();
            Tracks = new TrackNetwork();
            AddTile(StartCell, StartTile);
        }

        /// <summary>Element blokları ve grupları (Backlog M2-1); her yerleştirmede artımlı güncellenir.</summary>
        public ElementGroups Groups { get; }

        /// <summary>Hatlar (Backlog M2-2); her yerleştirmede artımlı güncellenir.</summary>
        public TrackNetwork Tracks { get; }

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
        /// Sıra: dolu hücre, komşusuz hücre, hat kısıtı.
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
            for (int i = 0; i < HexDirections.Count; i++)
            {
                if (FitAt(cell, tile, (HexDirection)i) == EdgeFit.TrackBlocked)
                {
                    return PlacementResult.TrackMismatch;
                }
            }
            return PlacementResult.Ok;
        }

        /// <summary>
        /// Karonun (dönüşü uygulanmış haliyle) hücrede her kenarının komşusuyla durumu (GDD bölüm 5): boş hücreye
        /// bakan kenar <see cref="EdgeFit.Open"/>, aynı tip <see cref="EdgeFit.Match"/>, farklı tip
        /// <see cref="EdgeFit.Mismatch"/>; bir yanı hat olan uyumsuzluk <see cref="EdgeFit.TrackBlocked"/>. Nötr–Nötr
        /// uyumludur. Hücre boş da dolu da olabilir (kusursuzluk denetimi dolu hücre için sorar). Yalnızca bilgi verir.
        /// </summary>
        public EdgeFit[] GetEdgeFits(HexCoord cell, Tile tile)
        {
            var fits = new EdgeFit[HexDirections.Count];
            GetEdgeFits(cell, tile, fits);
            return fits;
        }

        /// <summary>
        /// <see cref="GetEdgeFits(HexCoord, Tile)"/>'in bellek ayırmayan biçimi: sonuç verilen 6 elemanlı diziye yazılır.
        /// </summary>
        public void GetEdgeFits(HexCoord cell, Tile tile, EdgeFit[] into)
        {
            if (into == null || into.Length != HexDirections.Count)
            {
                throw new System.ArgumentException("Altı elemanlı dizi gerekir.", nameof(into));
            }
            for (int i = 0; i < HexDirections.Count; i++)
            {
                into[i] = FitAt(cell, tile, (HexDirection)i);
            }
        }

        /// <summary>
        /// Hücredeki karo kusursuz mu (GDD 5): altı komşusu da dolu ve altı kenarı da uyumlu. Boş hücre kusursuz değildir.
        /// <paramref name="scratch"/> verilirse bellek ayırmaz (6 elemanlı dizi).
        /// </summary>
        public bool IsPerfect(HexCoord cell, EdgeFit[] scratch = null)
        {
            if (!_tiles.TryGetValue(cell, out Tile tile))
            {
                return false;
            }
            EdgeFit[] fits = scratch ?? new EdgeFit[HexDirections.Count];
            GetEdgeFits(cell, tile, fits);
            foreach (EdgeFit fit in fits)
            {
                if (fit != EdgeFit.Match)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Kenar uyumu ve hat kısıtının tek tanımı: bir kenarın karşısındaki kenarla durumu.</summary>
        private EdgeFit FitAt(HexCoord cell, Tile tile, HexDirection direction)
        {
            if (!_tiles.TryGetValue(cell.Neighbor(direction), out Tile neighbor))
            {
                return EdgeFit.Open;
            }
            EdgeType mine = tile[direction];
            EdgeType theirs = neighbor[HexDirections.Opposite(direction)];
            if (mine == theirs)
            {
                return EdgeFit.Match;
            }
            return mine == EdgeType.Track || theirs == EdgeType.Track ? EdgeFit.TrackBlocked : EdgeFit.Mismatch;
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
            // Önce gruplar ve hatlar: hata çıkarsa karo haritaya hiç girmez ve gruplar geri sarılır.
            Groups.OnPlaced(cell, tile);
            try
            {
                Tracks.OnPlaced(cell, tile);
            }
            catch
            {
                Groups.OnRemoved(cell);
                throw;
            }
            _tiles.Add(cell, tile);
            _placed.Add(cell);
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

        /// <summary>
        /// Hücredeki karoyu kaldırır (geri alma, Backlog M1-6). Boşalan hücre dolu komşusu varsa sınıra döner; başka
        /// dolu komşusu kalmayan boş komşular sınırdan çıkar; gruplar yerleştirmeden önceki haline döner. Yalnızca en son
        /// konan karo kaldırılabilir (son giren ilk çıkar); başka bir hücrede, başlangıç karosunda ya da boş hücrede
        /// hiçbir şey değişmez ve false döner.
        /// </summary>
        public bool TryRemove(HexCoord cell)
        {
            if (IsStartCell(cell) || _placed.Count == 0 || _placed[_placed.Count - 1] != cell)
            {
                return false;
            }
            _placed.RemoveAt(_placed.Count - 1);
            _tiles.Remove(cell);
            Groups.OnRemoved(cell);
            Tracks.OnRemoved(cell);
            if (HasOccupiedNeighbor(cell))
            {
                _frontier.Add(cell);
            }
            for (int i = 0; i < HexDirections.Count; i++)
            {
                var neighbor = cell.Neighbor((HexDirection)i);
                if (!_tiles.ContainsKey(neighbor) && !HasOccupiedNeighbor(neighbor))
                {
                    _frontier.Remove(neighbor);
                }
            }
            return true;
        }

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

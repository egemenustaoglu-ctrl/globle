using System.Collections;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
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

    /// <summary>Hat (Line) kısıtının sebebi.</summary>
    public enum LineBlock
    {
        /// <summary>Hat kısıtı yok.</summary>
        None = 0,

        /// <summary>Komşunun hattı bu karonun hat olmayan kenarına çarpıyor: karo hattı keser.</summary>
        CutsOffLine = 1,

        /// <summary>Bu karonun hattı komşunun hat olmayan kenarına çarpıyor.</summary>
        LineHitsEdge = 2,
    }

    /// <summary>
    /// Gezegenin haritası: hücre → karo sözlüğü (GDD bölüm 3 ve 5). Hücre sayısı gezegenle sınırlıdır; bütün hücreler
    /// dolunca harita doludur (<see cref="IsFull"/>).
    /// <para>
    /// Harita, gezegenin 0 numaralı hücresinde beş kenarı Nötr olan başlangıç karosuyla başlar. Başlangıç karosu
    /// kenarlarından değil hücresinden tanınır. Boş hücre yalnızca <see cref="TryGetTile"/> ve
    /// <see cref="IsOccupied"/> ile sorulur; boş hücre için varsayılan bir karo döndürülmez.
    /// </para>
    /// <para>
    /// Yerleştirme üç koşulla reddedilir (GDD bölüm 5): hücre doluysa, dolu komşusu yoksa ya da hat kısıtı
    /// bozuluyorsa (hat kenarının karşısına yalnızca hat kenarı gelebilir; boş hücreye bakan hat serbesttir).
    /// Delik kuralı (Ege'nin kararı, 2026-11-19): beş komşusu da dolu bir hücrede hat kısıtı aranmaz; yoksa son
    /// delikler çoğu zaman hiç dolmaz. Beş element ve Nötr için uyumsuzluk yerleştirmeyi engellemez.
    /// </para>
    /// <para>
    /// Dışarı açılan koleksiyonlar salt okunurdur ve canlıdır: üzerlerinde dolaşırken TryPlace
    /// çağrılmaz; önce kopya alınır (ör. <see cref="GetFrontierSorted"/>).
    /// </para>
    /// </summary>
    public sealed class CellMap
    {
        /// <summary>Başlangıç karosu: beş kenarı Nötr.</summary>
        public static readonly Tile StartTile = Tile.Uniform(EdgeType.Neutral);

        private readonly Dictionary<CellCoord, Tile> _tiles = new Dictionary<CellCoord, Tile>();
        private readonly HashSet<CellCoord> _frontier = new HashSet<CellCoord>();
        // Konuş sırası (başlangıç karosu dahil); yalnızca en son konan karo kaldırılabilir.
        private readonly List<CellCoord> _placed = new List<CellCoord>();
        private readonly ReadOnlySetView _frontierView;

        /// <summary>Varsayılan gezegende (96 hücre) başlangıç karosuyla başlayan yeni harita.</summary>
        public CellMap() : this(Planet.Get(Planet.DefaultSize))
        {
        }

        /// <summary>Verilen gezegende başlangıç karosuyla başlayan yeni harita.</summary>
        /// <param name="holeNeighbors">
        /// Delik kuralı: en az bu kadar komşusu dolu hücrede hat kısıtı aranmaz (5: yalnızca tamamen çevrili hücre; 6: hiç).
        /// </param>
        public CellMap(Planet planet, int holeNeighbors = DefaultHoleNeighbors)
        {
            Planet = planet ?? throw new System.ArgumentNullException(nameof(planet));
            if (holeNeighbors < 1 || holeNeighbors > CellEdges.Count + 1)
            {
                throw new System.ArgumentOutOfRangeException(nameof(holeNeighbors), holeNeighbors, "Delik eşiği 1 ile 6 arasında olmalı.");
            }
            HoleNeighbors = holeNeighbors;
            StartCell = new CellCoord(planet.Size, 0);
            _frontierView = new ReadOnlySetView(_frontier);
            Groups = new ElementGroups();
            Tracks = new TrackNetwork(IsOccupied);
            AddTile(StartCell, StartTile);
        }

        /// <summary>Haritanın gezegeni.</summary>
        public Planet Planet { get; }

        /// <summary>Başlangıç karosunun hücresi (gezegenin 0 numaralı hücresi).</summary>
        public CellCoord StartCell { get; }

        /// <summary>Gezegenin bütün hücreleri dolu mu.</summary>
        public bool IsFull => _tiles.Count == Planet.CellCount;

        /// <summary>Gezegendeki boş hücre sayısı.</summary>
        public int EmptyCount => Planet.CellCount - _tiles.Count;

        /// <summary>
        /// Delik kuralının varsayılan eşiği: dört komşusu dolu hücre (denge laboratuvarı, 2026-11-19: beşte oyun sonunda
        /// karoların %3,2'si hiçbir yere konamıyordu, dörtte %0,07).
        /// </summary>
        public const int DefaultHoleNeighbors = 4;

        /// <summary>Delik eşiği: en az bu kadar komşusu dolu hücrede hat kısıtı aranmaz.</summary>
        public int HoleNeighbors { get; }

        /// <summary>Hücre delik mi: en az <see cref="HoleNeighbors"/> komşusu dolu (hat kısıtı aranmaz).</summary>
        /// <summary>Hücrenin dolu komşu sayısı (0–5).</summary>
        public int OccupiedNeighborCount(CellCoord cell)
        {
            int filled = 0;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (_tiles.ContainsKey(cell.Neighbor((CellEdge)i)))
                {
                    filled++;
                }
            }
            return filled;
        }

        public bool IsHole(CellCoord cell)
        {
            int filled = 0;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (_tiles.ContainsKey(cell.Neighbor((CellEdge)i)))
                {
                    filled++;
                }
            }
            return filled >= HoleNeighbors;
        }

        /// <summary>Element blokları ve grupları (Backlog M2-1); her yerleştirmede artımlı güncellenir.</summary>
        public ElementGroups Groups { get; }

        /// <summary>Hatlar (Backlog M2-2); her yerleştirmede artımlı güncellenir.</summary>
        public TrackNetwork Tracks { get; }

        /// <summary>Haritadaki karo sayısı (başlangıç karosu dahil).</summary>
        public int Count => _tiles.Count;

        /// <summary>Dolu hücreler. Sıra tanımsızdır; sıra önemliyse çağıran sıralar.</summary>
        public IReadOnlyCollection<CellCoord> OccupiedCells => _tiles.Keys;

        /// <summary>
        /// Konulabilir sınır hücreleri: en az bir dolu komşusu olan boş hücreler. Her yerleştirmede
        /// artımlı güncellenir. Sıra tanımsızdır; sıra önemliyse çağıran sıralar.
        /// </summary>
        public IReadOnlyCollection<CellCoord> FrontierCells => _frontierView;

        /// <summary>Hücre konulabilir sınır hücresi mi (boş ve en az bir dolu komşulu).</summary>
        public bool IsFrontier(CellCoord cell) => _frontier.Contains(cell);

        /// <summary>Sınır hücrelerinin q, sonra r'ye göre sıralı kopyası; sıra her zaman aynıdır.</summary>
        public CellCoord[] GetFrontierSorted()
        {
            var result = new CellCoord[_frontier.Count];
            _frontier.CopyTo(result);
            System.Array.Sort(result, CompareCells);
            return result;
        }

        private static int CompareCells(CellCoord a, CellCoord b)
        {
            return a.CompareTo(b);
        }

        /// <summary>Hücre başlangıç karosunun hücresi mi (gezegenin 0 numaralı hücresi).</summary>
        public static bool IsStartCell(CellCoord cell) => cell.Index == 0;

        /// <summary>Hücrede karo var mı.</summary>
        public bool IsOccupied(CellCoord cell) => _tiles.ContainsKey(cell);

        /// <summary>Hücredeki karoyu verir; hücre boşsa false döner.</summary>
        public bool TryGetTile(CellCoord cell, out Tile tile) => _tiles.TryGetValue(cell, out tile);

        /// <summary>Hücrenin en az bir dolu komşusu var mı.</summary>
        public bool HasOccupiedNeighbor(CellCoord cell)
        {
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (_tiles.ContainsKey(cell.Neighbor((CellEdge)i)))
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
        public PlacementResult CheckPlacement(CellCoord cell, Tile tile)
        {
            if (_tiles.ContainsKey(cell))
            {
                return PlacementResult.Occupied;
            }
            if (!HasOccupiedNeighbor(cell))
            {
                return PlacementResult.NoNeighbor;
            }
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (FitAt(cell, tile, (CellEdge)i) == EdgeFit.TrackBlocked)
                {
                    return PlacementResult.TrackMismatch;
                }
            }
            return PlacementResult.Ok;
        }

        /// <summary>
        /// Hat kısıtının sebebi (Ege, 2026-11-24: konamayan karoda uyarı sebebiyle yazsın). Komşunun hattını kesmek önce
        /// gelir (oyuncunun en sık karşılaştığı durum); yoksa karonun kendi hattı düz bir kenara çarpıyor olabilir.
        /// </summary>
        public LineBlock LineBlockReason(CellCoord cell, Tile tile)
        {
            if (_tiles.ContainsKey(cell))
            {
                return LineBlock.None;
            }
            LineBlock reason = LineBlock.None;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                var direction = (CellEdge)i;
                if (FitAt(cell, tile, direction) != EdgeFit.TrackBlocked)
                {
                    continue;
                }
                if (tile[direction] != EdgeType.Track)
                {
                    return LineBlock.CutsOffLine; // komşunun hattı bu karonun düz kenarına çarpıyor
                }
                reason = LineBlock.LineHitsEdge;
            }
            return reason;
        }

        /// <summary>
        /// Karonun (dönüşü uygulanmış haliyle) hücrede her kenarının komşusuyla durumu (GDD bölüm 5): boş hücreye
        /// bakan kenar <see cref="EdgeFit.Open"/>, aynı tip <see cref="EdgeFit.Match"/>, farklı tip
        /// <see cref="EdgeFit.Mismatch"/>; bir yanı hat olan uyumsuzluk <see cref="EdgeFit.TrackBlocked"/>. Nötr–Nötr
        /// uyumludur. Hücre boş da dolu da olabilir (kusursuzluk denetimi dolu hücre için sorar). Yalnızca bilgi verir.
        /// </summary>
        public EdgeFit[] GetEdgeFits(CellCoord cell, Tile tile)
        {
            var fits = new EdgeFit[CellEdges.Count];
            GetEdgeFits(cell, tile, fits);
            return fits;
        }

        /// <summary>
        /// <see cref="GetEdgeFits(CellCoord, Tile)"/>'in bellek ayırmayan biçimi: sonuç verilen 6 elemanlı diziye yazılır.
        /// </summary>
        public void GetEdgeFits(CellCoord cell, Tile tile, EdgeFit[] into)
        {
            if (into == null || into.Length != CellEdges.Count)
            {
                throw new System.ArgumentException("Beş elemanlı dizi gerekir.", nameof(into));
            }
            for (int i = 0; i < CellEdges.Count; i++)
            {
                into[i] = FitAt(cell, tile, (CellEdge)i);
            }
        }

        /// <summary>
        /// Hücredeki karo kusursuz mu (GDD 5): beş komşusu da dolu ve beş kenarı da uyumlu. Boş hücre kusursuz değildir.
        /// <paramref name="scratch"/> verilirse bellek ayırmaz (6 elemanlı dizi).
        /// </summary>
        public bool IsPerfect(CellCoord cell, EdgeFit[] scratch = null)
        {
            if (!_tiles.TryGetValue(cell, out Tile tile))
            {
                return false;
            }
            EdgeFit[] fits = scratch ?? new EdgeFit[CellEdges.Count];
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
        private EdgeFit FitAt(CellCoord cell, Tile tile, CellEdge direction)
        {
            if (!_tiles.TryGetValue(cell.Neighbor(direction), out Tile neighbor))
            {
                return EdgeFit.Open;
            }
            EdgeType mine = tile[direction];
            EdgeType theirs = neighbor[CellEdges.Opposite(direction)];
            if (EdgeTypes.Fits(mine, theirs))
            {
                return EdgeFit.Match; // şanslı beşgen her kenarla uyar (Ege, 2026-11-29)
            }
            bool track = mine == EdgeType.Track || theirs == EdgeType.Track;
            return track && !IsHole(cell) ? EdgeFit.TrackBlocked : EdgeFit.Mismatch;
        }

        private readonly Dictionary<CellCoord, Tile> _effective = new Dictionary<CellCoord, Tile>();

        /// <summary>
        /// Şanslı beşgenin gruplar ve hatlar için tipi (Ege, 2026-11-29: "değdiği alanlara katılsın"; Line'lar da sürsün):
        /// konacağı anda her şanslı kenar değdiği element ya da Hat kenarının tipini alır (komşu da şanslıysa onun aldığı
        /// tipi); kalan şanslı kenarlar bunların en çoğunu alır (eşitlikte küçük tip değeri). Hiçbir şeye değmiyorsa şanslı
        /// kalır. Şanslı kenarı olmayan karo aynen döner. Haritada karo şanslı kalır (uyum kuralı her kenarla uyar).
        /// </summary>
        public Tile EffectiveTile(CellCoord cell, Tile tile)
        {
            if (tile.CountOf(EdgeType.Lucky) == 0)
            {
                return tile;
            }
            var edges = tile.ToArray();
            var votes = new int[EdgeTypes.Count];
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (edges[i] != EdgeType.Lucky)
                {
                    continue;
                }
                var direction = (CellEdge)i;
                CellCoord neighbor = cell.Neighbor(direction);
                if (!_tiles.TryGetValue(neighbor, out Tile other))
                {
                    continue;
                }
                if (_effective.TryGetValue(neighbor, out Tile resolved))
                {
                    other = resolved;
                }
                EdgeType theirs = other[CellEdges.Opposite(direction)];
                if (EdgeTypes.IsElement(theirs) || theirs == EdgeType.Track)
                {
                    edges[i] = theirs;
                    votes[(int)theirs]++;
                }
            }
            int best = -1;
            for (int t = 0; t < votes.Length; t++)
            {
                if (votes[t] > 0 && (best < 0 || votes[t] > votes[best]))
                {
                    best = t;
                }
            }
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (edges[i] == EdgeType.Lucky && best >= 0)
                {
                    edges[i] = (EdgeType)best;
                }
            }
            return Tile.FromEdges(edges);
        }

        /// <summary>
        /// Karoyu (dönüşü uygulanmış haliyle) hücreye koymayı dener. Reddedilirse harita değişmez.
        /// </summary>
        public PlacementResult TryPlace(CellCoord cell, Tile tile)
        {
            var result = CheckPlacement(cell, tile);
            if (result == PlacementResult.Ok)
            {
                AddTile(cell, tile);
            }
            return result;
        }

        private void AddTile(CellCoord cell, Tile tile)
        {
            // Şanslı beşgen gruplara ve hatlara komşularından aldığı tiplerle girer (haritada şanslı kalır: her kenarla uyar).
            Tile effective = EffectiveTile(cell, tile);
            // Önce gruplar ve hatlar: hata çıkarsa karo haritaya hiç girmez ve gruplar geri sarılır.
            Groups.OnPlaced(cell, effective);
            try
            {
                Tracks.OnPlaced(cell, effective);
            }
            catch
            {
                Groups.OnRemoved(cell);
                throw;
            }
            if (effective != tile)
            {
                _effective[cell] = effective;
            }
            _tiles.Add(cell, tile);
            _placed.Add(cell);
            _frontier.Remove(cell);
            for (int i = 0; i < CellEdges.Count; i++)
            {
                var neighbor = cell.Neighbor((CellEdge)i);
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
        public bool TryRemove(CellCoord cell)
        {
            if (IsStartCell(cell) || _placed.Count == 0 || _placed[_placed.Count - 1] != cell)
            {
                return false;
            }
            _placed.RemoveAt(_placed.Count - 1);
            _tiles.Remove(cell);
            _effective.Remove(cell);
            Groups.OnRemoved(cell);
            Tracks.OnRemoved(cell);
            if (HasOccupiedNeighbor(cell))
            {
                _frontier.Add(cell);
            }
            for (int i = 0; i < CellEdges.Count; i++)
            {
                var neighbor = cell.Neighbor((CellEdge)i);
                if (!_tiles.ContainsKey(neighbor) && !HasOccupiedNeighbor(neighbor))
                {
                    _frontier.Remove(neighbor);
                }
            }
            return true;
        }

        /// <summary>HashSet'i türe dönüştürülüp değiştirilemeyecek biçimde dışarı açar.</summary>
        private sealed class ReadOnlySetView : IReadOnlyCollection<CellCoord>
        {
            private readonly HashSet<CellCoord> _set;

            public ReadOnlySetView(HashSet<CellCoord> set)
            {
                _set = set;
            }

            public int Count => _set.Count;

            public IEnumerator<CellCoord> GetEnumerator() => _set.GetEnumerator();

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }
}

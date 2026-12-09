using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Karolar arası boşluklar (2026-11-29 dikişsiz alanlar; 2026-12-01 baştan: Ege "glitchy bir yer görmek istemiyorum").
    /// Kürede komşu hücrelerin düzlemleri farklı, beşgenleri eşit değildir; boşluk yer yer genişler, daralır. Bu yüzden her
    /// köşenin tek bir <see cref="WeldPoint"/> noktası vardır ve o köşeyi paylaşan bütün karolar tam oraya uzanır: ne aralık
    /// ne üst üste binme kalır. Dolu komşuya bakan her kenarda karonun gövdesi bu ortak çizgiye dek sürer:
    /// <list type="bullet">
    /// <item>eşleşen kenarda üst yüz yüksekliğinde, dilimin renginde (alan tek parça; beyazda ortada soluk çizgi; Hat sürer);</item>
    /// <item>eşleşmeyen kenarda biraz aşağıda, ışık renginde (iki karonun arasından ışık sızıyor gibi).</item>
    /// </list>
    /// Uzantının yan yüzleri de vardır (katı): karo zıplarken altı açık görünmez. Karo nesnesinin çocuğudur; yalnızca çizer.
    /// </summary>
    public sealed class SeamLayer
    {
        private const int EdgeBits = (1 << CellEdges.Count) - 1;

        private readonly Dictionary<CellCoord, (GameObject owner, GameObject seam, int mask)> _shown =
            new Dictionary<CellCoord, (GameObject, GameObject, int)>();
        private readonly Dictionary<CellCoord, int> _tileKeys = new Dictionary<CellCoord, int>(); // bukalemun: çizilen son hali
        private readonly CellMeshCache _meshes = new CellMeshCache();
        private readonly HashSet<CellCoord> _stale = new HashSet<CellCoord>();

        /// <summary>Eşleştiği için köprülenen kenar sayısı (her iki yarı ayrı sayılır).</summary>
        public int SeamEdges { get; private set; }

        /// <summary>Hücrenin köprülü (eşleşen) kenar maskesi (bit i = kenar i); yoksa 0.</summary>
        public int MaskAt(CellCoord cell) => _shown.TryGetValue(cell, out var entry) && entry.seam != null ? entry.mask & EdgeBits : 0;

        /// <summary>Hücrenin ışıklı (dolu ama eşleşmeyen komşuya bakan) kenar maskesi; yoksa 0.</summary>
        public int GlowMaskAt(CellCoord cell) =>
            _shown.TryGetValue(cell, out var entry) && entry.seam != null ? (entry.mask >> CellEdges.Count) & EdgeBits : 0;

        /// <summary>Hücrenin eşleşen (köprülenecek) kenarları: komşu dolu ve kenar tipleri aynı.</summary>
        public static int MatchMask(CellMap map, CellCoord cell) => Masks(map, cell) & EdgeBits;

        // Alt beş bit eşleşen, üst beş bit dolu ama eşleşmeyen kenarlar.
        private static int Masks(CellMap map, CellCoord cell)
        {
            if (!map.TryGetTile(cell, out Tile tile))
            {
                return 0;
            }
            int mask = 0;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                var edge = (CellEdge)i;
                if (map.TryGetTile(cell.Neighbor(edge), out Tile neighbor))
                {
                    mask |= 1 << (neighbor[CellEdges.Opposite(edge)] == tile[edge] ? i : i + CellEdges.Count);
                }
            }
            return mask;
        }

        /// <summary>Haritadaki bütün karoların uzantılarını yeniler.</summary>
        public void Refresh(MapView mapView, CellMap map)
        {
            _stale.Clear();
            _stale.UnionWith(_shown.Keys);
            int edges = 0;
            foreach (CellCoord cell in map.OccupiedCells)
            {
                int mask = Masks(map, cell);
                for (int i = 0; mask != 0 && i < CellEdges.Count; i++)
                {
                    mask |= IsCornerFull(map, cell, i) ? 1 << (i + 2 * CellEdges.Count) : 0; // uç köşe dolunca yer değiştirir
                }
                if (mask == 0 || !map.TryGetTile(cell, out Tile tile) || !mapView.TryGetTileObject(cell, out GameObject owner))
                {
                    continue;
                }
                for (int m = mask & EdgeBits; m != 0; m &= m - 1)
                {
                    edges++;
                }
                _stale.Remove(cell);
                // Bukalemun karo komşusu gelince (ya da geri alınınca) renk değiştirir: mesh'i yenilenir.
                bool recolored = map.IsAdaptive(cell) && (!_tileKeys.TryGetValue(cell, out int key) || key != tile.PackedKey);
                if (recolored)
                {
                    _tileKeys[cell] = tile.PackedKey;
                }
                if (_shown.TryGetValue(cell, out var entry) && !recolored && entry.mask == mask && entry.owner == owner && entry.seam != null)
                {
                    continue;
                }
                int before = entry.owner == owner ? entry.mask & EdgeBits : 0;
                if (recolored || before != (mask & EdgeBits))
                {
                    mapView.SetOpenWalls(cell, tile, mask & EdgeBits);
                }
                Show(mapView, map, cell, tile, mask, owner, entry.seam);
            }
            foreach (CellCoord cell in _stale)
            {
                // Komşusu kalmayan karo (geri alma): birleşmiş kenarlarının yan yüzleri geri gelir.
                if ((_shown[cell].mask & EdgeBits) != 0 && map.TryGetTile(cell, out Tile alone))
                {
                    mapView.SetOpenWalls(cell, alone, 0);
                }
                ViewObjects.Destroy(_shown[cell].seam);
                _shown.Remove(cell);
                _tileKeys.Remove(cell);
                _meshes.Release(cell);
            }
            SeamEdges = edges;
        }

        private void Show(MapView mapView, CellMap map, CellCoord cell, Tile tile, int mask, GameObject owner, GameObject old)
        {
            Mesh mesh = BuildSeamMesh(tile, mask & EdgeBits, mapView.Palette, mapView.ShapeOf(cell),
                (mask >> CellEdges.Count) & EdgeBits, OuterPoints(mapView, map, cell, mask),
                map.IsAdaptive(cell) && tile.CountOf(EdgeType.Adaptive) == 0);
            _meshes.Set(cell, mesh);
            GameObject seam = old;
            if (seam == null || seam.transform.parent != owner.transform)
            {
                ViewObjects.Destroy(old);
                seam = new GameObject("Dikiş");
                // Karo nesnesinin yerel uzayı karonun mesh uzayıdır (boyut 1): uzantı da orada çizilir.
                seam.transform.SetParent(owner.transform, false);
                seam.AddComponent<MeshFilter>();
                var meshRenderer = seam.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = mapView.TileMaterial;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }
            seam.GetComponent<MeshFilter>().sharedMesh = mesh;
            _shown[cell] = (owner, seam, mask);
        }

        // ---------- Ortak noktalar ----------

        // Her kenarın iki dış ucu (2i: baş, 2i + 1: son), karo yerel uzayında ve kenarın kendi yüksekliğinde.
        private static Vector3[] OuterPoints(MapView mapView, CellMap map, CellCoord cell, int mask)
        {
            var outer = new Vector3[2 * CellEdges.Count];
            Quaternion toCell = Quaternion.Inverse(mapView.CellRotation(cell));
            Vector3 center = mapView.CellToLocalPosition(cell);
            for (int i = 0; i < CellEdges.Count; i++)
            {
                bool match = (mask & (1 << i)) != 0;
                if (!match && (mask & (1 << (i + CellEdges.Count))) == 0)
                {
                    continue;
                }
                float height = match ? 1f : 1f - GlowDepth;
                for (int end = 0; end < 2; end++)
                {
                    outer[2 * i + end] = toCell * (SharedPoint(mapView, map, cell, i, end == 1, height) - center) / mapView.HexSize;
                }
            }
            return outer;
        }

        /// <summary>
        /// Kenarın bir ucunda iki karonun buluştuğu nokta (haritanın uzayı); iki karodan da aynı çıkar. Köşenin çevresindeki
        /// bütün hücreler doluysa <see cref="WeldPoint"/>; biri boşsa iki karonun kendi köşelerinin tam ortası (uç boş hücreye
        /// taşmaz). <paramref name="height"/>: karo kalınlığına oranla yükseklik.
        /// </summary>
        public static Vector3 SharedPoint(MapView mapView, CellMap map, CellCoord cell, int edge, bool end, float height)
        {
            int corner = end ? (edge + 1) % CellEdges.Count : edge;
            if (IsCornerFull(map, cell, corner))
            {
                return WeldPoint(mapView, cell, corner, height);
            }
            CellCoord other = cell.Neighbor((CellEdge)edge);
            int back = (int)CellEdges.Opposite((CellEdge)edge);
            return (BodyCorner(mapView, cell, corner, height) + BodyCorner(mapView, other, end ? back : (back + 1) % CellEdges.Count, height)) * 0.5f;
        }

        private static Vector3 BodyCorner(MapView mapView, CellCoord cell, int corner, float height)
        {
            Vector3 local = mapView.ShapeOf(cell).Inset(mapView.Palette.Gap).CornerBefore(corner);
            return mapView.CellLocalToMap(cell, local + Vector3.up * (mapView.Palette.Thickness * height));
        }

        // Köşeden çıkan kenarın öbür yanına geçer: ortak kenar komşuda ters yönde, köşe onun kenarının sonudur.
        private static void StepAround(ref CellCoord cell, ref int corner)
        {
            int theirs = (int)CellEdges.Opposite((CellEdge)corner);
            cell = cell.Neighbor((CellEdge)corner);
            corner = (theirs + 1) % CellEdges.Count;
        }

        private static bool IsCornerFull(CellMap map, CellCoord cell, int corner)
        {
            CellCoord current = cell;
            int at = corner;
            do
            {
                if (!map.IsOccupied(current))
                {
                    return false;
                }
                StepAround(ref current, ref at);
            }
            while (current != cell || at != corner);
            return true;
        }

        /// <summary>
        /// Köşenin (hücrenin i. köşesi) ortak noktası, haritanın uzayında: köşe, o köşeyi paylaşan bütün hücrelerin
        /// <paramref name="heightShare"/> yüksekliğindeki düzlemlerinin ortalamasına dek merkezden dışa kaldırılır. Hangi
        /// hücreden sorulursa sorulsun aynıdır.
        /// </summary>
        public static Vector3 WeldPoint(MapView mapView, CellCoord cell, int corner, float heightShare = 1f)
        {
            Vec3 world = mapView.Layout.Corner(cell, corner);
            Vector3 outward = new Vector3((float)world.X, (float)world.Y, (float)world.Z).normalized;
            float top = mapView.Palette.Thickness * mapView.HexSize * heightShare;
            float height = 0f;
            int count = 0;
            CellCoord current = cell;
            int at = corner;
            do
            {
                Vector3 normal = mapView.CellNormal(current);
                height += (top + Vector3.Dot(normal, mapView.CellToLocalPosition(current))) / Vector3.Dot(normal, outward);
                count++;
                StepAround(ref current, ref at);
            }
            while (current != cell || at != corner);
            return outward * (height / count);
        }

        // ---------- Mesh ----------

        /// <summary>Beyaz alanlardaki soluk çizginin yarı genişliği (hücre boyutu 1); her karo kendi yarısını çizer.</summary>
        public const float FaintLineHalfWidth = 0.028f;

        /// <summary>Soluk çizginin yüzeyi.</summary>
        public const InkSurface FaintLineSurface = InkSurface.Muted;

        /// <summary>Işıklı aralığın üst yüzden derinliği, karo kalınlığına oranla.</summary>
        public const float GlowDepth = 0.1f;

        /// <summary>
        /// Karonun uzantıları (karo yerel uzayı, boyut 1): <paramref name="mask"/> eşleşen, <paramref name="glowMask"/>
        /// ışıklı kenarlar. <paramref name="outer"/> kenarların ortak dış uçları (2i, 2i + 1); verilmezse (düzlemsel şekil,
        /// testler) hücrenin köşelerinin üstü. Çağıran mesh'i işi bitince yok etmelidir.
        /// </summary>
        public static Mesh BuildSeamMesh(Tile tile, int mask, TilePalette palette, CellShape shape, int glowMask = 0, Vector3[] outer = null,
            bool star = false)
        {
            var buffer = new MeshBuffer();
            if (star)
            {
                TileMeshBuilder.AddAdaptiveStar(buffer, palette); // bütün kenarları renk almış bukalemun
            }
            CellShape body = shape.Inset(palette.Gap);
            Vector3 lift = Vector3.up * palette.Thickness;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                bool match = (mask & (1 << i)) != 0;
                if (!match && (glowMask & (1 << i)) == 0)
                {
                    continue;
                }
                Vector3 drop = match ? Vector3.zero : Vector3.up * (palette.Thickness * GlowDepth);
                Vector3 a = body.CornerBefore(i) + lift - drop, b = body.CornerAfter(i) + lift - drop;
                Vector3 outerA = outer != null ? outer[2 * i] : shape.CornerBefore(i) + lift - drop;
                Vector3 outerB = outer != null ? outer[2 * i + 1] : shape.CornerAfter(i) + lift - drop;
                EdgeType type = tile.GetEdge(i);
                InkSurface surface = match ? TileMeshBuilder.TopSurface(type) : InkSurface.GlowSoft;
                // Dış şerit: beyazda soluk çizginin, ışıkta parlak çekirdeğin bu karodaki yarısı. Ayrı parça; üst üste binmez.
                InkSurface line = BorderLine(type, surface, out float halfWidth);
                bool split = !match || line != surface;
                float share = match ? Mathf.Clamp(1f - halfWidth / Mathf.Max(0.001f, (outerA - a + outerB - b).magnitude * 0.5f), 0.2f, 0.9f) : 0.5f;
                Vector3 midA = split ? Vector3.Lerp(a, outerA, share) : outerA;
                Vector3 midB = split ? Vector3.Lerp(b, outerB, share) : outerB;
                AddTop(buffer, a, b, midB, midA, surface);
                if (split)
                {
                    AddTop(buffer, midA, midB, outerB, outerA, match ? line : InkSurface.Glow);
                }
                InkSurface side = match ? TilePalette.SideSurfaceFor(type) : InkSurface.GlowSoft;
                // Komşununkiyle yüz yüze duran iç duvar: yalnızca karo zıplarken görünür; üst kenarı azıcık aşağıda, dikişe sızmaz.
                Vector3 hidden = Vector3.down * 0.01f;
                AddWall(buffer, outerA + hidden, outerB + hidden, side, Vector3.zero);
                Vector3 inside = (a + b + outerA + outerB) * 0.25f;
                // Yandaki kenar da köprülüyse ve uçları aynı noktadaysa arada duvar yok (tek parça yüzey).
                int previous = (i + CellEdges.Count - 1) % CellEdges.Count, next = (i + 1) % CellEdges.Count;
                if (!Joined(outer, mask, glowMask, match, previous, 2 * previous + 1, outerA))
                {
                    AddWall(buffer, a, outerA, side, inside);
                }
                if (!Joined(outer, mask, glowMask, match, next, 2 * next, outerB))
                {
                    AddWall(buffer, b, outerB, side, inside);
                }
                if (match && type == EdgeType.Track)
                {
                    AddTrackBridge(buffer, palette, body, i, lift, outerA, outerB);
                }
            }
            return buffer.ToMesh("Dikiş");
        }

        // Birleşen kenarın ortasındaki çizginin rengi ve yarı genişliği; dilimin rengi dönerse çizgi yoktur.
        private static InkSurface BorderLine(EdgeType type, InkSurface slice, out float halfWidth)
        {
            halfWidth = FaintLineHalfWidth;
            bool white = slice == InkSurface.Paper || slice == InkSurface.NeutralDots;
            switch (StylePrototype.TileBorder)
            {
                case 1: return white ? InkSurface.Planet : TilePalette.SideSurfaceFor(type);
                case 2: return white ? InkSurface.Planet : InkSurface.Paper;
                case 3:
                    halfWidth *= 0.5f;
                    return InkSurface.Ink;
                default: return white ? FaintLineSurface : slice;
            }
        }

        private static bool Joined(Vector3[] outer, int mask, int glowMask, bool match, int edge, int point, Vector3 at)
        {
            return outer != null && ((match ? mask : glowMask) & (1 << edge)) != 0 && (outer[point] - at).sqrMagnitude < 1e-6f;
        }

        private static void AddTop(MeshBuffer buffer, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, InkSurface surface)
        {
            buffer.AddQuadOutward(p0, p1, p2, p3, surface, (p0 + p1 + p2 + p3) * 0.25f + Vector3.down);
        }

        // Üst kenardan karonun tabanına inen yüz; inside'ın tersine bakar.
        private static void AddWall(MeshBuffer buffer, Vector3 p, Vector3 q, InkSurface surface, Vector3 inside)
        {
            var baseP = new Vector3(p.x, 0f, p.z);
            var baseQ = new Vector3(q.x, 0f, q.z);
            buffer.AddQuadOutward(p, q, baseQ, baseP, surface, new Vector3(inside.x, (p.y + q.y) * 0.25f, inside.z));
        }

        // Hat iki karo arasında kesilmesin: karonun şeridinin bittiği yerden ortak kenarın orta noktasına; komşu da tam oraya uzanır.
        private static void AddTrackBridge(MeshBuffer buffer, TilePalette palette, CellShape body, int edge, Vector3 lift, Vector3 outerA, Vector3 outerB)
        {
            Vector3 direction = body.PortDirection(edge);
            float half = palette.TrackHalfWidth * palette.CornerRadius;
            Vector3 side = new Vector3(-direction.z, 0f, direction.x) * half;
            Vector3 a = body.CornerBefore(edge), along = body.CornerAfter(edge) - a;
            Vector3 left = side + direction * RayToLine(direction, a - side, along) + lift;
            Vector3 right = -side + direction * RayToLine(direction, a + side, along) + lift;
            Vector3 middle = (outerA + outerB) * 0.5f, across = (outerB - outerA).normalized * half;
            Vector3 farLeft = middle + across, farRight = middle - across;
            if (Vector3.Dot(left - right, across) < 0f)
            {
                (farLeft, farRight) = (farRight, farLeft);
            }
            Vector3 up = Vector3.up * palette.TrackHeight;
            Vector3 center = (left + right + farLeft + farRight) * 0.25f;
            AddTop(buffer, left + up, right + up, farRight + up, farLeft + up, InkSurface.Ink);
            buffer.AddQuadOutward(left, farLeft, farLeft + up, left + up, InkSurface.Ink, center);
            buffer.AddQuadOutward(right, farRight, farRight + up, right + up, InkSurface.Ink, center);
            // Uç yüzü: iki karonun yukarısı farklı yöne baktığından şeritlerin üstü ayrılır; aralıktan karo sınırı görünmesin.
            buffer.AddQuadOutward(farLeft, farRight, farRight + up, farLeft + up, InkSurface.Ink, center);
        }

        // Merkezden çıkan ışının (y'siz) a noktasından geçen doğruya uzaklığı.
        private static float RayToLine(Vector3 direction, Vector3 a, Vector3 along)
        {
            float denominator = direction.x * along.z - direction.z * along.x;
            return Mathf.Abs(denominator) < 1e-6f ? 0f : (a.x * along.z - a.z * along.x) / denominator;
        }

        /// <summary>Nesneleri ve mesh'leri bırakır.</summary>
        public void Clear()
        {
            foreach (var entry in _shown.Values)
            {
                ViewObjects.Destroy(entry.seam);
            }
            _shown.Clear();
            _tileKeys.Clear();
            _meshes.Clear();
            SeamEdges = 0;
        }
    }
}

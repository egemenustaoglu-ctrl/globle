using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Dikişsiz renk alanları (görsel tur, 2026-11-29): iki karo aynı tipte kenarla birleşince aradaki boşluk o rengin
    /// köprüsüyle kapanır; renk alanı tek parça okunur ("alanı büyüt" görevleri görünür olur). Her karo kendi yarısını
    /// çizer: eşleşen kenarında üst yüzü, boşluğu açılmış kenardan hücrenin gerçek kenarına (iki hücrenin ortak çizgisi)
    /// uzanır. Köprü yarısı karo nesnesinin çocuğudur: karo zıplarken, inerken ya da dalgada onunla gider. MapView'a
    /// aittir; yalnızca çizer.
    /// </summary>
    public sealed class SeamLayer
    {
        private readonly Dictionary<CellCoord, (GameObject owner, GameObject seam, int mask)> _shown =
            new Dictionary<CellCoord, (GameObject, GameObject, int)>();
        private readonly CellMeshCache _meshes = new CellMeshCache();
        private readonly HashSet<CellCoord> _stale = new HashSet<CellCoord>();

        /// <summary>Köprülenen kenar sayısı (her iki yarı ayrı sayılır).</summary>
        public int SeamEdges { get; private set; }

        /// <summary>Hücrenin köprülü kenar maskesi (bit i = kenar i); yoksa 0.</summary>
        public int MaskAt(CellCoord cell) =>
            _shown.TryGetValue(cell, out var entry) && entry.seam != null ? entry.mask & ((1 << CellEdges.Count) - 1) : 0;

        /// <summary>Hücrenin eşleşen (köprülenecek) kenarları: komşu dolu ve kenar tipleri aynı.</summary>
        public static int MatchMask(CellMap map, CellCoord cell)
        {
            if (!map.TryGetTile(cell, out Tile tile))
            {
                return 0;
            }
            int mask = 0;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                var edge = (CellEdge)i;
                // Şanslı beşgen her kenarla uyar ama rengi yoktur: dikişi kalır, alanı birleştirmez.
                if (map.TryGetTile(cell.Neighbor(edge), out Tile neighbor) && neighbor[CellEdges.Opposite(edge)] == tile[edge]
                    && tile[edge] != EdgeType.Lucky)
                {
                    mask |= 1 << i;
                }
            }
            return mask;
        }

        /// <summary>Haritadaki bütün karoların köprülerini yeniler.</summary>
        public void Refresh(MapView mapView, CellMap map)
        {
            _stale.Clear();
            _stale.UnionWith(_shown.Keys);
            int edges = 0;
            foreach (CellCoord cell in map.OccupiedCells)
            {
                int mask = MatchMask(map, cell);
                if (mask == 0 || !map.TryGetTile(cell, out Tile tile) || !mapView.TryGetTileObject(cell, out GameObject owner))
                {
                    continue;
                }
                for (int m = mask; m != 0; m &= m - 1)
                {
                    edges++;
                }
                _stale.Remove(cell);
                int key = mask | (LineOwnerMask(cell, mask) << CellEdges.Count);
                if (_shown.TryGetValue(cell, out var entry) && entry.mask == key && entry.owner == owner && entry.seam != null)
                {
                    continue;
                }
                Show(mapView, cell, tile, mask, owner, entry.seam);
            }
            foreach (CellCoord cell in _stale)
            {
                ViewObjects.Destroy(_shown[cell].seam);
                _shown.Remove(cell);
                _meshes.Release(cell);
            }
            SeamEdges = edges;
        }

        private void Show(MapView mapView, CellCoord cell, Tile tile, int mask, GameObject owner, GameObject old)
        {
            Mesh mesh = BuildSeamMesh(tile, mask, mapView.Palette, mapView.ShapeOf(cell), LineOwnerMask(cell, mask));
            _meshes.Set(cell, mesh);
            GameObject seam = old;
            if (seam == null || seam.transform.parent != owner.transform)
            {
                ViewObjects.Destroy(old);
                seam = new GameObject("Dikiş");
                // Karo nesnesinin yerel uzayı karonun mesh uzayıdır (boyut 1): köprü de orada çizilir.
                seam.transform.SetParent(owner.transform, false);
                seam.AddComponent<MeshFilter>();
                var meshRenderer = seam.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = mapView.TileMaterial;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }
            seam.GetComponent<MeshFilter>().sharedMesh = mesh;
            _shown[cell] = (owner, seam, mask | (LineOwnerMask(cell, mask) << CellEdges.Count));
        }

        /// <summary>
        /// Köprü yarıları: maskedeki her kenarda, karonun üst yüzü yüksekliğinde, boşluğu açılmış kenardan hücrenin ortak
        /// kenar çizgisine uzanan şerit; dilimin rengiyle. Çağıran mesh'i işi bitince yok etmelidir.
        /// </summary>
        /// <summary>Köprü yarısının ortak kenarın ötesine uzaması, karo kalınlığına oranla.</summary>
        public const float Overreach = 0.5f;

        /// <summary>
        /// Beyaz alandaki soluk çizgiyi bir eşleşen kenarda iki karodan yalnızca biri çizer (ikisi çizince kürede iki paralel
        /// çizgi görünüyordu): indeksi küçük olan.
        /// </summary>
        public static int LineOwnerMask(CellCoord cell, int mask)
        {
            int owned = 0;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if ((mask & (1 << i)) != 0 && cell.Index < cell.Neighbor((CellEdge)i).Index)
                {
                    owned |= 1 << i;
                }
            }
            return owned;
        }

        public static Mesh BuildSeamMesh(Tile tile, int mask, TilePalette palette, CellShape shape, int lineMask = -1)
        {
            var buffer = new MeshBuffer();
            CellShape body = shape.Inset(palette.Gap);
            Vector3 lift = Vector3.up * palette.Thickness;
            Vector3 below = lift + Vector3.down;
            int points = Mathf.Min(body.EdgePointCount, shape.EdgePointCount);
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if ((mask & (1 << i)) == 0)
                {
                    continue;
                }
                InkSurface surface = TileMeshBuilder.TopSurface(tile.GetEdge(i));
                for (int s = 0; s + 1 < points; s++)
                {
                    Vector3 a = shape.EdgePoint(i, s), b = shape.EdgePoint(i, s + 1);
                    // Küre üstünde komşu karoların üst yüzleri ortak kenarda birbirinden ayrılır (dışbükey kıvrım): yarılar
                    // ortak çizginin biraz ötesine uzanıp üst üste biner, aradan yan yüz görünmez. Uzama kenara dik.
                    Vector3 along = (b - a).normalized;
                    Vector3 outward = new Vector3(along.z, 0f, -along.x);
                    if (Vector3.Dot(outward, (a + b) * 0.5f) < 0f)
                    {
                        outward = -outward;
                    }
                    Vector3 reach = outward * (palette.Thickness * Overreach);
                    buffer.AddQuadOutward(body.EdgePoint(i, s) + lift, body.EdgePoint(i, s + 1) + lift,
                        b + reach + lift, a + reach + lift, surface, below);
                }
                if (tile.GetEdge(i) == EdgeType.Track)
                {
                    AddTrackBridge(buffer, palette, body, shape, i, lift);
                }
                if (surface == InkSurface.Paper && (lineMask & (1 << i)) != 0)
                {
                    // Ege (2026-11-29): büyük beyaz alanlarda karolar ayırt edilsin; ortak çizgide soluk ince bir çizgi.
                    for (int s = 0; s + 1 < points; s++)
                    {
                        AddFaintLine(buffer, shape.EdgePoint(i, s), shape.EdgePoint(i, s + 1), lift + Vector3.up * FaintLineLift);
                    }
                }
            }
            return buffer.ToMesh("Dikiş");
        }

        // Hat iki karo arasında kesilmesin: karonun şeridi boşluğu açılmış kenarda biter, köprü onu ortak çizginin ötesine uzatır.
        private static void AddTrackBridge(MeshBuffer buffer, TilePalette palette, CellShape body, CellShape shape, int edge, Vector3 lift)
        {
            Vector3 direction = body.PortDirection(edge);
            Vector3 side = new Vector3(-direction.z, 0f, direction.x) * (palette.TrackHalfWidth * palette.CornerRadius);
            float from = RayToLine(direction, body.CornerBefore(edge), body.CornerAfter(edge)) - palette.Gap;
            float to = RayToLine(direction, shape.CornerBefore(edge), shape.CornerAfter(edge)) + palette.Thickness * Overreach;
            Vector3 near = direction * from, far = direction * to;
            var polygon = new[]
            {
                new Vector2(side.x + near.x, side.z + near.z),
                new Vector2(side.x + far.x, side.z + far.z),
                new Vector2(-side.x + far.x, -side.z + far.z),
                new Vector2(-side.x + near.x, -side.z + near.z),
            };
            PrimitiveShapes.ConvexPrism(buffer, polygon, lift, 1f, palette.TrackHeight, InkSurface.Ink, InkSurface.Ink);
        }

        /// <summary>Beyaz alanlardaki soluk çizginin yarı genişliği (hücre boyutu 1).</summary>
        public const float FaintLineHalfWidth = 0.02f;

        // Komşunun ortak çizgiyi aşan yarısının üstünde kalsın (kürede o yarı bu karonun düzleminden yüksekte).
        private const float FaintLineLift = 0.06f;

        /// <summary>Soluk çizginin yüzeyi.</summary>
        public const InkSurface FaintLineSurface = InkSurface.Muted;

        private static void AddFaintLine(MeshBuffer buffer, Vector3 a, Vector3 b, Vector3 lift)
        {
            Vector3 along = (b - a).normalized;
            Vector3 side = new Vector3(-along.z, 0f, along.x) * FaintLineHalfWidth;
            buffer.AddQuadOutward(a - side + lift, a + side + lift, b + side + lift, b - side + lift, FaintLineSurface, lift + Vector3.down);
        }

        // Merkezden çıkan ışının (y'siz) a–b doğrusuna uzaklığı.
        private static float RayToLine(Vector3 direction, Vector3 a, Vector3 b)
        {
            Vector3 along = b - a;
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
            _meshes.Clear();
            SeamEdges = 0;
        }
    }
}

using System;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Gezegenin boş hücrelerinin ince çizgisi (Ege'nin kararı, 2026-11-19: gezegen): en az bir yanı boş olan her hücre
    /// kenarı ince beyaz bir şerittir. Böylece gezegenin küre biçimi ve kalan boş yer görünür; dolu hücreler arasında çizgi
    /// yoktur (karolar kendini gösterir). Her hamleden, geri almadan ve yeni oyundan sonra denetleyici <see cref="Refresh"/>
    /// çağırır. Yalnızca gösterir.
    /// </summary>
    [RequireComponent(typeof(MapView))]
    [DisallowMultipleComponent]
    public sealed class PlanetGridView : MonoBehaviour
    {
        /// <summary>Çizginin genişliği (hücre boyutu 1 iken).</summary>
        public const float LineWidth = 0.04f;

        // Çizgi kürenin hafif üstünde: kenar kirişinin ortası küreden biraz içeride kalır.
        private const float Lift = 0.012f;

        private GameObject _object;
        private Mesh _mesh;

        /// <summary>Çizilen kenar sayısı.</summary>
        public int EdgeCount { get; private set; }

        /// <summary>Haritanın boş hücrelerinin kenarlarını yeniden çizer.</summary>
        public void Refresh(CellMap map)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }
            var mapView = GetComponent<MapView>();
            Planet planet = map.Planet;
            mapView.SetPlanet(planet); // hücre şekilleri bu gezegenin (aynı boyda bir şey değişmez)
            float size = mapView.HexSize;
            var layout = new CellLayout(planet, size);
            var buffer = new MeshBuffer();
            int edges = 0;
            // Alttaki küre biraz içeride: hücre düzlemleri arasındaki ince yarıkları aynı renkle doldurur, hiçbir yerde
            // hücre düzleminin üstüne çıkmaz (köşeler düzlemin en çok ~0,06 üstünde; 2026-12-08 ölçümü).
            float sink = (float)((layout.Radius - UnderlaySink * size) / layout.Radius);
            for (int index = 0; index < planet.CellCount; index++)
            {
                var cell = new CellCoord(planet.Size, index);
                bool empty = !map.IsOccupied(cell);
                Vector3 center = ToVector(layout.CellToWorld(cell));
                // Dolu hücrenin gövdesi ışık renginde (Ege, 2026-12-08: "beşgenler arası boşluklardan ışık hüzmesi gibi bir
                // şey çıksın"): düzenli karo ile hücre sınırı arasındaki aralıktan ışık sızar.
                InkSurface body = empty ? InkSurface.Planet : GapLight;
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    Vector3 c0 = ToVector(layout.Corner(cell, e)) * sink;
                    Vector3 c1 = ToVector(layout.Corner(cell, (e + 1) % CellEdges.Count)) * sink;
                    buffer.AddTriangleOutward(center * sink, c0, c1, body, Vector3.zero);
                }
                // Gezegen gövdesi (Ege, 2026-12-08: "karolar gezegene cuk diye otursun"): her hücre kendi düzleminde
                // düz bir beşgen; karo tam bu düzlemin üstüne oturur, gövde karonun içinden taşmaz.
                Vector3 planeCenter = mapView.CellLocalToMap(cell, Vector3.zero);
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    Vector3 p0 = mapView.CellLocalToMap(cell, PlaneCorner(layout, cell, e));
                    Vector3 p1 = mapView.CellLocalToMap(cell, PlaneCorner(layout, cell, (e + 1) % CellEdges.Count));
                    buffer.AddTriangleOutward(planeCenter, p0, p1, body, Vector3.zero);
                }
                if (!empty)
                {
                    continue;
                }
                // Boş hücre: hücrenin gerçek kenarı boyunca ince çizgi (Ege, 2026-12-08: "aralarında boşluk istemiyorum,
                // kenarlar hep kesişsin"). İki boş komşu ortak kenarın yarısını birer çizer; çizgiler köşelerde buluşur.
                // Komşu doluysa çizginin tamamı bu hücrede.
                Vector3 lift = Vector3.up * Lift;
                var outer = new Vector3[CellEdges.Count];
                var widths = new float[CellEdges.Count];
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    outer[e] = PlaneCorner(layout, cell, e);
                    bool neighborEmpty = !map.IsOccupied(new CellCoord(planet.Size, planet.Neighbor(index, e)));
                    widths[e] = neighborEmpty ? LineWidth * 0.5f : LineWidth;
                }
                Vector3[] inner = InsetPolygon(outer, widths);
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    int next = (e + 1) % CellEdges.Count;
                    buffer.AddQuadOutward(
                        mapView.CellLocalToMap(cell, outer[e] + lift),
                        mapView.CellLocalToMap(cell, outer[next] + lift),
                        mapView.CellLocalToMap(cell, inner[next] + lift),
                        mapView.CellLocalToMap(cell, inner[e] + lift),
                        InkSurface.Grid, Vector3.zero);
                    edges++;
                }
            }
            EdgeCount = edges;
            RefreshBeams(mapView, layout, map);
            ViewObjects.Destroy(_mesh);
            _mesh = buffer.ToMesh("Gezegen ızgarası");
            if (_object == null)
            {
                _object = new GameObject("Gezegen ızgarası");
                _object.transform.SetParent(transform, false);
                _object.AddComponent<MeshFilter>();
                var meshRenderer = _object.AddComponent<MeshRenderer>();
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }
            _object.GetComponent<MeshRenderer>().sharedMaterial = mapView.TileMaterial;
            _object.GetComponent<MeshFilter>().sharedMesh = _mesh;
            _object.SetActive(true); // gövde her zaman görünür (gezegen dolu olsa da karoların arası koyu derz)
        }

        // ---------- Işık hüzmeleri (Ege, 2026-12-08: "beşgenler arası boşluklardan ışık hüzmesi gibi bir şey") ----------

        /// <summary>Hüzmenin yüksekliği (hücre boyutu 1 iken).</summary>
        public const float BeamHeight = 0.3f;

        /// <summary>Hüzmenin dibindeki saydamlık (tepede sıfır).</summary>
        public const float BeamAlpha = 0.5f;

        /// <summary>Hüzmelerin malzemesi (Resources).</summary>
        public const string BeamMaterialName = "LightBeam";

        private GameObject _beamObject;
        private Mesh _beamMesh;
        private static Material _beamMaterial;

        /// <summary>Çizilen hüzme sayısı (dolu hücrelerin eşleşmeyen kenarları; ortak kenar bir kez).</summary>
        public int BeamCount { get; private set; }

        // Dolu her hücrenin gerçek kenarından yukarı yükselen, tepeye doğru sönen ince ışık perdesi.
        private void RefreshBeams(MapView mapView, CellLayout layout, CellMap map)
        {
            Planet planet = map.Planet;
            var vertices = new System.Collections.Generic.List<Vector3>();
            var colors = new System.Collections.Generic.List<Color>();
            var normals = new System.Collections.Generic.List<Vector3>();
            var indices = new System.Collections.Generic.List<int>();
            Color glow = BauhausPalette.Glow;
            Color bottom = new Color(glow.r, glow.g, glow.b, BeamAlpha);
            Color top = new Color(glow.r, glow.g, glow.b, 0f);
            Vector3 up = Vector3.up * BeamHeight;
            Vector3 lift = Vector3.up * Lift;
            int beams = 0;
            foreach (CellCoord cell in Beams ? map.OccupiedCells : (System.Collections.Generic.IReadOnlyCollection<CellCoord>)System.Array.Empty<CellCoord>())
            {
                // Eşleşen kenarda iki karo birleşik (SeamLayer köprüler): arada boşluk yok, ışık da yok. Yoksa perde eğik
                // bakışta karonun ve Hat çizgisinin üstüne pus gibi düşer (Ege, 2026-12-09 beş açı görüntüleri).
                int matched = SeamLayer.MatchMask(map, cell);
                Vector3 surfaceUp = (mapView.CellLocalToMap(cell, Vector3.up) - mapView.CellLocalToMap(cell, Vector3.zero)).normalized;
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    var neighbor = new CellCoord(planet.Size, planet.Neighbor(cell.Index, e));
                    if ((matched & (1 << e)) != 0 || (map.IsOccupied(neighbor) && neighbor.Index < cell.Index))
                    {
                        continue; // eşleşen kenar; ortak kenar bir kez
                    }
                    Vector3 a = PlaneCorner(layout, cell, e) + lift;
                    Vector3 b = PlaneCorner(layout, cell, (e + 1) % CellEdges.Count) + lift;
                    int start = vertices.Count;
                    vertices.Add(mapView.CellLocalToMap(cell, a));
                    vertices.Add(mapView.CellLocalToMap(cell, b));
                    vertices.Add(mapView.CellLocalToMap(cell, b + up));
                    vertices.Add(mapView.CellLocalToMap(cell, a + up));
                    colors.Add(bottom);
                    colors.Add(bottom);
                    colors.Add(top);
                    colors.Add(top);
                    for (int k = 0; k < 4; k++)
                    {
                        normals.Add(surfaceUp); // gölgelendirici bakış yataylaştıkça söndürür
                    }
                    indices.Add(start); indices.Add(start + 1); indices.Add(start + 2);
                    indices.Add(start); indices.Add(start + 2); indices.Add(start + 3);
                    beams++;
                }
            }
            BeamCount = beams;
            ViewObjects.Destroy(_beamMesh);
            _beamMesh = null;
            if (_beamMaterial == null)
            {
                _beamMaterial = Resources.Load<Material>(BeamMaterialName);
            }
            if (beams == 0 || _beamMaterial == null)
            {
                if (_beamObject != null)
                {
                    _beamObject.SetActive(false);
                }
                return;
            }
            _beamMesh = new Mesh { name = "Işık hüzmeleri" };
            _beamMesh.SetVertices(vertices);
            _beamMesh.SetColors(colors);
            _beamMesh.SetNormals(normals);
            _beamMesh.SetTriangles(indices, 0);
            _beamMesh.RecalculateBounds();
            if (_beamObject == null)
            {
                _beamObject = new GameObject("Işık hüzmeleri");
                _beamObject.transform.SetParent(transform, false);
                _beamObject.AddComponent<MeshFilter>();
                var beamRenderer = _beamObject.AddComponent<MeshRenderer>();
                beamRenderer.shadowCastingMode = ShadowCastingMode.Off;
                beamRenderer.receiveShadows = false;
                beamRenderer.sharedMaterial = _beamMaterial;
            }
            _beamObject.GetComponent<MeshFilter>().sharedMesh = _beamMesh;
            _beamObject.SetActive(true);
        }

        /// <summary>
        /// Dolu hücrenin gövdesi: karolar arası ince derzde görünen renk. 2026-12-09 (Ege: "arkasındaki sarılığı görmek
        /// istemiyorum"): ışık rengi yerine gezegenin kendi rengi.
        /// </summary>
        public const InkSurface GapLight = InkSurface.Planet;

        /// <summary>Karolar arasından ışık hüzmesi yükselsin mi (2026-12-09: kapalı; Ege sarılığı istemedi).</summary>
        public static bool Beams = false;

        /// <summary>Alttaki kürenin hücre köşelerinden ne kadar içeride durduğu (hücre boyutu 1 iken).</summary>
        public const float UnderlaySink = 0.08f;

        // Hücrenin gerçek köşesinin kendi düzlemindeki izdüşümü (karo yerel uzayı, boyut 1).
        private static Vector3 PlaneCorner(CellLayout layout, CellCoord cell, int corner)
        {
            var (x, z) = layout.LocalCorner(cell, corner);
            return new Vector3((float)x, 0f, (float)z);
        }

        /// <summary>
        /// Dışbükey çokgeni (XZ düzleminde, köşe i kenar i'nin başı) her kenarından kendi genişliği kadar içe alır; iç köşe
        /// komşu iki içe alınmış kenar doğrusunun kesişimidir (gönye).
        /// </summary>
        public static Vector3[] InsetPolygon(Vector3[] corners, float[] widths)
        {
            int n = corners.Length;
            Vector2 centroid = Vector2.zero;
            foreach (Vector3 c in corners)
            {
                centroid += new Vector2(c.x, c.z) / n;
            }
            var points = new Vector2[n];
            var directions = new Vector2[n];
            for (int e = 0; e < n; e++)
            {
                Vector2 a = new Vector2(corners[e].x, corners[e].z);
                Vector2 b = new Vector2(corners[(e + 1) % n].x, corners[(e + 1) % n].z);
                Vector2 d = (b - a).normalized;
                Vector2 normal = new Vector2(-d.y, d.x);
                if (Vector2.Dot(normal, centroid - a) < 0f)
                {
                    normal = -normal; // içe doğru
                }
                points[e] = a + normal * widths[e];
                directions[e] = d;
            }
            var inner = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                int previous = (i + n - 1) % n; // köşe i: kenar i-1 ile kenar i
                Vector2 p = points[previous], r = directions[previous];
                Vector2 q = points[i], s = directions[i];
                float cross = r.x * s.y - r.y * s.x;
                Vector2 corner = Mathf.Abs(cross) < 1e-6f
                    ? q
                    : p + r * (((q.x - p.x) * s.y - (q.y - p.y) * s.x) / cross);
                inner[i] = new Vector3(corner.x, 0f, corner.y);
            }
            return inner;
        }

        private static Vector3 ToVector(Vec3 v) => new Vector3((float)v.X, (float)v.Y, (float)v.Z);

        /// <summary>Nesneyi ve mesh'i bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            ViewObjects.Destroy(_object);
            ViewObjects.Destroy(_mesh);
            ViewObjects.Destroy(_beamObject);
            ViewObjects.Destroy(_beamMesh);
            _object = null;
            _mesh = null;
            _beamObject = null;
            _beamMesh = null;
            EdgeCount = 0;
            BeamCount = 0;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }
    }
}

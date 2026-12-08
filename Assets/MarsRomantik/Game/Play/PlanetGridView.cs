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
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    Vector3 c0 = ToVector(layout.Corner(cell, e)) * sink;
                    Vector3 c1 = ToVector(layout.Corner(cell, (e + 1) % CellEdges.Count)) * sink;
                    buffer.AddTriangleOutward(center * sink, c0, c1, InkSurface.Planet, Vector3.zero);
                }
                // Gezegen gövdesi (Ege, 2026-12-08: "karolar gezegene cuk diye otursun"): her hücre kendi düzleminde
                // düz bir beşgen; karo tam bu düzlemin üstüne oturur, gövde karonun içinden taşmaz.
                Vector3 planeCenter = mapView.CellLocalToMap(cell, Vector3.zero);
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    Vector3 p0 = mapView.CellLocalToMap(cell, PlaneCorner(layout, cell, e));
                    Vector3 p1 = mapView.CellLocalToMap(cell, PlaneCorner(layout, cell, (e + 1) % CellEdges.Count));
                    buffer.AddTriangleOutward(planeCenter, p0, p1, InkSurface.Planet, Vector3.zero);
                }
                if (!empty)
                {
                    continue;
                }
                // Boş hücre: karonun alacağı düzenli Kahire beşgeninin kesintisiz ince çizgisi (asimetrik hücre sınırı yok).
                CellShape shape = mapView.ShapeOf(cell);
                CellShape outer = shape.WithRadius(1f);
                CellShape inner = shape.WithRadius(1f - LineWidth);
                Vector3 lift = Vector3.up * Lift;
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    buffer.AddQuadOutward(
                        mapView.CellLocalToMap(cell, outer.CornerBefore(e) + lift),
                        mapView.CellLocalToMap(cell, outer.CornerAfter(e) + lift),
                        mapView.CellLocalToMap(cell, inner.CornerAfter(e) + lift),
                        mapView.CellLocalToMap(cell, inner.CornerBefore(e) + lift),
                        InkSurface.Grid, Vector3.zero);
                    edges++;
                }
            }
            EdgeCount = edges;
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

        /// <summary>Alttaki kürenin hücre köşelerinden ne kadar içeride durduğu (hücre boyutu 1 iken).</summary>
        public const float UnderlaySink = 0.08f;

        // Hücrenin gerçek köşesinin kendi düzlemindeki izdüşümü (karo yerel uzayı, boyut 1).
        private static Vector3 PlaneCorner(CellLayout layout, CellCoord cell, int corner)
        {
            var (x, z) = layout.LocalCorner(cell, corner);
            return new Vector3((float)x, 0f, (float)z);
        }

        private static Vector3 ToVector(Vec3 v) => new Vector3((float)v.X, (float)v.Y, (float)v.Z);

        /// <summary>Nesneyi ve mesh'i bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            ViewObjects.Destroy(_object);
            ViewObjects.Destroy(_mesh);
            _object = null;
            _mesh = null;
            EdgeCount = 0;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }
    }
}

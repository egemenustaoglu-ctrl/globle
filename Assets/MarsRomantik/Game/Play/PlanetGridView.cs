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
            float size = mapView.HexSize;
            var layout = new CellLayout(planet, size);
            var buffer = new MeshBuffer();
            int edges = 0;
            for (int index = 0; index < planet.CellCount; index++)
            {
                var cell = new CellCoord(planet.Size, index);
                bool empty = !map.IsOccupied(cell);
                // Gezegen gövdesi (Bauhaus, 2026-11-20): her hücre koyu arduvaz bir beşgenle dolar. Gezegen kum zeminde
                // koyu bir daire olarak durur; karolar onun üstünde renk lekeleridir, aralarındaki boşluk koyu derz olur.
                Vector3 center = ToVector(layout.CellToWorld(cell));
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    Vector3 c0 = ToVector(layout.Corner(cell, e));
                    Vector3 c1 = ToVector(layout.Corner(cell, (e + 1) % CellEdges.Count));
                    buffer.AddTriangleOutward(center, c0, c1, InkSurface.Planet, Vector3.zero);
                }
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    CellCoord neighbor = cell.Neighbor((CellEdge)e);
                    if (neighbor.Index < index || (!empty && map.IsOccupied(neighbor)))
                    {
                        continue; // her kenar bir kez; iki yanı dolu kenar çizilmez
                    }
                    Vector3 a = ToVector(layout.Corner(cell, e));
                    Vector3 b = ToVector(layout.Corner(cell, (e + 1) % CellEdges.Count));
                    Vector3 up = (a + b).normalized;
                    Vector3 side = Vector3.Cross(b - a, up).normalized * (LineWidth * size * 0.5f);
                    Vector3 lift = up * (Lift * size);
                    a += lift;
                    b += lift;
                    buffer.AddQuadOutward(a - side, b - side, b + side, a + side, InkSurface.Grid, Vector3.zero);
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

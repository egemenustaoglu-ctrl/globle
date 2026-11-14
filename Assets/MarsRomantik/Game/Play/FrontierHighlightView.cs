using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Konulabilir hücreleri (dolu komşusu olan boş hücreler) soluk halkalarla gösterir. Yalnızca
    /// gösterimdir: hangi hücrenin konulabilir olduğunu harita söyler.
    /// </summary>
    [RequireComponent(typeof(MapView))]
    [DisallowMultipleComponent]
    public sealed class FrontierHighlightView : MonoBehaviour
    {
        private readonly List<GameObject> _markers = new List<GameObject>();
        private Transform _container;
        private Mesh _mesh;
        private int _activeCount;

        /// <summary>Şu an görünen halka sayısı.</summary>
        public int MarkerCount => _activeCount;

        /// <summary>Haritanın sınır hücrelerini gösterir; önceki halkalar yeniden kullanılır.</summary>
        public void Show(HexMap map)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            var mapView = GetComponent<MapView>();
            if (mapView.Palette == null)
            {
                throw new InvalidOperationException("MapView'a palet atanmamış.");
            }

            if (_mesh == null)
            {
                _mesh = TileMeshBuilder.BuildFrontierMarkerMesh(mapView.Palette);
            }
            if (_container == null)
            {
                _container = new GameObject("Konulabilir hücreler").transform;
                _container.SetParent(transform, false);
            }

            HexCoord[] cells = map.GetFrontierSorted();
            float size = mapView.HexSize;
            for (int i = 0; i < cells.Length; i++)
            {
                GameObject marker = i < _markers.Count ? _markers[i] : CreateMarker(mapView.TileMaterial);
                marker.transform.localPosition = mapView.CellToLocalPosition(cells[i]);
                marker.transform.localScale = new Vector3(size, size, size);
                marker.SetActive(true);
            }
            for (int i = cells.Length; i < _markers.Count; i++)
            {
                _markers[i].SetActive(false);
            }
            _activeCount = cells.Length;
        }

        /// <summary>Halkaları ve mesh'i bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            if (_container != null)
            {
                ViewObjects.Destroy(_container.gameObject);
                _container = null;
            }
            _markers.Clear();
            _activeCount = 0;

            ViewObjects.Destroy(_mesh);
            _mesh = null;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }

        private GameObject CreateMarker(Material material)
        {
            var marker = new GameObject("Halka");
            marker.transform.SetParent(_container, false);
            marker.AddComponent<MeshFilter>().sharedMesh = _mesh;
            var meshRenderer = marker.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            _markers.Add(marker);
            return marker;
        }
    }
}

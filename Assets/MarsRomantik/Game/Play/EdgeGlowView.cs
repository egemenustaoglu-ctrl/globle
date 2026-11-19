using System;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Uyumlu kenar ışıldaması (Dorfromantik'teki gibi): eldeki karo bir hücrenin üstündeyken, komşusuyla uyuşan her
    /// kenarın çizgisi yanar. 1-bit karşılığı: kenar çizgisinde siyah çerçeveli kalın beyaz bir çizgi.
    /// Işık karonun kenarındadır; sembollerin üstüne binmez. Uyuşmayan kenar hata değildir, yanmaz. Yalnızca gösterir.
    /// </summary>
    [RequireComponent(typeof(MapView))]
    [DisallowMultipleComponent]
    public sealed class EdgeGlowView : MonoBehaviour
    {
        private GameObject _object;
        private MeshFilter _filter;
        private Mesh _mesh;
        private int _key = -1;
        private float _height = float.NaN;
        private CellCoord _cell;
        private int _shapeVersion = -1;

        /// <summary>Işıldama şu an görünüyor mu.</summary>
        public bool IsShowing => _object != null && _object.activeSelf;

        /// <summary>Yanan kenar sayısı.</summary>
        public int GlowingEdges { get; private set; }

        /// <summary>
        /// Hücrede, kenar durumlarına göre ışıldamayı gösterir. <paramref name="height"/> ışığın yüksekliği (altıgen
        /// boyutu 1 iken; eldeki karonun üst yüzü). Yanacak kenar yoksa gizler.
        /// </summary>
        public void Show(CellCoord cell, EdgeFit[] fits, float height)
        {
            if (fits == null)
            {
                throw new ArgumentNullException(nameof(fits));
            }

            int key = 0;
            int glowing = 0;
            for (int i = 0; i < fits.Length; i++)
            {
                bool match = fits[i] == EdgeFit.Match;
                key = key * 2 + (match ? 1 : 0);
                glowing += match ? 1 : 0;
            }
            GlowingEdges = glowing;
            if (glowing == 0)
            {
                Hide();
                return;
            }

            var mapView = GetComponent<MapView>();
            // Organik hücrede ışık hücrenin kendi kenarındadır: mesh hücreye de bağlıdır.
            bool shapeChanged = mapView.ShapeVersion != _shapeVersion || (mapView.IsOrganic && cell != _cell);
            if (_mesh == null || key != _key || height != _height || shapeChanged)
            {
                ViewObjects.Destroy(_mesh);
                _mesh = OverlayMeshBuilder.BuildEdgeGlowMesh(mapView.Palette, fits, height, mapView.ShapeOf(cell));
                _key = key;
                _height = height;
                _cell = cell;
                _shapeVersion = mapView.ShapeVersion;
            }

            if (_object == null)
            {
                _object = new GameObject("Uyum ışıldaması");
                _object.transform.SetParent(transform, false);
                _filter = _object.AddComponent<MeshFilter>();
                var meshRenderer = _object.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = mapView.TileMaterial;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }
            _filter.sharedMesh = _mesh;
            float size = mapView.HexSize;
            _object.transform.localPosition = mapView.CellToLocalPosition(cell);
            _object.transform.localScale = new Vector3(size, size, size);
            _object.SetActive(true);
        }

        /// <summary>Işıldamayı gizler.</summary>
        public void Hide()
        {
            if (_object != null)
            {
                _object.SetActive(false);
            }
            GlowingEdges = 0;
        }

        /// <summary>Nesneyi ve mesh'i bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            ViewObjects.Destroy(_object);
            ViewObjects.Destroy(_mesh);
            _object = null;
            _filter = null;
            _mesh = null;
            _key = -1;
            _height = float.NaN;
            _shapeVersion = -1;
            GlowingEdges = 0;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }
    }
}

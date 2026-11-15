using System;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Eldeki karonun, üstünde durduğu hücrede hangi kenarlarının uyumlu olacağını gösterir (Backlog M1-2):
    /// puan veren (uyuşan) kenarda kâğıt çubuk, hat kısıtını bozan kenarda çapraz çizgi; uyuşmayan kenar hata değildir, işaretlenmez.
    /// Yalnızca gösterimdir; kural kararını harita verir. Mesh yalnızca kenar durumları ya da yükseklik
    /// değişince yeniden üretilir.
    /// </summary>
    [RequireComponent(typeof(MapView))]
    [DisallowMultipleComponent]
    public sealed class EdgePreviewView : MonoBehaviour
    {
        private GameObject _object;
        private MeshFilter _filter;
        private Mesh _mesh;
        private int _key = -1;
        private float _height = float.NaN;

        /// <summary>Önizleme şu an görünüyor mu.</summary>
        public bool IsShowing => _object != null && _object.activeSelf;

        /// <summary>Gösterilen kenar durumları; görünmüyorsa null.</summary>
        public EdgeFit[] Fits { get; private set; }

        /// <summary>
        /// Hücrede, verilen kenar durumlarıyla önizlemeyi gösterir. <paramref name="height"/> eldeki karonun üst
        /// yüzünün yüksekliğidir (altıgen boyutu 1 iken).
        /// </summary>
        public void Show(HexCoord cell, EdgeFit[] fits, float height)
        {
            if (fits == null)
            {
                throw new ArgumentNullException(nameof(fits));
            }

            var mapView = GetComponent<MapView>();
            int key = Key(fits);
            if (_mesh == null || key != _key || height != _height)
            {
                ViewObjects.Destroy(_mesh);
                _mesh = TileMeshBuilder.BuildEdgePreviewMesh(mapView.Palette, fits, height);
                _key = key;
                _height = height;
                Fits = (EdgeFit[])fits.Clone();
            }

            if (_object == null)
            {
                _object = new GameObject("Kenar önizlemesi");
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

        /// <summary>Önizlemeyi gizler.</summary>
        public void Hide()
        {
            if (_object != null)
            {
                _object.SetActive(false);
            }
            Fits = null;
            _key = -1; // yeniden gösterilince Fits tazelenir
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
            Fits = null;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }

        // Altı kenar × 4 durum.
        private static int Key(EdgeFit[] fits)
        {
            int key = 0;
            for (int i = 0; i < fits.Length; i++)
            {
                key = key * 4 + (int)fits[i];
            }
            return key;
        }
    }
}

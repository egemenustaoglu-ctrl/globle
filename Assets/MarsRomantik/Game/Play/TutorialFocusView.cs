using MarsRomantik.Core.Grid;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Tutorial hedefinin işareti (Ege, 2026-11-24; tasarım §3): adımın hedef hücresinde nabız gibi atan nane halka. Hücre
    /// doluysa halka karonun üst yüzünde durur. MapView ile aynı nesnede çalışır.
    /// </summary>
    public sealed class TutorialFocusView : MonoBehaviour
    {
        /// <summary>Nabız periyodu (saniye) ve genliği (ölçek oranı).</summary>
        public const float PulseSeconds = 1.8f;  // hareket hastalığı turu (2026-11-26): 1,1 → 1,8
        public const float PulseAmount = 0.04f;  // 0,06 → 0,04

        private GameObject _ring;
        private Mesh _mesh;
        private MapView _mapView;
        private CellCoord _cell;
        private float _lift;
        private bool _showing;

        /// <summary>Halka görünüyor mu (testler için).</summary>
        public bool IsShowing => _showing;

        /// <summary>Halkanın hücresi.</summary>
        public CellCoord Cell => _cell;

        /// <summary>Halkayı hücrede gösterir; <paramref name="onTile"/> ise karonun üstünde.</summary>
        public void Show(CellCoord cell, bool onTile)
        {
            _mapView = GetComponent<MapView>();
            if (_mapView == null || _mapView.Palette == null)
            {
                return;
            }
            ViewObjects.Destroy(_mesh);
            _mesh = OverlayMeshBuilder.BuildFocusRingMesh(_mapView.Palette, _mapView.ShapeOf(cell));
            if (_ring == null)
            {
                _ring = new GameObject("Tutorial hedefi", typeof(MeshFilter), typeof(MeshRenderer));
                _ring.transform.SetParent(transform, false);
                var meshRenderer = _ring.GetComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = _mapView.TileMaterial;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }
            _ring.GetComponent<MeshFilter>().sharedMesh = _mesh;
            _cell = cell;
            _lift = onTile ? _mapView.Palette.Thickness * _mapView.HexSize + 0.004f : 0.004f;
            _showing = true;
            _ring.SetActive(true);
            Place(0f);
        }

        public void Hide()
        {
            _showing = false;
            if (_ring != null)
            {
                _ring.SetActive(false);
            }
        }

        /// <summary>Nabzın ölçeği (zamana göre; testler için).</summary>
        public static float PulseScale(float seconds)
        {
            return 1f + PulseAmount * Mathf.Sin(seconds * Mathf.PI * 2f / PulseSeconds);
        }

        private void Update()
        {
            if (_showing)
            {
                Place(GameSettings.Current.AmbientMotion ? Time.unscaledTime : 0f);
            }
        }

        private void Place(float seconds)
        {
            if (_ring != null && _mapView != null)
            {
                _mapView.PlaceOnCell(_ring.transform, _cell, _lift, _mapView.HexSize * PulseScale(seconds));
            }
        }

        public void ReleaseResources()
        {
            ViewObjects.Destroy(_ring);
            _ring = null;
            ViewObjects.Destroy(_mesh);
            _mesh = null;
            _showing = false;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }
    }
}

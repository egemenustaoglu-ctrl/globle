using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Sınır hücrelerini (dolu komşusu olan boş hücreler) gösterir (Backlog M1-2). Eldeki karonun mevcut
    /// dönüşüyle konabileceği hücreler dama desenli halkayla, hat kısıtı yüzünden kapalı olanlar koyu halka
    /// ve çapraz bir çizgiyle (⊘) işaretlenir. Karo döndürülünce yenilenir. Yalnızca gösterimdir: hangi
    /// hücreye konabileceğini harita söyler ve oyun bu bilgiyle bir kural işletmez.
    /// </summary>
    [RequireComponent(typeof(MapView))]
    [DisallowMultipleComponent]
    public sealed class FrontierHighlightView : MonoBehaviour
    {
        private readonly List<GameObject> _markers = new List<GameObject>();
        private readonly List<MeshFilter> _filters = new List<MeshFilter>();
        private readonly List<HexCoord> _cells = new List<HexCoord>();
        private readonly HashSet<HexCoord> _blocked = new HashSet<HexCoord>();
        private Transform _container;
        private Mesh _openMesh;
        private Mesh _blockedMesh;
        private int _activeCount;
        private int _blockedCount;

        /// <summary>Şu an görünen işaret sayısı (açık ve kapalı).</summary>
        public int MarkerCount => _activeCount;

        /// <summary>Kapalı (hat kısıtı yüzünden konamayan) işaret sayısı.</summary>
        public int BlockedCount => _blockedCount;

        /// <summary>Hücrenin işareti kapalı mı; hücre gösterilmiyorsa false.</summary>
        public bool IsBlocked(HexCoord cell)
        {
            return _blocked.Contains(cell);
        }

        /// <summary>Haritanın sınır hücrelerini, elde karo yokmuş gibi (hepsi açık) gösterir.</summary>
        public void Show(HexMap map)
        {
            Show(map, null);
        }

        /// <summary>
        /// Haritanın sınır hücrelerini gösterir. Oturum verilirse her hücre eldeki karonun mevcut dönüşüyle sınanır;
        /// konamayan hücre kapalı işaret alır. Oturumun elinde karo yoksa (deste bitti) işaret gösterilmez.
        /// </summary>
        public void Show(HexMap map, PlacementSession session)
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

            if (_openMesh == null)
            {
                _openMesh = TileMeshBuilder.BuildFrontierMarkerMesh(mapView.Palette);
            }
            if (_blockedMesh == null)
            {
                _blockedMesh = TileMeshBuilder.BuildBlockedMarkerMesh(mapView.Palette);
            }
            if (_container == null)
            {
                _container = new GameObject("Konulabilir hücreler").transform;
                _container.SetParent(transform, false);
            }

            bool noHand = session != null && !session.HasHand;
            HexCoord[] cells = noHand ? new HexCoord[0] : map.GetFrontierSorted();
            bool checkHand = session != null && session.Map == map && session.HasHand;
            float size = mapView.HexSize;
            _cells.Clear();
            _blocked.Clear();
            _blockedCount = 0;
            for (int i = 0; i < cells.Length; i++)
            {
                bool blocked = checkHand && session.CheckHand(cells[i]) != PlacementResult.Ok;
                if (blocked)
                {
                    _blocked.Add(cells[i]);
                    _blockedCount++;
                }

                GameObject marker = i < _markers.Count ? _markers[i] : CreateMarker(mapView.TileMaterial);
                _filters[i].sharedMesh = blocked ? _blockedMesh : _openMesh;
                marker.transform.localPosition = mapView.CellToLocalPosition(cells[i]);
                marker.transform.localScale = new Vector3(size, size, size);
                marker.SetActive(true);
                _cells.Add(cells[i]);
            }
            for (int i = cells.Length; i < _markers.Count; i++)
            {
                _markers[i].SetActive(false);
            }
            _activeCount = cells.Length;
        }

        /// <summary>İşaretleri ve mesh'leri bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            if (_container != null)
            {
                ViewObjects.Destroy(_container.gameObject);
                _container = null;
            }
            _markers.Clear();
            _filters.Clear();
            _cells.Clear();
            _blocked.Clear();
            _activeCount = 0;
            _blockedCount = 0;

            ViewObjects.Destroy(_openMesh);
            ViewObjects.Destroy(_blockedMesh);
            _openMesh = null;
            _blockedMesh = null;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }

        private GameObject CreateMarker(Material material)
        {
            var marker = new GameObject("Halka");
            marker.transform.SetParent(_container, false);
            _filters.Add(marker.AddComponent<MeshFilter>());
            var meshRenderer = marker.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            _markers.Add(marker);
            return marker;
        }
    }
}

using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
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
        private readonly List<CellCoord> _cells = new List<CellCoord>();
        private readonly HashSet<CellCoord> _blocked = new HashSet<CellCoord>();
        private Transform _container;
        // Hücreye özel halka mesh'leri (açık, kapalı); şekil ayarı değişince bırakılır.
        private readonly CellMeshCache _openCellMeshes = new CellMeshCache();
        private readonly CellMeshCache _blockedCellMeshes = new CellMeshCache();
        private readonly HashSet<CellCoord> _cellSet = new HashSet<CellCoord>();
        private int _activeCount;
        private int _blockedCount;

        /// <summary>Şu an görünen işaret sayısı (açık ve kapalı).</summary>
        public int MarkerCount => _activeCount;

        private bool _hasHidden;
        private CellCoord _hidden;

        /// <summary>
        /// Eldeki karonun üstünde durduğu hücrenin halkasını gizler (Ege, 2026-12-08: havadaki karonun kenar çizgileri
        /// ile hücrenin halkası aynı yerde üst üste görünüyordu); <paramref name="cell"/> null ise hepsi görünür.
        /// </summary>
        public void HideAt(CellCoord? cell)
        {
            bool has = cell.HasValue;
            if (has == _hasHidden && (!has || cell.Value == _hidden))
            {
                return;
            }
            _hasHidden = has;
            _hidden = has ? cell.Value : default;
            for (int i = 0; i < _activeCount && i < _cells.Count; i++)
            {
                _markers[i].SetActive(!_hasHidden || _cells[i] != _hidden);
            }
        }

        /// <summary>Hücrenin halkası şu an görünüyor mu (gösterilmiyorsa false).</summary>
        public bool IsMarkerVisible(CellCoord cell)
        {
            int index = _cells.IndexOf(cell);
            return index >= 0 && index < _activeCount && _markers[index].activeSelf;
        }

        /// <summary>Kapalı (hat kısıtı yüzünden konamayan) işaret sayısı.</summary>
        public int BlockedCount => _blockedCount;

        /// <summary>Hücrenin işareti kapalı mı; hücre gösterilmiyorsa false.</summary>
        public bool IsBlocked(CellCoord cell)
        {
            return _blocked.Contains(cell);
        }

        /// <summary>Haritanın sınır hücrelerini, elde karo yokmuş gibi (hepsi açık) gösterir.</summary>
        public void Show(CellMap map)
        {
            Show(map, null);
        }

        /// <summary>
        /// Haritanın sınır hücrelerini gösterir. Oturum verilirse her hücre eldeki karonun mevcut dönüşüyle sınanır;
        /// konamayan hücre kapalı işaret alır. Oturumun elinde karo yoksa (deste bitti) işaret gösterilmez.
        /// </summary>
        public void Show(CellMap map, PlacementSession session)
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

            _openCellMeshes.Sync(mapView.ShapeVersion);
            _blockedCellMeshes.Sync(mapView.ShapeVersion);
            if (_container == null)
            {
                _container = new GameObject("Konulabilir hücreler").transform;
                _container.SetParent(transform, false);
            }

            bool noHand = session != null && !session.HasHand;
            CellCoord[] cells = noHand ? new CellCoord[0] : map.GetFrontierSorted();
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
                _filters[i].sharedMesh = MarkerMesh(mapView, cells[i], blocked);
                mapView.PlaceOnCell(marker.transform, cells[i], 0f, size);
                marker.SetActive(!_hasHidden || cells[i] != _hidden);
                _cells.Add(cells[i]);
            }
            for (int i = cells.Length; i < _markers.Count; i++)
            {
                _markers[i].SetActive(false);
            }
            _activeCount = cells.Length;
            _cellSet.Clear();
            for (int i = 0; i < cells.Length; i++)
            {
                if (_blocked.Contains(cells[i]))
                {
                    continue; // kapalı hücrenin açık halkası bırakılır
                }
                _cellSet.Add(cells[i]);
            }
            _openCellMeshes.PruneExcept(_cellSet);
            _blockedCellMeshes.PruneExcept(_blocked);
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

            _openCellMeshes.Clear();
            _blockedCellMeshes.Clear();
        }

        /// <summary>Hücreye özel halka mesh'i sayısı.</summary>
        public int CellMeshCount => _openCellMeshes.Count + _blockedCellMeshes.Count;

        /// <summary>Hücrenin önbellekte halka mesh'i var mı.</summary>
        public bool HasCellMesh(CellCoord cell) => _openCellMeshes.Contains(cell) || _blockedCellMeshes.Contains(cell);

        // Halka hücrenin kendi şeklindedir: oyuncu karonun alacağı biçimi önceden görür.
        private Mesh MarkerMesh(MapView mapView, CellCoord cell, bool blocked)
        {
            CellMeshCache cache = blocked ? _blockedCellMeshes : _openCellMeshes;
            if (!cache.TryGet(cell, out Mesh mesh))
            {
                CellShape shape = mapView.ShapeOf(cell);
                mesh = blocked
                    ? OverlayMeshBuilder.BuildBlockedMarkerMesh(mapView.Palette, shape)
                    : OverlayMeshBuilder.BuildFrontierMarkerMesh(mapView.Palette, shape);
                cache.Set(cell, mesh);
            }
            return mesh;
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

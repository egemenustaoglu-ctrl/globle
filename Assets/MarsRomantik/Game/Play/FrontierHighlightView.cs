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
        // Organik: hücreye özel halka mesh'leri (açık, kapalı); şekil ayarı değişince bırakılır.
        private readonly Dictionary<HexCoord, Mesh> _openCellMeshes = new Dictionary<HexCoord, Mesh>();
        private readonly Dictionary<HexCoord, Mesh> _blockedCellMeshes = new Dictionary<HexCoord, Mesh>();
        private int _shapeVersion = -1;
        private readonly List<HexCoord> _prune = new List<HexCoord>();
        private readonly HashSet<HexCoord> _cellSet = new HashSet<HexCoord>();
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

            if (mapView.ShapeVersion != _shapeVersion)
            {
                ReleaseCellMeshes();
                _shapeVersion = mapView.ShapeVersion;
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
                _filters[i].sharedMesh = MarkerMesh(mapView, cells[i], blocked);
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
            _cellSet.Clear();
            for (int i = 0; i < cells.Length; i++)
            {
                if (_blocked.Contains(cells[i]))
                {
                    continue; // kapalı hücrenin açık halkası bırakılır
                }
                _cellSet.Add(cells[i]);
            }
            PruneCellMeshes(_openCellMeshes, _cellSet);
            PruneCellMeshes(_blockedCellMeshes, _blocked);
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
            ReleaseCellMeshes();
        }

        /// <summary>Hücreye özel (organik) halka mesh'i sayısı.</summary>
        public int CellMeshCount => _openCellMeshes.Count + _blockedCellMeshes.Count;

        /// <summary>Hücrenin önbellekte (organik) halka mesh'i var mı.</summary>
        public bool HasCellMesh(HexCoord cell) => _openCellMeshes.ContainsKey(cell) || _blockedCellMeshes.ContainsKey(cell);

        // Organik hücrede halka hücrenin kendi şeklindedir: oyuncu karonun alacağı biçimi önceden görür.
        private Mesh MarkerMesh(MapView mapView, HexCoord cell, bool blocked)
        {
            if (!mapView.IsOrganic)
            {
                return blocked ? _blockedMesh : _openMesh;
            }
            Dictionary<HexCoord, Mesh> cache = blocked ? _blockedCellMeshes : _openCellMeshes;
            if (!cache.TryGetValue(cell, out Mesh mesh))
            {
                CellShape shape = mapView.ShapeOf(cell);
                mesh = blocked
                    ? TileMeshBuilder.BuildBlockedMarkerMesh(mapView.Palette, shape)
                    : TileMeshBuilder.BuildFrontierMarkerMesh(mapView.Palette, shape);
                cache.Add(cell, mesh);
            }
            return mesh;
        }

        // Artık sınırda olmayan (dolmuş) hücrelerin halka mesh'leri bırakılır; önbellek haritayla büyümesin.
        private void PruneCellMeshes(Dictionary<HexCoord, Mesh> cache, HashSet<HexCoord> shown)
        {
            _prune.Clear();
            foreach (HexCoord cell in cache.Keys)
            {
                if (!shown.Contains(cell))
                {
                    _prune.Add(cell);
                }
            }
            foreach (HexCoord cell in _prune)
            {
                ViewObjects.Destroy(cache[cell]);
                cache.Remove(cell);
            }
        }

        private void ReleaseCellMeshes()
        {
            foreach (Mesh mesh in _openCellMeshes.Values)
            {
                ViewObjects.Destroy(mesh);
            }
            foreach (Mesh mesh in _blockedCellMeshes.Values)
            {
                ViewObjects.Destroy(mesh);
            }
            _openCellMeshes.Clear();
            _blockedCellMeshes.Clear();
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

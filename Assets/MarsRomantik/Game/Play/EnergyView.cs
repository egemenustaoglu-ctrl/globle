using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Enerjili grupları gösterir (Backlog M2-3; 1-bit: renk değil desen). Enerjili bir grubun her kenarının diliminde,
    /// kenar boyunca siyah çerçeveli beyaz bir zikzak (kıvılcım) çizilir; böylece enerjinin grubun tamamına yayıldığı
    /// görülür. Yalnızca dört ihtiyacın (Daire, Üçgen, Kare, Artı) grupları işaretlenir; Şimşek grupları skora girmediği
    /// için işaretlenmez (Ege'nin kararı). Her hamleden ve geri almadan sonra denetleyici <see cref="Refresh"/> çağırır.
    /// </summary>
    [RequireComponent(typeof(MapView))]
    [DisallowMultipleComponent]
    public sealed class EnergyView : MonoBehaviour
    {
        private readonly Dictionary<HexCoord, GameObject> _objects = new Dictionary<HexCoord, GameObject>();
        private readonly Dictionary<HexCoord, int> _masks = new Dictionary<HexCoord, int>();
        private readonly Dictionary<int, Mesh> _meshes = new Dictionary<int, Mesh>();
        private readonly Dictionary<HexCoord, Mesh> _cellMeshes = new Dictionary<HexCoord, Mesh>(); // organik: hücreye özel
        private readonly HashSet<HexCoord> _stale = new HashSet<HexCoord>();
        private int _shapeVersion = -1;

        /// <summary>İşaretli (enerjili gruba ait) kenar sayısı.</summary>
        public int MarkedEdges { get; private set; }

        /// <summary>Hücredeki işaretin kenar maskesi (bit i = kenar i); işaret yoksa 0.</summary>
        public int MaskAt(HexCoord cell) => _masks.TryGetValue(cell, out int mask) ? mask : 0;

        /// <summary>Haritadaki enerjili grupların kenarlarını yeniden işaretler.</summary>
        public void Refresh(HexMap map)
        {
            var mapView = GetComponent<MapView>();
            if (mapView.ShapeVersion != _shapeVersion)
            {
                ReleaseResources(); // hücre şekilleri değişti
                _shapeVersion = mapView.ShapeVersion;
            }
            int marked = 0;
            _stale.Clear();
            _stale.UnionWith(_masks.Keys);
            foreach (HexCoord cell in map.OccupiedCells)
            {
                int mask = 0;
                for (int i = 0; i < HexDirections.Count; i++)
                {
                    if (map.Groups.TryGetGroup(cell, (HexDirection)i, out ElementGroup group) && group.IsEnergized
                        && EdgeTypes.IsNeed(group.Type))
                    {
                        mask |= 1 << i;
                        marked++;
                    }
                }
                if (mask == 0)
                {
                    continue;
                }
                _stale.Remove(cell);
                if (_masks.TryGetValue(cell, out int shown) && shown == mask)
                {
                    continue;
                }
                Show(mapView, cell, mask);
            }
            foreach (HexCoord cell in _stale)
            {
                ViewObjects.Destroy(_objects[cell]);
                _objects.Remove(cell);
                _masks.Remove(cell);
                if (_cellMeshes.TryGetValue(cell, out Mesh owned))
                {
                    ViewObjects.Destroy(owned);
                    _cellMeshes.Remove(cell);
                }
            }
            MarkedEdges = marked;
        }

        private void Show(MapView mapView, HexCoord cell, int mask)
        {
            Mesh mesh;
            if (mapView.IsOrganic)
            {
                // Zikzak hücrenin kendi kenarlarını izler: mesh hücreye özeldir, maske değişince yenilenir.
                if (_cellMeshes.TryGetValue(cell, out Mesh old))
                {
                    ViewObjects.Destroy(old);
                }
                mesh = TileMeshBuilder.BuildEnergyMesh(mapView.Palette, mask, mapView.ShapeOf(cell));
                _cellMeshes[cell] = mesh;
            }
            else if (!_meshes.TryGetValue(mask, out mesh))
            {
                mesh = TileMeshBuilder.BuildEnergyMesh(mapView.Palette, mask);
                _meshes.Add(mask, mesh);
            }
            if (!_objects.TryGetValue(cell, out GameObject marker))
            {
                marker = new GameObject("Enerji " + cell);
                marker.transform.SetParent(transform, false);
                marker.AddComponent<MeshFilter>();
                var meshRenderer = marker.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = mapView.TileMaterial;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
                _objects.Add(cell, marker);
            }
            marker.GetComponent<MeshFilter>().sharedMesh = mesh;
            float size = mapView.HexSize;
            marker.transform.localPosition = mapView.CellToLocalPosition(cell);
            marker.transform.localScale = new Vector3(size, size, size);
            _masks[cell] = mask;
        }

        /// <summary>Nesneleri ve mesh'leri bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            foreach (GameObject marker in _objects.Values)
            {
                ViewObjects.Destroy(marker);
            }
            foreach (Mesh mesh in _meshes.Values)
            {
                ViewObjects.Destroy(mesh);
            }
            foreach (Mesh mesh in _cellMeshes.Values)
            {
                ViewObjects.Destroy(mesh);
            }
            _objects.Clear();
            _masks.Clear();
            _meshes.Clear();
            _cellMeshes.Clear();
            MarkedEdges = 0;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }
    }
}

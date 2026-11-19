using System.Collections.Generic;
using MarsRomantik.Core.Grid;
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
        private readonly Dictionary<CellCoord, GameObject> _objects = new Dictionary<CellCoord, GameObject>();
        private readonly Dictionary<CellCoord, int> _masks = new Dictionary<CellCoord, int>();
        private readonly Dictionary<int, Mesh> _meshes = new Dictionary<int, Mesh>();
        private readonly CellMeshCache _cellMeshes = new CellMeshCache(); // organik: hücreye özel
        private readonly HashSet<CellCoord> _stale = new HashSet<CellCoord>();
        private int _shapeVersion = int.MinValue;

        /// <summary>İşaretli (enerjili gruba ait) kenar sayısı.</summary>
        public int MarkedEdges { get; private set; }

        /// <summary>Hücredeki işaretin kenar maskesi (bit i = kenar i); işaret yoksa 0.</summary>
        public int MaskAt(CellCoord cell) => _masks.TryGetValue(cell, out int mask) ? mask : 0;

        /// <summary>Haritadaki enerjili grupların kenarlarını yeniden işaretler.</summary>
        public void Refresh(CellMap map)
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
            foreach (CellCoord cell in map.OccupiedCells)
            {
                int mask = 0;
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    if (map.Groups.TryGetGroup(cell, (CellEdge)i, out ElementGroup group) && group.IsEnergized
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
            foreach (CellCoord cell in _stale)
            {
                ViewObjects.Destroy(_objects[cell]);
                _objects.Remove(cell);
                _masks.Remove(cell);
                _cellMeshes.Release(cell);
            }
            MarkedEdges = marked;
        }

        private void Show(MapView mapView, CellCoord cell, int mask)
        {
            Mesh mesh;
            if (mapView.IsOrganic)
            {
                // Zikzak hücrenin kendi kenarlarını izler: mesh hücreye özeldir, maske değişince yenilenir.
                mesh = OverlayMeshBuilder.BuildEnergyMesh(mapView.Palette, mask, mapView.ShapeOf(cell));
                _cellMeshes.Set(cell, mesh); // eski mesh'i yok eder
            }
            else if (!_meshes.TryGetValue(mask, out mesh))
            {
                mesh = OverlayMeshBuilder.BuildEnergyMesh(mapView.Palette, mask);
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
            _cellMeshes.Clear();
            _objects.Clear();
            _masks.Clear();
            _meshes.Clear();
            MarkedEdges = 0;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }
    }
}

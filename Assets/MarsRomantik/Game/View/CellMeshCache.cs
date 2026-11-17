using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Hücreye özel (organik altıgen) mesh'lerin sahibi (gözden geçirme D6): her hücreye bir mesh; değiştirilen,
    /// bırakılan ya da budanan mesh yok edilir. Şekil ayarı (<see cref="MapView.ShapeVersion"/>) değişince
    /// <see cref="Sync"/> hepsini bırakır. MapView, EnergyView ve FrontierHighlightView aynı deseni bununla paylaşır.
    /// </summary>
    public sealed class CellMeshCache
    {
        private readonly Dictionary<HexCoord, Mesh> _meshes = new Dictionary<HexCoord, Mesh>();
        private readonly List<HexCoord> _scratch = new List<HexCoord>();
        private int _version = int.MinValue;

        /// <summary>Önbellekteki mesh sayısı.</summary>
        public int Count => _meshes.Count;

        /// <summary>Şekil sürümü değiştiyse bütün mesh'leri bırakır; değiştiyse true.</summary>
        public bool Sync(int version)
        {
            if (version == _version)
            {
                return false;
            }
            Clear();
            _version = version;
            return true;
        }

        public bool Contains(HexCoord cell) => _meshes.ContainsKey(cell);

        public bool TryGet(HexCoord cell, out Mesh mesh) => _meshes.TryGetValue(cell, out mesh) && mesh != null;

        /// <summary>Hücrenin mesh'ini koyar; öncekini (başkaysa) yok eder.</summary>
        public void Set(HexCoord cell, Mesh mesh)
        {
            if (_meshes.TryGetValue(cell, out Mesh old) && old != mesh)
            {
                ViewObjects.Destroy(old);
            }
            _meshes[cell] = mesh;
        }

        /// <summary>Hücrenin mesh'ini yok eder; yoksa false.</summary>
        public bool Release(HexCoord cell)
        {
            if (!_meshes.TryGetValue(cell, out Mesh mesh))
            {
                return false;
            }
            _meshes.Remove(cell);
            ViewObjects.Destroy(mesh);
            return true;
        }

        /// <summary>Verilen kümede olmayan hücrelerin mesh'lerini bırakır (önbellek haritayla büyümesin).</summary>
        public void PruneExcept(ICollection<HexCoord> keep)
        {
            _scratch.Clear();
            foreach (HexCoord cell in _meshes.Keys)
            {
                if (!keep.Contains(cell))
                {
                    _scratch.Add(cell);
                }
            }
            foreach (HexCoord cell in _scratch)
            {
                Release(cell);
            }
        }

        /// <summary>Bütün mesh'leri yok eder.</summary>
        public void Clear()
        {
            foreach (Mesh mesh in _meshes.Values)
            {
                ViewObjects.Destroy(mesh);
            }
            _meshes.Clear();
        }
    }
}
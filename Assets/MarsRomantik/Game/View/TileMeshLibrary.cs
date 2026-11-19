using System;
using System.Collections.Generic;
using MarsRomantik.Core.Tiles;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Karo mesh'lerinin önbelleği. Aynı kenar dizilişi ve aynı hücre yönelimi tek mesh'i paylaşır; anahtar karonun
    /// kimliği değil dizilişi (PackedKey) ve yönelimidir (Kahire beşgeninin dört yönelimi).
    /// </summary>
    public sealed class TileMeshLibrary : IDisposable
    {
        private readonly TilePalette _palette;
        private readonly Dictionary<int, Mesh> _meshes = new Dictionary<int, Mesh>();

        public TileMeshLibrary(TilePalette palette)
        {
            if (palette == null)
            {
                throw new ArgumentNullException(nameof(palette));
            }
            _palette = palette;
        }

        /// <summary>Önbellekteki mesh sayısı.</summary>
        public int Count => _meshes.Count;

        /// <summary>Karonun yönelim 0'daki mesh'i (deste önizlemesi).</summary>
        public Mesh Get(Tile tile) => Get(tile, 0);

        /// <summary>Karonun K yönelimli hücredeki mesh'i; ilk istekte üretilir. Mesh kütüphaneye aittir, çağıran yok etmez.</summary>
        public Mesh Get(Tile tile, int k)
        {
            int key = tile.PackedKey | (k << 15);
            if (!_meshes.TryGetValue(key, out Mesh mesh) || mesh == null)
            {
                mesh = TileMeshBuilder.BuildMesh(tile, _palette, CellShape.RegularFor(k));
                _meshes[key] = mesh;
            }
            return mesh;
        }

        /// <summary>Üretilen bütün mesh'leri yok eder.</summary>
        public void Dispose()
        {
            foreach (Mesh mesh in _meshes.Values)
            {
                ViewObjects.Destroy(mesh);
            }
            _meshes.Clear();
        }
    }

    /// <summary>Oyun ve editör modunda doğru yok etme çağrısını seçer.</summary>
    internal static class ViewObjects
    {
        public static void Destroy(UnityEngine.Object target)
        {
            if (target == null)
            {
                return;
            }
            if (Application.isPlaying)
            {
                UnityEngine.Object.Destroy(target);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(target);
            }
        }
    }
}

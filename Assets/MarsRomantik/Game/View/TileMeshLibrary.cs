using System;
using System.Collections.Generic;
using MarsRomantik.Core.Tiles;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Karo mesh'lerinin önbelleği. Aynı kenar dizilişi tek mesh'i paylaşır; anahtar karonun
    /// kimliği değil dizilişidir (PackedKey) ve iniş modülü ayrı tutulur.
    /// </summary>
    public sealed class TileMeshLibrary : IDisposable
    {
        private const int LandingFlag = 1 << 18;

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

        /// <summary>Karonun mesh'i; ilk istekte üretilir. Mesh kütüphaneye aittir, çağıran yok etmez.</summary>
        public Mesh Get(Tile tile, bool isLandingModule)
        {
            int key = tile.PackedKey | (isLandingModule ? LandingFlag : 0);
            if (!_meshes.TryGetValue(key, out Mesh mesh) || mesh == null)
            {
                mesh = TileMeshBuilder.BuildMesh(tile, isLandingModule, _palette);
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

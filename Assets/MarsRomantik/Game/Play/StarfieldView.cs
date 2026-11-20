using System;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Gezegenin çevresindeki yıldızlar (Ege, 2026-11-19: açılışta gezegen dönsün, efektli olsun). Gezegenin merkezinde,
    /// geniş bir kürenin üstüne serpilmiş seyrek, birer iki piksellik beyaz noktalar. Kamera gezegenin çevresinde döndükçe
    /// yıldızlar da kayar; dönüş hissini verir. Sabit tohumludur, bir kez üretilir. Yalnızca gösterir.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StarfieldView : MonoBehaviour
    {
        /// <summary>
        /// Yıldız sayısı. Ortografik kamera kürenin yalnızca ortadaki küçük bir penceresini görür; ekranda birkaç düzine
        /// yıldız kalsın diye küreye çok yıldız serpilir.
        /// </summary>
        public const int StarCount = 4000;

        /// <summary>Yıldız küresinin yarıçapı: kameranın arkasında kalanlar çizilmez, gezegenin arkasındakiler görünür.</summary>
        public const float Radius = 52f;

        private const int Seed = 20261119;

        private GameObject _object;
        private Mesh _mesh;

        /// <summary>Yıldızlar çiziliyor mu.</summary>
        public bool IsShowing => _object != null && _object.activeSelf;

        /// <summary>Yıldızları (yoksa) üretir ve gösterir.</summary>
        public void Show(Material material)
        {
            if (_object == null)
            {
                _mesh = BuildMesh();
                _object = new GameObject("Yıldızlar");
                _object.transform.SetParent(transform, false);
                _object.AddComponent<MeshFilter>().sharedMesh = _mesh;
                var meshRenderer = _object.AddComponent<MeshRenderer>();
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }
            _object.GetComponent<MeshRenderer>().sharedMaterial = material;
            _object.SetActive(true);
        }

        /// <summary>Yıldızların mesh'i: her yıldız gezegenin merkezine bakan küçük bir kare (kamera hep merkeze bakar).</summary>
        public static Mesh BuildMesh()
        {
            var random = new System.Random(Seed);
            var buffer = new MeshBuffer();
            for (int i = 0; i < StarCount; i++)
            {
                // Küre üzerinde düzgün dağılım.
                double z = random.NextDouble() * 2.0 - 1.0;
                double angle = random.NextDouble() * Math.PI * 2.0;
                double r = Math.Sqrt(1.0 - z * z);
                var direction = new Vector3((float)(r * Math.Cos(angle)), (float)z, (float)(r * Math.Sin(angle)));
                float distance = Radius * (0.92f + 0.08f * (float)random.NextDouble());
                float size = random.NextDouble() < 0.12 ? 0.11f : 0.06f; // birkaç iri nokta
                // Bauhaus (2026-11-20): kum zeminde soluk noktalar; yüzde 4'ü üç birincil renkten biri (oyunun imzası).
                double tint = random.NextDouble();
                InkSurface surface = tint < 0.013 ? InkSurface.CircleColor
                    : tint < 0.026 ? InkSurface.TriangleColor
                    : tint < 0.04 ? InkSurface.SquareColor
                    : InkSurface.Muted;
                AddStar(buffer, direction * distance, size * 0.5f, surface);
            }
            return buffer.ToMesh("Yıldızlar");
        }

        private static void AddStar(MeshBuffer buffer, Vector3 center, float half, InkSurface surface)
        {
            Vector3 normal = center.normalized;
            Vector3 u = Vector3.Cross(normal, Mathf.Abs(normal.y) < 0.9f ? Vector3.up : Vector3.right).normalized * half;
            Vector3 v = Vector3.Cross(normal, u).normalized * half;
            // Ön yüz merkeze (kameranın baktığı yere) dönük: içteki nokta gezegenin tersinde. İki üçgenlik eşkenar dörtgen
            // (45° dönük kare): yerel çözünürlükte bu boyda küçük bir nokta gibi okunur, test sözleşmesi (yıldız başına iki üçgen) aynı.
            Vector3 a = center - u, b = center + v, c = center + u, d = center - v;
            buffer.AddQuadOutward(a, b, c, d, surface, center * 2f);
        }
        /// <summary>Nesneyi ve mesh'i bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            ViewObjects.Destroy(_object);
            ViewObjects.Destroy(_mesh);
            _object = null;
            _mesh = null;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }
    }
}

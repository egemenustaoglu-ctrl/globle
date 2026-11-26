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
        private readonly GameObject[] _layers = new GameObject[2];
        private readonly Mesh[] _layerMeshes = new Mesh[2];

        // ---------- Süzülme (Ege, 2026-11-26: "arka plan uzayı hafif hareket etsin, uzayda süzülür gibi") ----------

        /// <summary>
        /// Yıldızların kendi hareketi: 0 yok, 1 tek katman yavaş kayma, 2 iki katman (derinlik) kayma, 3 iki katman yavaş
        /// salınım (yerinde süzülme), 4 kayma + salınım. Reduce motion ya da animasyon kapalıyken hep 0.
        /// Ege (2026-11-26): D, kayma + salınım.
        /// </summary>
        public static int DriftStyle = 4;

        public static readonly string[] DriftNames = { "Still (today)", "A  slow drift", "B  two layers drift", "C  gentle sway", "D  drift + sway" };

        private static readonly Vector3 DriftAxis = new Vector3(0.25f, 1f, 0.15f).normalized;

        /// <summary>Katmanın (0 uzak, 1 yakın) <paramref name="time"/> anındaki dönüşü.</summary>
        public static Quaternion LayerRotation(int style, int layer, float time)
        {
            float drift = 0f, swayX = 0f, swayZ = 0f;
            switch (style)
            {
                case 1:
                    drift = 0.3f * time;
                    break;
                case 2:
                    drift = (layer == 0 ? 0.18f : 0.45f) * time;
                    break;
                case 3:
                case 4:
                    float amount = layer == 0 ? 1.2f : 2.4f;
                    swayX = amount * Mathf.Sin(time * 2f * Mathf.PI / (layer == 0 ? 17f : 13f));
                    swayZ = amount * 0.7f * Mathf.Sin(time * 2f * Mathf.PI / (layer == 0 ? 23f : 19f) + 1.3f);
                    if (style == 4)
                    {
                        drift = (layer == 0 ? 0.12f : 0.3f) * time;
                    }
                    break;
            }
            return Quaternion.AngleAxis(drift, DriftAxis) * Quaternion.Euler(swayX, 0f, swayZ);
        }

        /// <summary>Katmanları verilen ana göre yerleştirir (oyun Update'te çağırır; QA videoları doğrudan).</summary>
        public void ApplyDrift(int style, float time)
        {
            for (int layer = 0; layer < _layers.Length; layer++)
            {
                if (_layers[layer] != null)
                {
                    _layers[layer].transform.localRotation = LayerRotation(style, layer, time);
                }
            }
        }

        private void Update()
        {
            if (!Application.isPlaying || _object == null)
            {
                return;
            }
            ApplyDrift(GameSettings.Current.AmbientMotion ? DriftStyle : 0, Time.unscaledTime);
        }

        /// <summary>Yıldızlar çiziliyor mu.</summary>
        public bool IsShowing => _object != null && _object.activeSelf;

        /// <summary>Yıldızları (yoksa) üretir ve gösterir.</summary>
        public void Show(Material material)
        {
            if (_object == null)
            {
                _object = new GameObject("Yıldızlar");
                _object.transform.SetParent(transform, false);
                for (int layer = 0; layer < _layers.Length; layer++)
                {
                    _layerMeshes[layer] = BuildMesh(layer);
                    _layers[layer] = new GameObject(layer == 0 ? "Uzak yıldızlar" : "Yakın yıldızlar");
                    _layers[layer].transform.SetParent(_object.transform, false);
                    _layers[layer].AddComponent<MeshFilter>().sharedMesh = _layerMeshes[layer];
                    var meshRenderer = _layers[layer].AddComponent<MeshRenderer>();
                    meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                    meshRenderer.receiveShadows = false;
                }
            }
            foreach (GameObject layer in _layers)
            {
                layer.GetComponent<MeshRenderer>().sharedMaterial = material;
            }
            _object.SetActive(true);
        }

        /// <summary>Bütün yıldızların mesh'i (iki katman birlikte).</summary>
        public static Mesh BuildMesh() => BuildMesh(-1);

        /// <summary>
        /// Yıldızların mesh'i: her yıldız gezegenin merkezine bakan küçük bir kare (kamera hep merkeze bakar).
        /// <paramref name="layer"/> 0 uzak (küçük soluk noktalar), 1 yakın (iri ve renkli noktalar), −1 hepsi.
        /// </summary>
        public static Mesh BuildMesh(int layer)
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
                int starLayer = size > 0.1f || surface != InkSurface.Muted ? 1 : 0;
                if (layer < 0 || layer == starLayer)
                {
                    AddStar(buffer, direction * distance, size * 0.5f, surface);
                }
            }
            return buffer.ToMesh(layer == 0 ? "Uzak yıldızlar" : layer == 1 ? "Yakın yıldızlar" : "Yıldızlar");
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
            for (int layer = 0; layer < _layers.Length; layer++)
            {
                ViewObjects.Destroy(_layerMeshes[layer]);
                _layerMeshes[layer] = null;
                _layers[layer] = null;
            }
            _object = null;
            _mesh = null;
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }
    }
}

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Oyun kamerasını bir hedefe çizdirir ve sonucu ekrana 16:9 oranında, ortalanmış olarak koyar.
    /// <para>
    /// Bauhaus görünümünden (Ege'nin kararı, 2026-11-20) beri hedef ekranın kendi çözünürlüğündedir ve 4× kenar
    /// yumuşatmalıdır: daireler yuvarlak, kenarlar düz okunur. 1-bit döneminde 640×360 çizilip keskin piksellerle
    /// büyütülüyordu. Arayüzün mantıksal boyutu (<see cref="Width"/> × <see cref="Height"/>, 640×360 birim) değişmedi:
    /// arayüz aynı birimlerle yerleşir, yalnızca daha keskin çizilir.
    /// </para>
    /// <para>
    /// Oyun durumuna dokunmaz. Girdi katmanı ekran pikselini kamera ışını için <see cref="TryScreenToTarget"/> ile hedef
    /// pikseline, arayüz için <see cref="TryScreenToLogical"/> ile mantıksal birime çevirir.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PixelDisplay : MonoBehaviour
    {
        /// <summary>Arayüzün mantıksal boyutu (16:9).</summary>
        public const int DefaultWidth = 640;
        public const int DefaultHeight = 360;

        /// <summary>Kenar yumuşatma örnek sayısı.</summary>
        public const int Msaa = 4;

        [SerializeField] private Camera sourceCamera;
        [Tooltip("Arayüzün mantıksal genişliği (birim).")]
        [SerializeField, Min(64)] private int width = DefaultWidth;
        [Tooltip("Arayüzün mantıksal yüksekliği (birim).")]
        [SerializeField, Min(36)] private int height = DefaultHeight;
        [Tooltip("Görüntünün çevresinde kalan boşluğun rengi.")]
        [SerializeField] private Color letterbox = BauhausPalette.Background;

        private RenderTexture _target;
        private GameObject _canvasObject;
        private GameObject _screenCameraObject;
        private Camera _screenCamera;
        private RawImage _image;
        private Rect _viewRect;
        private bool _snapped;
        private Vector3 _unsnappedPosition;

        /// <summary>Hedefe çizen oyun kamerası.</summary>
        public Camera SourceCamera => sourceCamera;

        /// <summary>Arayüzün mantıksal genişliği (birim).</summary>
        public int Width => width;

        /// <summary>Arayüzün mantıksal yüksekliği (birim).</summary>
        public int Height => height;

        /// <summary>Hedefin gerçek genişliği (piksel); etkin değilken mantıksal genişlik.</summary>
        public int RenderWidth => _target != null ? _target.width : width;

        /// <summary>Hedefin gerçek yüksekliği (piksel); etkin değilken mantıksal yükseklik.</summary>
        public int RenderHeight => _target != null ? _target.height : height;

        /// <summary>Görüntünün ekrandaki yeri (ekran pikseli, sol alt köşe 0).</summary>
        public Rect ViewRect => _viewRect;

        /// <summary>Hedef; etkin değilken null.</summary>
        public RenderTexture Target => _target;

        /// <summary>Ekran kenarının (görüntünün dışı) rengini değiştirir (gezegen zinciri temaları).</summary>
        public void SetLetterbox(Color color)
        {
            letterbox = color;
            if (_screenCamera != null)
            {
                _screenCamera.backgroundColor = color;
            }
        }

        /// <summary>Kaynak kamerayı ve mantıksal boyutu ayarlar (sahne kurulumu ve testler için).</summary>
        public void Configure(Camera camera, int newWidth, int newHeight)
        {
            sourceCamera = camera;
            width = Mathf.Max(64, newWidth);
            height = Mathf.Max(36, newHeight);
            letterbox = BauhausPalette.Background;
            if (Application.isPlaying && isActiveAndEnabled)
            {
                Release();
                Setup();
            }
        }

        /// <summary>
        /// Ekran gerçekten çalışıyor mu (kamera hedefe çiziyor). Çalışmıyorsa girdi katmanı doğrudan kamera pikselini
        /// kullanmalıdır.
        /// </summary>
        public bool IsActive => isActiveAndEnabled && _target != null;

        /// <summary>Ekran pikselini kamera (hedef) pikseline çevirir; imleç görüntünün dışındaysa false döner.</summary>
        public bool TryScreenToTarget(Vector2 screen, out Vector2 target)
        {
            return PixelMath.ScreenToTarget(_viewRect, RenderWidth, RenderHeight, screen, out target);
        }

        /// <summary>Ekran pikselini arayüzün mantıksal birimine (0..Width, 0..Height) çevirir; dışındaysa false.</summary>
        public bool TryScreenToLogical(Vector2 screen, out Vector2 logical)
        {
            return PixelMath.ScreenToTarget(_viewRect, width, height, screen, out logical);
        }

        private void OnEnable()
        {
            Setup();
            RenderPipelineManager.beginCameraRendering += OnBeginCamera;
            RenderPipelineManager.endCameraRendering += OnEndCamera;
            RenderPipelineManager.beginContextRendering += OnBeginFrame;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            RenderPipelineManager.endCameraRendering -= OnEndCamera;
            RenderPipelineManager.beginContextRendering -= OnBeginFrame;
            RestoreCamera();
            Release();
        }

        private void LateUpdate()
        {
            UpdateLayout();
        }

        private void Setup()
        {
            if (sourceCamera == null)
            {
                Debug.LogError("PixelDisplay'e kaynak kamera atanmamış; oyun doğrudan ekrana çizilecek.", this);
                return;
            }
            sourceCamera.allowHDR = false;
            sourceCamera.allowMSAA = true;

            // Ekranı zemin rengiyle temizleyen, hiçbir şey çizmeyen kamera; görüntü onun üstüne arayüzle konur.
            _screenCameraObject = new GameObject("Ekran kamerası");
            _screenCameraObject.transform.SetParent(transform, false);
            _screenCamera = _screenCameraObject.AddComponent<Camera>();
            _screenCamera.clearFlags = CameraClearFlags.SolidColor;
            _screenCamera.backgroundColor = letterbox;
            _screenCamera.cullingMask = 0;
            _screenCamera.depth = sourceCamera.depth + 10f;
            _screenCamera.orthographic = true;

            _canvasObject = new GameObject("Ekran tuvali");
            _canvasObject.transform.SetParent(transform, false);
            var canvas = _canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -100; // ileride gelecek oyun arayüzünün altında kalır
            canvas.pixelPerfect = true;

            var imageObject = new GameObject("Görüntü", typeof(RectTransform));
            imageObject.transform.SetParent(_canvasObject.transform, false);
            _image = imageObject.AddComponent<RawImage>();
            _image.raycastTarget = false;
            var rect = _image.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;

            UpdateLayout();
        }

        // Görüntünün yeri pencereye göre; hedef görüntüyle aynı piksel boyunda (pencere değişince yeniden kurulur).
        private void UpdateLayout()
        {
            _viewRect = PixelMath.FillRect(Screen.width, Screen.height, width, height);
            if (_image == null || sourceCamera == null)
            {
                return;
            }
            // En az Full HD (Ege, 2026-11-20): pencere küçükse hedef yine en az 1080 satır çizilir ve ekrana küçültülür
            // (süper örnekleme: küçük pencerede de kenarlar pürüzsüz). Büyük ekranda yerel çözünürlük.
            Vector2Int size = RenderSize(_viewRect.width, _viewRect.height, width, height);
            int renderWidth = size.x;
            int renderHeight = size.y;
            if (_target == null || _target.width != renderWidth || _target.height != renderHeight)
            {
                ReleaseTarget();
                _target = new RenderTexture(renderWidth, renderHeight, 24, RenderTextureFormat.ARGB32)
                {
                    name = "Ekran hedefi",
                    filterMode = FilterMode.Bilinear,
                    antiAliasing = Msaa,
                    useMipMap = false,
                };
                _target.Create();
                sourceCamera.targetTexture = _target;
                _image.texture = _target;
            }
            _image.rectTransform.anchoredPosition = _viewRect.position;
            _image.rectTransform.sizeDelta = _viewRect.size;
        }

        /// <summary>Çizimin en az yüksekliği (Full HD).</summary>
        public const int MinRenderHeight = 1080;

        /// <summary>
        /// Hedefin boyutu: görüntünün ekrandaki boyu, en az <see cref="MinRenderHeight"/> satır (oran korunur). Boyut
        /// geçersizse mantıksal boyutun Full HD karşılığı.
        /// </summary>
        public static Vector2Int RenderSize(float viewWidth, float viewHeight, int logicalWidth, int logicalHeight)
        {
            if (!(viewWidth > 0f) || !(viewHeight > 0f))
            {
                viewWidth = logicalWidth;
                viewHeight = logicalHeight;
            }
            float scale = Mathf.Max(1f, MinRenderHeight / viewHeight);
            return new Vector2Int(Mathf.Max(logicalWidth, Mathf.RoundToInt(viewWidth * scale)),
                Mathf.Max(logicalHeight, Mathf.RoundToInt(viewHeight * scale)));
        }

        private void ReleaseTarget()
        {
            if (_target == null)
            {
                return;
            }
            if (sourceCamera != null && sourceCamera.targetTexture == _target)
            {
                sourceCamera.targetTexture = null;
            }
            _target.Release();
            DestroyOwned(_target);
            _target = null;
        }

        private void Release()
        {
            ReleaseTarget();
            DestroyOwned(_canvasObject);
            DestroyOwned(_screenCameraObject);
            _canvasObject = null;
            _screenCameraObject = null;
            _screenCamera = null;
            _image = null;
            _viewRect = default;
        }

        private void OnBeginCamera(ScriptableRenderContext context, Camera camera)
        {
            if (camera != sourceCamera || !camera.orthographic)
            {
                return;
            }
            // Kamera hedefin piksel adımına oturur: yüksek çözünürlükte etkisi küçük, kayarken kenarlar titremez.
            Transform t = camera.transform;
            _unsnappedPosition = t.position;
            t.position = PixelMath.SnapToTexel(t.position, t.rotation,
                PixelMath.TexelWorldSize(camera.orthographicSize, RenderHeight));
            _snapped = true;
        }

        private void OnEndCamera(ScriptableRenderContext context, Camera camera)
        {
            if (camera == sourceCamera)
            {
                RestoreCamera();
            }
        }

        // Çizim arada kesilirse kamera yuvarlanmış konumda kalmasın: her karenin başında geri alınır.
        private void OnBeginFrame(ScriptableRenderContext context, System.Collections.Generic.List<Camera> cameras)
        {
            RestoreCamera();
        }

        private void RestoreCamera()
        {
            if (!_snapped || sourceCamera == null)
            {
                return;
            }
            sourceCamera.transform.position = _unsnappedPosition;
            _snapped = false;
        }

        private static void DestroyOwned(Object target)
        {
            if (target == null)
            {
                return;
            }
            if (Application.isPlaying)
            {
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target);
            }
        }
    }
}

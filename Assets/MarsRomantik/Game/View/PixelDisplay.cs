using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Oyun kamerasını düşük çözünürlüklü bir hedefe çizdirir ve sonucu ekrana keskin piksellerle, tam sayı
    /// katıyla büyütür (Backlog M0-7; Minit ve Return of the Obra Dinn'deki 1-bit görünüm). Kamera her
    /// çizimden önce piksel adımına oturtulur; çizimden sonra eski konumuna döner, böylece kamera
    /// denetçisinin tuttuğu konum bozulmaz.
    /// <para>
    /// Oyun durumuna dokunmaz. Girdi katmanı ekran pikselini <see cref="TryScreenToTarget"/> ile kamera
    /// pikseline çevirir.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PixelDisplay : MonoBehaviour
    {
        /// <summary>Varsayılan düşük çözünürlük (16:9). 1080p'de tam 3 kat büyür.</summary>
        public const int DefaultWidth = 640;
        public const int DefaultHeight = 360;

        [SerializeField] private Camera sourceCamera;
        [Tooltip("Düşük çözünürlüklü görüntünün genişliği.")]
        [SerializeField, Min(64)] private int width = DefaultWidth;
        [Tooltip("Düşük çözünürlüklü görüntünün yüksekliği.")]
        [SerializeField, Min(36)] private int height = DefaultHeight;
        [Tooltip("Görüntünün çevresinde kalan boşluğun rengi.")]
        [SerializeField] private Color letterbox = Color.black;

        private RenderTexture _target;
        private RenderTexture _upscaled;
        private CommandBuffer _upscaleCommands;
        private GameObject _canvasObject;
        private GameObject _screenCameraObject;
        private RawImage _image;
        private Rect _viewRect;
        private bool _snapped;
        private Vector3 _unsnappedPosition;

        /// <summary>Düşük çözünürlüklü hedefe çizen oyun kamerası.</summary>
        public Camera SourceCamera => sourceCamera;

        public int Width => width;
        public int Height => height;

        /// <summary>Görüntünün ekrandaki yeri (ekran pikseli, sol alt köşe 0).</summary>
        public Rect ViewRect => _viewRect;

        /// <summary>Düşük çözünürlüklü hedef; etkin değilken null.</summary>
        public RenderTexture Target => _target;

        /// <summary>Kaynak kamerayı ve çözünürlüğü ayarlar (sahne kurulumu ve testler için).</summary>
        public void Configure(Camera camera, int newWidth, int newHeight)
        {
            sourceCamera = camera;
            width = Mathf.Max(64, newWidth);
            height = Mathf.Max(36, newHeight);
            if (Application.isPlaying && isActiveAndEnabled)
            {
                Release();
                Setup();
            }
        }

        /// <summary>
        /// Piksel ekran gerçekten çalışıyor mu (kamera düşük çözünürlüklü hedefe çiziyor). Çalışmıyorsa girdi
        /// katmanı doğrudan kamera pikselini kullanmalıdır.
        /// </summary>
        public bool IsActive => isActiveAndEnabled && _target != null;

        /// <summary>Ekran pikselini kamera pikseline çevirir; imleç görüntünün dışındaysa false döner.</summary>
        public bool TryScreenToTarget(Vector2 screen, out Vector2 target)
        {
            return PixelMath.ScreenToTarget(_viewRect, width, height, screen, out target);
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
                Debug.LogError("PixelDisplay'e kaynak kamera atanmamış; oyun tam çözünürlükte çizilecek.", this);
                return;
            }

            _target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
            {
                name = "Piksel ekran",
                filterMode = FilterMode.Point,
                antiAliasing = 1,
                useMipMap = false,
            };
            _target.Create();
            sourceCamera.targetTexture = _target;
            sourceCamera.allowHDR = false;
            sourceCamera.allowMSAA = false;

            // Ekranı temizleyen, hiçbir şey çizmeyen kamera; görüntü onun üstüne arayüzle konur.
            _screenCameraObject = new GameObject("Ekran kamerası");
            _screenCameraObject.transform.SetParent(transform, false);
            var screenCamera = _screenCameraObject.AddComponent<Camera>();
            screenCamera.clearFlags = CameraClearFlags.SolidColor;
            screenCamera.backgroundColor = letterbox;
            screenCamera.cullingMask = 0;
            screenCamera.depth = sourceCamera.depth + 10f;
            screenCamera.orthographic = true;

            _canvasObject = new GameObject("Piksel ekran tuvali");
            _canvasObject.transform.SetParent(transform, false);
            var canvas = _canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -100; // ileride gelecek oyun arayüzünün altında kalır
            canvas.pixelPerfect = true;

            var imageObject = new GameObject("Görüntü", typeof(RectTransform));
            imageObject.transform.SetParent(_canvasObject.transform, false);
            _image = imageObject.AddComponent<RawImage>();
            _image.texture = _target;
            _image.raycastTarget = false;
            var rect = _image.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;

            UpdateLayout();
        }

        private void UpdateLayout()
        {
            _viewRect = PixelMath.FitRect(Screen.width, Screen.height, width, height);
            if (_image != null)
            {
                _image.rectTransform.anchoredPosition = _viewRect.position;
                _image.rectTransform.sizeDelta = _viewRect.size;
                UpdateUpscale(PixelMath.UpscaleFactor(PixelMath.FitScale(Screen.width, Screen.height, width, height)));
            }
        }

        /// <summary>Ara büyütmenin katı (0: yok, görüntü doğrudan tam sayı katla gösterilir).</summary>
        public int Upscale => _upscaled != null ? _upscaled.width / width : 0;

        // Kesirli ölçek (ör. itch.io'nun 960x540 penceresi, 1,5 kat): görüntü önce tam sayı katla keskin büyütülür, sonra
        // ekrana yumuşak süzgeçle küçültülür. Böylece pikseller eşit kalır, kenarlar yalnızca hafifçe yumuşar.
        private void UpdateUpscale(int factor)
        {
            if (_target == null)
            {
                return;
            }
            if (factor <= 0)
            {
                if (_upscaled != null)
                {
                    _image.texture = _target;
                    _upscaled.Release();
                    DestroyOwned(_upscaled);
                    _upscaled = null;
                }
                return;
            }
            if (_upscaled != null && _upscaled.width == width * factor && _upscaled.height == height * factor)
            {
                return;
            }
            if (_upscaled != null)
            {
                _upscaled.Release();
                DestroyOwned(_upscaled);
            }
            _upscaled = new RenderTexture(width * factor, height * factor, 0, RenderTextureFormat.ARGB32)
            {
                name = "Piksel ekran (büyütülmüş)",
                filterMode = FilterMode.Bilinear,
                antiAliasing = 1,
                useMipMap = false,
            };
            _upscaled.Create();
            _image.texture = _upscaled;
        }

        private void Release()
        {
            if (sourceCamera != null && sourceCamera.targetTexture == _target)
            {
                sourceCamera.targetTexture = null;
            }
            DestroyOwned(_canvasObject);
            DestroyOwned(_screenCameraObject);
            _canvasObject = null;
            _screenCameraObject = null;
            _image = null;
            _viewRect = default;
            if (_upscaled != null)
            {
                _upscaled.Release();
                DestroyOwned(_upscaled);
                _upscaled = null;
            }
            _upscaleCommands?.Release();
            _upscaleCommands = null;
            if (_target != null)
            {
                _target.Release();
                DestroyOwned(_target);
                _target = null;
            }
        }

        private void OnBeginCamera(ScriptableRenderContext context, Camera camera)
        {
            if (camera != sourceCamera || !camera.orthographic)
            {
                return;
            }
            Transform t = camera.transform;
            _unsnappedPosition = t.position;
            t.position = PixelMath.SnapToTexel(t.position, t.rotation,
                PixelMath.TexelWorldSize(camera.orthographicSize, height));
            _snapped = true;
        }

        private void OnEndCamera(ScriptableRenderContext context, Camera camera)
        {
            if (camera == sourceCamera)
            {
                RestoreCamera();
                if (_upscaled != null && _target != null)
                {
                    // Düşük çözünürlüklü görüntü (nokta süzgeci) tam sayı katla büyütülmüş hedefe kopyalanır.
                    if (_upscaleCommands == null)
                    {
                        _upscaleCommands = new CommandBuffer { name = "Piksel ekran büyütme" };
                    }
                    _upscaleCommands.Clear();
                    _upscaleCommands.Blit(_target, _upscaled);
                    context.ExecuteCommandBuffer(_upscaleCommands);
                    context.Submit();
                }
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

using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MarsRomantik.Game.Play
{
    /// <summary>Kamera hesapları; girdi ve sahneden bağımsız olduğu için test edilebilir.</summary>
    public static class CameraMath
    {
        /// <summary>
        /// Yakınlaştırma sonrası ortografik boyut. Pozitif çentik yakınlaştırır (boyut küçülür);
        /// sonuç her zaman [min, max] aralığındadır.
        /// </summary>
        public static float Zoom(float size, float notches, float stepFraction, float min, float max)
        {
            float start = Mathf.Clamp(size, min, max);
            float result = start * Mathf.Pow(1f - Mathf.Clamp(stepFraction, 0.01f, 0.9f), notches);
            if (float.IsNaN(result))
            {
                return start;
            }
            return Mathf.Clamp(result, min, max);
        }

        /// <summary>Ekrandaki bir piksel kaymasının zemin düzlemindeki (X, Z) karşılığı.</summary>
        public static Vector2 ScreenDeltaToGround(Vector2 pixels, float orthographicSize, float screenHeight, float pitchDegrees)
        {
            if (screenHeight <= 0f)
            {
                return Vector2.zero;
            }
            float unitsPerPixel = 2f * orthographicSize / screenHeight;
            float sin = Mathf.Max(0.1f, Mathf.Sin(pitchDegrees * Mathf.Deg2Rad));
            return new Vector2(pixels.x * unitsPerPixel, pixels.y * unitsPerPixel / sin);
        }
    }

    /// <summary>
    /// Kamerayı kaydırır ve yakınlaştırır (Backlog M0-6). Kaydırma: W A S D ya da ok tuşları ve orta
    /// fare tuşuyla sürükleme. Yakınlaştırma: fare tekerleği, sınırlı. Home tuşu başlangıç görünümüne
    /// döndürür. Oyun durumuna dokunmaz.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [DisallowMultipleComponent]
    public sealed class CameraController : MonoBehaviour
    {
        [Tooltip("En yakın görünüm (ortografik boyut).")]
        [SerializeField, Min(0.5f)] private float minSize = DefaultMinSize;
        [Tooltip("En uzak görünüm (ortografik boyut). 1-bit ekranda sembollerin okunduğu sınır.")]
        [SerializeField, Min(0.5f)] private float maxSize = DefaultMaxSize;
        [Tooltip("Tekerleğin bir çentiğinde boyutun küçülme oranı.")]
        [SerializeField, Range(0.02f, 0.5f)] private float zoomStep = 0.12f;
        [Tooltip("Tuşlarla kaydırma hızı: saniyede kaç ekran yüksekliği.")]
        [SerializeField, Min(0.1f)] private float keyPanSpeed = 0.5f;
        [Tooltip("Kamera düşük çözünürlüklü piksel ekrana çiziyorsa o ekran; sürükleme ekran boyuna göre ölçülür.")]
        [SerializeField] private PixelDisplay display;

        /// <summary>Varsayılan en yakın görünüm.</summary>
        public const float DefaultMinSize = 2.5f;

        /// <summary>
        /// Varsayılan en uzak görünüm. 360 piksellik 1-bit ekranda bu boyutta bir sembolün kısa kenarı (eğik bakışla) en az 8 piksel
        /// kalır; daha uzakta semboller ve desenler seçilemez (Backlog M0-7).
        /// </summary>
        public const float DefaultMaxSize = 4.5f;

        private const float MaxFrameSeconds = 0.1f;
        private const float MaxNotchesPerFrame = 3f;

        private Camera _camera;
        private bool _hasHome;
        private Vector3 _homePosition;
        private float _homeSize;

        public float MinSize => minSize;
        public float MaxSize => Mathf.Max(minSize, maxSize);

        private Camera TargetCamera
        {
            get
            {
                if (_camera == null)
                {
                    _camera = GetComponent<Camera>();
                }
                return _camera;
            }
        }

        private void Start()
        {
            RememberHome();
        }

        /// <summary>Kameranın çizdiği piksel ekranı ayarlar (sahne kurulumu için).</summary>
        public void SetDisplay(PixelDisplay newDisplay)
        {
            display = newDisplay;
        }

        /// <summary>Şimdiki konumu ve yakınlığı başlangıç görünümü olarak kaydeder.</summary>
        public void RememberHome()
        {
            _homePosition = transform.position;
            _homeSize = TargetCamera.orthographicSize;
            _hasHome = true;
        }

        /// <summary>Kamerayı başlangıç görünümüne döndürür (Home tuşu); harita kaybolursa geri getirir.</summary>
        public void ResetView()
        {
            if (!_hasHome)
            {
                return;
            }
            transform.position = _homePosition;
            TargetCamera.orthographicSize = _homeSize;
        }

        /// <summary>
        /// Tekerlek değerini çentiğe çevirir. Input System tekerleği çentik başına 1 olarak verir
        /// (Unity 6000.3, Input System 1.20'de ölçüldü); bir karede en çok üç çentik sayılır.
        /// </summary>
        public static float ScrollToNotches(float scroll)
        {
            if (float.IsNaN(scroll))
            {
                return 0f;
            }
            return Mathf.Clamp(scroll, -MaxNotchesPerFrame, MaxNotchesPerFrame);
        }

        /// <summary>True döndürürse kamera girdisi yok sayılır (menü açıkken; arayüz ayarlar).</summary>
        public System.Func<bool> InputBlocked { get; set; }

        private void Update()
        {
            if (InputBlocked != null && InputBlocked())
            {
                return;
            }
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.homeKey.wasPressedThisFrame)
                {
                    ResetView();
                }

                Vector2 direction = Vector2.zero;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.y -= 1f;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.y += 1f;
                if (direction != Vector2.zero)
                {
                    float seconds = Mathf.Min(Time.unscaledDeltaTime, MaxFrameSeconds);
                    float distance = keyPanSpeed * 2f * TargetCamera.orthographicSize * seconds;
                    Pan(direction.normalized * distance);
                }
            }

            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            if (mouse.middleButton.isPressed)
            {
                // Fare kayması ekran pikselidir; kamera piksel ekrana çiziyorsa görüntünün ekrandaki boyu kullanılır.
                float viewHeight = display != null && display.IsActive ? display.ViewRect.height : TargetCamera.pixelHeight;
                Vector2 ground = CameraMath.ScreenDeltaToGround(mouse.delta.ReadValue(),
                    TargetCamera.orthographicSize, viewHeight, transform.eulerAngles.x);
                Pan(-ground); // zemin imleçle birlikte sürüklenir
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.001f)
            {
                ZoomBy(ScrollToNotches(scroll));
            }
        }

        /// <summary>Kamerayı zemin düzleminde (X, Z) kaydırır; yüksekliği ve açısı değişmez.</summary>
        public void Pan(Vector2 groundDelta)
        {
            transform.position += new Vector3(groundDelta.x, 0f, groundDelta.y);
        }

        /// <summary>Çentik kadar yakınlaştırır (pozitif) ya da uzaklaştırır (negatif); sınırlıdır.</summary>
        public void ZoomBy(float notches)
        {
            Camera target = TargetCamera;
            target.orthographicSize = CameraMath.Zoom(target.orthographicSize, notches, zoomStep, MinSize, MaxSize);
        }
    }
}

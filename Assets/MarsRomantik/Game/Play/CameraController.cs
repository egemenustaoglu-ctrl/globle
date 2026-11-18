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

        /// <summary>
        /// İmlece doğru yakınlaştırma (UX turu): ortografik kamerada imlecin altındaki zemin noktasının merkezden farkı
        /// boyutla doğrusal ölçeklenir. Boyut s0'dan s1'e değişirken o noktanın yerinde kalması için kameranın zeminde
        /// kayması gereken miktar: fark · (1 − s1/s0).
        /// </summary>
        public static Vector2 ZoomAnchorShift(Vector2 cursorFromCenter, float fromSize, float toSize)
        {
            if (!(fromSize > 0f) || float.IsNaN(toSize))
            {
                return Vector2.zero;
            }
            return cursorFromCenter * (1f - toSize / fromSize);
        }

        /// <summary>
        /// Zeminde (X, Z) [min, max] dikdörtgenini görüntüye sığdıran ortografik boyut (UX turu, Home). Eğik bakışta
        /// ekranın dikeyi zeminde 2·boyut/sin(eğim) derinliği kapsar. Sonuç en az <paramref name="floor"/> (küçük
        /// haritada başlangıç yakınlığı korunur) ve [minSize, maxSize] aralığındadır.
        /// </summary>
        public static float FrameSize(Vector2 min, Vector2 max, float aspect, float pitchDegrees, float floor,
            float minSize, float maxSize)
        {
            float halfX = Mathf.Abs(max.x - min.x) * 0.5f;
            float halfZ = Mathf.Abs(max.y - min.y) * 0.5f;
            float sin = Mathf.Max(0.1f, Mathf.Sin(pitchDegrees * Mathf.Deg2Rad));
            float need = Mathf.Max(halfX / Mathf.Max(0.1f, aspect), halfZ * sin);
            if (float.IsNaN(need))
            {
                need = floor;
            }
            return Mathf.Clamp(Mathf.Max(need, floor), minSize, maxSize);
        }
    }

    /// <summary>Haritanın zemindeki (X, Z) kapladığı dikdörtgen; harita yoksa false.</summary>
    public delegate bool MapFrameSource(out Vector2 min, out Vector2 max);

    /// <summary>
    /// Kamerayı kaydırır ve yakınlaştırır (Backlog M0-6). Kaydırma: W A S D ya da ok tuşları ve orta
    /// fare tuşuyla sürükleme. Yakınlaştırma: fare tekerleği, sınırlı, imlece doğru ve yumuşak (UX turu; Shift + tekerlek eldeki karoyu döndürür). Home tuşu başlangıç görünümüne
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

        // UX turu: tekerlek hedef boyutu değiştirir, kamera ona yumuşakça yaklaşır; imlecin altındaki nokta yerinde kalır.
        // Home başlangıç görünümüne kısa bir geçişle döner. Kaydırma ve tekerlek geçişi keser.
        private const float ZoomSharpness = 18f;
        private const float HomeSeconds = 0.3f;
        private bool _zooming;
        private float _targetSize;
        private bool _flying;
        private float _flyStart;
        private Vector3 _flyFromPosition;
        private float _flyFromSize;
        private Vector3 _flyToPosition;
        private float _flyToSize;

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
            _flying = false;
            _zooming = false;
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

        /// <summary>
        /// Haritanın kapladığı alan (yerleştirme denetleyicisi ayarlar). Varsa Home bütün haritayı çerçeveler; yoksa
        /// başlangıç görünümüne döner.
        /// </summary>
        public MapFrameSource MapFrame { get; set; }

        /// <summary>True döndürürse kamera girdisi yok sayılır (menü açıkken; arayüz ayarlar).</summary>
        public System.Func<bool> InputBlocked { get; set; }

        private void Update()
        {
            if (InputBlocked != null && InputBlocked())
            {
                return;
            }
            Keyboard keyboard = Keyboard.current;
            float seconds = Mathf.Min(Time.unscaledDeltaTime, MaxFrameSeconds);
            if (keyboard != null)
            {
                if (keyboard.homeKey.wasPressedThisFrame)
                {
                    FlyHome();
                }

                Vector2 direction = Vector2.zero;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.y -= 1f;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.y += 1f;
                if (direction != Vector2.zero)
                {
                    _flying = false;
                    float distance = keyPanSpeed * 2f * TargetCamera.orthographicSize * seconds;
                    Pan(direction.normalized * distance);
                }
            }
            UpdateFlight();

            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            if (mouse.middleButton.isPressed)
            {
                _flying = false;
                // Fare kayması ekran pikselidir; kamera piksel ekrana çiziyorsa görüntünün ekrandaki boyu kullanılır.
                float viewHeight = display != null && display.IsActive ? display.ViewRect.height : TargetCamera.pixelHeight;
                Vector2 ground = CameraMath.ScreenDeltaToGround(mouse.delta.ReadValue(),
                    TargetCamera.orthographicSize, viewHeight, transform.eulerAngles.x);
                Pan(-ground); // zemin imleçle birlikte sürüklenir
            }

            // Shift basılıyken tekerlek eldeki karoyu döndürür (RotationInput), yakınlaştırmaz.
            bool shift = keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);
            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.001f && RotationInput.WheelZooms(shift, GameSettings.Current.WheelRotates))
            {
                _flying = false;
                float from = _zooming ? _targetSize : TargetCamera.orthographicSize;
                _targetSize = CameraMath.Zoom(from, ScrollToNotches(scroll), zoomStep, MinSize, MaxSize);
                _zooming = true;
            }
            if (_zooming)
            {
                float size = TargetCamera.orthographicSize;
                float next = GameSettings.Current.Animations
                    ? ViewEasing.Approach(size, _targetSize, ZoomSharpness, seconds, 0.002f)
                    : _targetSize; // Ayarlar → Animasyonlar kapalı: anında
                ZoomAround(mouse.position.ReadValue(), next);
                _zooming = next != _targetSize;
            }
        }

        /// <summary>
        /// Boyutu verilen değere getirir; ekran noktasının (piksel) altındaki zemin noktası yerinde kalır. Nokta görüntünün
        /// dışındaysa merkeze göre yakınlaştırır.
        /// </summary>
        public void ZoomAround(Vector2 screen, float newSize)
        {
            Camera target = TargetCamera;
            float size = target.orthographicSize;
            newSize = Mathf.Clamp(newSize, MinSize, MaxSize);
            Vector2 offset = Vector2.zero;
            if (TryGroundOffsetFromCenter(screen, out Vector2 fromCenter))
            {
                offset = CameraMath.ZoomAnchorShift(fromCenter, size, newSize);
            }
            target.orthographicSize = newSize;
            Pan(offset);
        }

        // İmlecin altındaki zemin (y = 0) noktasının, görüntü merkezinin altındaki noktaya göre farkı (X, Z).
        private bool TryGroundOffsetFromCenter(Vector2 screen, out Vector2 offset)
        {
            offset = Vector2.zero;
            Camera target = TargetCamera;
            Vector2 pixel = screen;
            if (display != null && display.IsActive && !display.TryScreenToTarget(screen, out pixel))
            {
                return false;
            }
            if (!target.pixelRect.Contains(pixel)
                || !TryGround(target.ScreenPointToRay(pixel), out Vector3 under)
                || !TryGround(target.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), out Vector3 center))
            {
                return false;
            }
            offset = new Vector2(under.x - center.x, under.z - center.z);
            return true;
        }

        private static bool TryGround(Ray ray, out Vector3 point)
        {
            point = default;
            if (Mathf.Abs(ray.direction.y) < 1e-4f)
            {
                return false;
            }
            float distance = -ray.origin.y / ray.direction.y;
            if (distance <= 0f)
            {
                return false;
            }
            point = ray.origin + ray.direction * distance;
            return true;
        }

        /// <summary>
        /// Home: harita biliniyorsa bütün haritayı ortalayıp sığdırır (en az başlangıç yakınlığında, en uzak sınırda
        /// büyük harita ortalanır), bilinmiyorsa başlangıç görünümüne döner. Oyun çalışırken kısa, yavaşlayarak biten
        /// bir geçişle; editörde anında.
        /// </summary>
        public void FlyHome()
        {
            if (!_hasHome)
            {
                return;
            }
            Vector3 position = _homePosition;
            float size = _homeSize;
            if (MapFrame != null && MapFrame(out Vector2 min, out Vector2 max)
                && TryGround(TargetCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), out Vector3 center))
            {
                Vector2 middle = (min + max) * 0.5f;
                position = transform.position + new Vector3(middle.x - center.x, 0f, middle.y - center.z);
                size = CameraMath.FrameSize(min, max, TargetCamera.aspect, transform.eulerAngles.x, _homeSize, MinSize, MaxSize);
            }
            _zooming = false;
            if (!Application.isPlaying || !GameSettings.Current.Animations)
            {
                _flying = false;
                transform.position = position;
                TargetCamera.orthographicSize = size;
                return;
            }
            _flying = true;
            _flySeconds = HomeSeconds;
            _flyStart = Time.unscaledTime;
            _flyFromPosition = transform.position;
            _flyFromSize = TargetCamera.orthographicSize;
            _flyToPosition = position;
            _flyToSize = size;
        }

        private void UpdateFlight()
        {
            if (!_flying)
            {
                return;
            }
            float done = 1f - ViewEasing.Remaining(Time.unscaledTime - _flyStart, _flySeconds);
            transform.position = Vector3.Lerp(_flyFromPosition, _flyToPosition, done);
            TargetCamera.orthographicSize = Mathf.Lerp(_flyFromSize, _flyToSize, done);
            _flying = done < 1f;
        }

        /// <summary>Oyun başı süzülüşünün süresi (saniye).</summary>
        public const float IntroSeconds = 1.1f;

        private float _flySeconds = HomeSeconds;

        /// <summary>
        /// Oyun başı (Ege, 2026-11-18): kamera başlangıç görünümünün çok uzağından ve biraz kuzeyinden yavaşlayarak süzülür.
        /// Animasyonlar kapalıysa ya da başlangıç görünümü yoksa bir şey yapmaz. Süreyi döndürür.
        /// </summary>
        public float PlayIntro()
        {
            if (!_hasHome || !Application.isPlaying || !GameSettings.Current.Animations)
            {
                return 0f;
            }
            _zooming = false;
            _flying = true;
            _flySeconds = IntroSeconds;
            _flyStart = Time.unscaledTime;
            _flyToPosition = _homePosition;
            _flyToSize = _homeSize;
            _flyFromSize = Mathf.Min(MaxSize, _homeSize * 2.6f);
            _flyFromPosition = _homePosition + new Vector3(0f, 0f, 2.5f * _homeSize);
            transform.position = _flyFromPosition;
            TargetCamera.orthographicSize = _flyFromSize;
            return IntroSeconds;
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
            _zooming = false;
            target.orthographicSize = CameraMath.Zoom(target.orthographicSize, notches, zoomStep, MinSize, MaxSize);
        }
    }
}

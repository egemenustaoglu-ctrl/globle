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

        /// <summary>
        /// Ekrandaki bir piksel kaymasının gezegen yüzeyindeki (ekranın sağı, ekranın yukarısı) karşılığı, dünya biriminde.
        /// Ortografik kamerada yüzeyin kameraya bakan noktası için.
        /// </summary>
        public static Vector2 ScreenDeltaToSurface(Vector2 pixels, float orthographicSize, float screenHeight)
        {
            if (screenHeight <= 0f)
            {
                return Vector2.zero;
            }
            float unitsPerPixel = 2f * orthographicSize / screenHeight;
            return pixels * unitsPerPixel;
        }

        /// <summary>Gezegenin tamamını gösteren ortografik boyut: yarıçap ve küçük bir pay.</summary>
        public static float PlanetFrameSize(float radius, float aspect)
        {
            float need = radius * 1.12f;
            return aspect < 1f ? need / Mathf.Max(0.1f, aspect) : need;
        }

        /// <summary>
        /// Yörünge açılarından kameranın yönü: <paramref name="yaw"/> dünya Y çevresinde, <paramref name="pitch"/> aşağı bakış
        /// (derece). Kamera gezegenin merkezine bakar.
        /// </summary>
        public static Quaternion OrbitRotation(float yaw, float pitch)
        {
            return Quaternion.Euler(pitch, yaw, 0f);
        }

        /// <summary>
        /// Oyun başı süzülüşünün <paramref name="u"/> (0..1) anındaki pozu (yaw, pitch, boyut). Önce
        /// <see cref="CameraController.IntroHoldSeconds"/> boyunca bütün gezegen yerinde durur, sonra yumuşak başlayıp
        /// yumuşak biten bir yakınlaşma gelir; yakınlık logaritmik değişir. Dönme yoktur (Ege, 2026-11-24 ve 2026-12-09).
        /// </summary>
        public static Vector3 IntroPose(float u, Vector3 from, Vector3 to)
        {
            u = Mathf.Clamp01(float.IsNaN(u) ? 1f : u);
            if (u >= 1f)
            {
                return to;
            }
            // 2026-12-09: önce bütün gezegen bekler (hold), sonra yakınlaşma.
            const float hold = CameraController.IntroHoldSeconds / CameraController.IntroSeconds;
            u = Mathf.Clamp01((u - hold) / (1f - hold));
            float glide = u * u * u * (u * (u * 6f - 15f) + 10f); // smootherstep: yumuşak kalkış, yumuşak iniş
            float drift = glide;
            float size = Mathf.Exp(Mathf.Lerp(Mathf.Log(Mathf.Max(from.z, 1e-3f)), Mathf.Log(Mathf.Max(to.z, 1e-3f)), glide));
            if (u >= 1f)
            {
                size = to.z;
            }
            return new Vector3(Mathf.Lerp(from.x, to.x, drift), Mathf.Lerp(from.y, to.y, drift), u <= 0f ? from.z : size);
        }

        /// <summary>Eğik kameranın görüş açısı (derece).</summary>
        public const float TiltedFieldOfView = 35f;

        /// <summary>Yakın oyun görünümünde kameranın yüzeye eğimi (derece; 0 tepeden).</summary>
        public const float MaxTiltDegrees = 35f;

        /// <summary>Kamera yıldız küresinin (yarıçap 52) içinde kalsın: merkeze en çok bu kadar uzak.</summary>
        public const float MaxCameraDistance = 48f;

        /// <summary>
        /// Eğik perspektif kamera pozu (Ege, 2026-12-08: "isometrik bir 3d yapı deneyelim"). Yakın oyun görünümünde kamera
        /// yüzeye <see cref="MaxTiltDegrees"/> eğik bakar, ufuk ekranın üstünde görünür; uzaklaştıkça eğim ve odak yumuşakça
        /// sıfıra iner, bütün gezegen görünümü tepeden (ortadaki) kalır. <paramref name="size"/> ortografik boyutla aynı
        /// anlamdadır: odak noktasında görünen yarı yükseklik. Görüş açısını döndürür.
        /// </summary>
        public static float TiltedPose(Quaternion orbit, float size, float radius, float aspect, float closeSize,
            out Vector3 position, out Quaternion rotation, float nearOverride = -1f)
        {
            float near = nearOverride >= 0f ? Mathf.Clamp01(nearOverride) : Nearness(size, radius, aspect, closeSize);
            float tilt = MaxTiltDegrees * near;
            Vector3 forward = orbit * Vector3.forward;
            Vector3 focus = -forward * (radius * near); // yakında yüzey, uzakta gezegenin merkezi
            rotation = Quaternion.AngleAxis(-tilt, orbit * Vector3.right) * orbit;
            float fov = TiltedFieldOfView;
            float distance = size / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
            Vector3 back = rotation * Vector3.back;
            // Yıldız küresinden çıkmasın: uzaklık sınırlanır, görüş açısı genişler.
            float along = Vector3.Dot(focus, back);
            float limit = -along + Mathf.Sqrt(Mathf.Max(0f, along * along - focus.sqrMagnitude + MaxCameraDistance * MaxCameraDistance));
            if (distance > limit)
            {
                distance = Mathf.Max(0.5f, limit);
                fov = Mathf.Min(120f, 2f * Mathf.Atan(size / distance) * Mathf.Rad2Deg);
            }
            position = focus + back * distance;
            return fov;
        }

        /// <summary>
        /// Yakınlığa göre eğim oranı (0 bütün gezegen, tepeden; 1 yakın oyun görünümü, tam eğik). Uçlarda ivmesiz geçiş
        /// (smootherstep; Ege 2026-12-09: "yaklaşınca aşağı eğilme daha smooth olabilir").
        /// </summary>
        public static float Nearness(float size, float radius, float aspect, float closeSize)
        {
            float frame = PlanetFrameSize(Mathf.Max(0.01f, radius), aspect);
            float close = Mathf.Min(closeSize, frame * 0.8f);
            float t = frame > close ? Mathf.InverseLerp(frame, close, size) : 1f;
            return t * t * t * (t * (t * 6f - 15f) + 10f);
        }

        /// <summary>Kameranın yüzeydeki bir noktaya (merkezden yön) tam karşıdan bakması için yörünge açıları.</summary>
        public static Vector2 FacePoint(Vector3 direction)
        {
            Vector3 d = direction.sqrMagnitude > 0f ? direction.normalized : Vector3.back;
            float pitch = Mathf.Asin(Mathf.Clamp(d.y, -1f, 1f)) * Mathf.Rad2Deg;
            float yaw = Mathf.Atan2(-d.x, -d.z) * Mathf.Rad2Deg;
            return new Vector2(yaw, pitch);
        }
    }

    /// <summary>
    /// Gezegenin çevresinde dönen kamera (Ege'nin kararı, 2026-11-19: gezegen). Kamera hep gezegenin merkezine bakar
    /// (ortografik). Çevirme: W A S D ya da ok tuşları ve orta fare tuşuyla sürükleme (yüzey imleçle birlikte gelir).
    /// Yakınlaştırma: fare tekerleği, sınırlı ve yumuşak (Shift + tekerlek eldeki karoyu döndürür). Home bütün gezegeni
    /// gösterir. Oyun durumuna dokunmaz.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [DisallowMultipleComponent]
    public sealed class CameraController : MonoBehaviour
    {
        [Tooltip("En yakın görünüm (ortografik boyut).")]
        [SerializeField, Min(0.5f)] private float minSize = DefaultMinSize;
        [Tooltip("Yakın oyun görünümünün üst sınırı (ortografik boyut); gezegenin tamamı bundan büyükse uzaklaşma gezegene kadar sürer.")]
        [SerializeField, Min(0.5f)] private float maxSize = DefaultMaxSize;
        [Tooltip("Tekerleğin bir çentiğinde boyutun küçülme oranı.")]
        [SerializeField, Range(0.02f, 0.5f)] private float zoomStep = 0.12f;
        [Tooltip("Tuşlarla çevirme hızı: saniyede kaç ekran yüksekliği.")]
        [SerializeField, Min(0.1f)] private float keyPanSpeed = DefaultKeyPanSpeed;

        /// <summary>Tuşla çevirme hızı (saniyede ekran yüksekliği); hareket hastalığı turunda 0,5 → 0,38.</summary>
        public const float DefaultKeyPanSpeed = 0.38f;
        [Tooltip("Kamera düşük çözünürlüklü piksel ekrana çiziyorsa o ekran; sürükleme ekran boyuna göre ölçülür.")]
        [SerializeField] private PixelDisplay display;
        [Tooltip("Kameranın gezegenin merkezine uzaklığı (ortografik; yalnızca kırpma için).")]
        [SerializeField, Min(5f)] private float distance = 40f;

        /// <summary>Varsayılan en yakın görünüm.</summary>
        public const float DefaultMinSize = 2.5f;

        /// <summary>Varsayılan yakın görünüm sınırı (sembollerin 1-bit ekranda okunduğu sınır).</summary>
        public const float DefaultMaxSize = 4.5f;

        /// <summary>Yörüngenin dikey sınırı (derece): kutupta takla atmasın.</summary>
        public const float MaxPitch = 85f;

        private const float MaxFrameSeconds = 0.1f;
        // Hareket hastalığı turu (Ege, 2026-11-26: "motion sickness yaratabilecek her yeri düzelt"): yakınlaştırma daha
        // yumuşak (keskinlik 18 → 10, karede en çok 2 çentik), kamera geçişleri daha uzun ve yumuşak (0,3 → 0,5 sn).
        private const float MaxNotchesPerFrame = 2f;
        private const float ZoomSharpness = 10f;

        /// <summary>Eğimin yakınlığa yetişme süresi (saniye; SmoothDamp).</summary>
        public const float TiltSmoothSeconds = 0.2f;

        private float _nearShown = -1f;
        private float _nearVelocity;
        private int _nearFrame = -1;
        public const float HomeSeconds = 0.5f;

        /// <summary>Yüze dönüş (öğretici, görev listesi, Tab) süresi; yaylı geçiş bu sürede oturur.</summary>
        public const float FaceSeconds = 0.7f;

        private Vector3 _flyVelocity; // yaylı geçişin hızı (yaw, pitch, boyut); yeni hedefte korunur, hareket kesilmez
        private float _flySmooth;

        private Camera _camera;
        private bool _hasHome;
        private float _homeYaw, _homePitch, _homeSize;
        private float _yaw, _pitch;
        private bool _zooming;
        private float _targetSize;
        private bool _flying;
        private float _flyStart;
        private float _flySeconds = HomeSeconds;
        private Vector3 _flyFrom, _flyTo; // (yaw, pitch, boyut)
        private bool _intro;
        private Vector2 _leftPress;
        private bool _leftAllowed;
        private bool _leftDragging;

        /// <summary>Sol tuşla sürükleme bu ekran noktasından başlayabilir mi (arayüz düğmesinin üstünde başlamasın).</summary>
        public System.Func<Vector2, bool> LeftDragAllowed { get; set; }

        /// <summary>Gezegenin dünya yarıçapı (yerleştirme denetleyicisi ayarlar); yoksa 0.</summary>
        public System.Func<float> PlanetRadius { get; set; }

        /// <summary>True döndürürse kamera girdisi yok sayılır (menü açıkken; arayüz ayarlar).</summary>
        public System.Func<bool> InputBlocked { get; set; }

        public float MinSize => minSize;

        /// <summary>
        /// Bütün gezegenin ötesinde ne kadar uzaklaşılabilir (Ege, 2026-11-25: "biraz daha fazla zoom out"): gezegeni tam
        /// sığdıran boyutun bu katı; en uzakta gezegen ekran yüksekliğinin yaklaşık %60'ını kaplar.
        /// </summary>
        public const float ZoomOutRoom = 1.6f;

        /// <summary>En uzak görünüm: yakın oyun sınırı ya da bütün gezegen (payıyla), hangisi büyükse.</summary>
        public float MaxSize
        {
            get
            {
                float planet = PlanetRadius != null ? CameraMath.PlanetFrameSize(PlanetRadius(), TargetCamera.aspect) * ZoomOutRoom : 0f;
                return Mathf.Max(minSize, maxSize, planet);
            }
        }

        /// <summary>Yörünge açıları (derece).</summary>
        public float Yaw => _yaw;
        public float Pitch => _pitch;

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

        private void Awake()
        {
            ReadOrbitFromTransform();
        }

        private void Start()
        {
            // Yerleştirme denetleyicisi oyun başında başlangıç karosuna bakıp kaydetmiş olabilir (açılış süzülüşü sürerken
            // buradaki konum başlangıç görünümü sayılmasın).
            if (!_hasHome)
            {
                RememberHome();
            }
        }

        /// <summary>Kameranın çizdiği piksel ekranı ayarlar (sahne kurulumu için).</summary>
        public void SetDisplay(PixelDisplay newDisplay)
        {
            display = newDisplay;
        }

        // Sahnedeki kameranın yönünden yörünge açıları.
        private void ReadOrbitFromTransform()
        {
            Vector2 angles = CameraMath.FacePoint(-transform.forward);
            _yaw = angles.x;
            _pitch = Mathf.Clamp(angles.y, -MaxPitch, MaxPitch);
        }

        /// <summary>Kamerayı yörünge açılarına göre yerleştirir (gezegenin merkezi dünyanın orijinidir).</summary>
        public void ApplyOrbit()
        {
            _pitch = Mathf.Clamp(_pitch, -MaxPitch, MaxPitch);
            Quaternion orbit = CameraMath.OrbitRotation(_yaw, _pitch);
            Camera target = TargetCamera;
            bool tilted = !GameSettings.Current.Get(GameSetting.TopDownCamera);
            target.orthographic = !tilted;
            if (!tilted)
            {
                transform.rotation = orbit;
                transform.position = -transform.forward * distance;
                return;
            }
            float radius = PlanetRadius != null ? Mathf.Max(0.5f, PlanetRadius()) : 5f;
            // Eğim yakınlığı kendi yumuşak takibiyle izler: tekerleğin çentikleri eğimi sarsmaz, süzülerek oturur.
            float near = CameraMath.Nearness(target.orthographicSize, radius, target.aspect, maxSize);
            if (Application.isPlaying && GameSettings.Current.Animations && _nearShown >= 0f)
            {
                // ApplyOrbit bir karede birkaç kez çağrılabilir: takip karede bir kez ilerler.
                float dt = _nearFrame == Time.frameCount ? 0f : Mathf.Min(Time.unscaledDeltaTime, 0.1f);
                _nearFrame = Time.frameCount;
                _nearShown = Mathf.SmoothDamp(_nearShown, near, ref _nearVelocity, TiltSmoothSeconds, Mathf.Infinity, dt);
            }
            else
            {
                _nearShown = near;
                _nearVelocity = 0f;
            }
            target.fieldOfView = CameraMath.TiltedPose(orbit, target.orthographicSize, radius, target.aspect, maxSize,
                out Vector3 position, out Quaternion rotation, _nearShown);
            transform.SetPositionAndRotation(position, rotation);
            target.nearClipPlane = 0.1f;
            target.farClipPlane = Mathf.Max(target.farClipPlane, 120f); // yıldız küresinin arkası da çizilsin
        }

        // Boyut ve ayar başka yerden de değişebilir (menü, Ayarlar); kamera her karenin sonunda poza oturur.
        private void LateUpdate()
        {
            ApplyOrbit();
        }

        /// <summary>Yörüngeyi verilen açılara getirir (anında).</summary>
        public void SetOrbit(float yaw, float pitch)
        {
            _flying = false;
            _yaw = yaw;
            _pitch = pitch;
            ApplyOrbit();
        }

        /// <summary>Kamerayı yüzeydeki noktaya (merkezden yön) tam karşıdan baktırır (anında).</summary>
        public void Face(Vector3 direction)
        {
            Vector2 angles = CameraMath.FacePoint(direction);
            SetOrbit(angles.x, angles.y);
        }

        /// <summary>Şimdiki yönü ve yakınlığı başlangıç görünümü olarak kaydeder.</summary>
        public void RememberHome()
        {
            _homeYaw = _yaw;
            _homePitch = _pitch;
            _homeSize = TargetCamera.orthographicSize;
            _hasHome = true;
        }

        /// <summary>Kamerayı başlangıç görünümüne döndürür.</summary>
        public void ResetView()
        {
            if (!_hasHome)
            {
                return;
            }
            _flying = false;
            _zooming = false;
            _yaw = _homeYaw;
            _pitch = _homePitch;
            TargetCamera.orthographicSize = _homeSize;
            ApplyOrbit();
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
        /// Boşta dönme hızı (derece/saniye): ana menünün arkasında gezegen yavaşça döner (polish turu, 2026-11-19). 0 kapalı;
        /// Animasyonlar kapalıyken dönmez.
        /// </summary>
        public float IdleSpinDegreesPerSecond { get; set; }

        /// <summary>
        /// Oyuncunun gezegeni en son kendisi çevirdiği an (WASD/oklar, orta tuş ya da sol sürükleme; unscaled saniye).
        /// Hiç çevirmediyse −1. Dönme hatırlatması bunu izler (Ege, 2026-11-24).
        /// </summary>
        public float LastUserTurnTime { get; private set; } = -1f;

        private void Update()
        {
            if (IdleSpinDegreesPerSecond > 0f && !_flying && GameSettings.Current.AmbientMotion)
            {
                _yaw += IdleSpinDegreesPerSecond * Mathf.Min(Time.unscaledDeltaTime, MaxFrameSeconds);
                ApplyOrbit();
            }
            if (InputBlocked != null && InputBlocked())
            {
                UpdateFlight(); // okunmayı bekleyen kart girişi durdurur ama süren dönüşü yarıda kesmez
                return;
            }
            Keyboard keyboard = Keyboard.current;
            float seconds = Mathf.Min(Time.unscaledDeltaTime, MaxFrameSeconds);
            if (IsPlayingIntro && IntroSkipPressed(keyboard))
            {
                FlyTo(_flyTo.x, _flyTo.y, _flyTo.z, IntroSkipSeconds); // beklemeden oyuna: kalan yol kısa bir geçişle
            }
            SyncMotion();
            Vector2 keyVelocity = Vector2.zero;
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
                    LastUserTurnTime = Time.unscaledTime;
                    _flying = false;
                    // Tuşla çevirme hızı (derece/sn); yumuşak hareket ivmelenip yavaşlatır (Ege, 2026-11-26: baş döndürmesin).
                    keyVelocity = SurfaceToDegrees(direction.normalized * (keyPanSpeed * 2f * TargetCamera.orthographicSize));
                }
            }
            StepMotion(keyVelocity, seconds);
            UpdateFlight();

            Mouse mouse = Mouse.current;
            PointerFrame pointer = PointerInput.Current;
            if (pointer.IsTouch)
            {
                UpdateTouch(pointer, seconds); // mobil: tek parmak çevirir, iki parmak yakınlaştırır
                EaseZoom(seconds);
                return;
            }
            if (mouse == null || !PointerInput.MouseActive)
            {
                EaseZoom(seconds);
                return; // dokunmatikte taklit fare olayları kamerayı oynatmasın
            }

            // Sol tuşla sürükleme de gezegeni çevirir (polish turu, 2026-11-19): eşiği aşınca başlar; tıklama karo koyar.
            Vector2 screen = mouse.position.ReadValue();
            if (mouse.leftButton.wasPressedThisFrame)
            {
                _leftPress = screen;
                _leftAllowed = LeftDragAllowed == null || LeftDragAllowed(screen);
                _leftDragging = false;
            }
            if (mouse.leftButton.isPressed && _leftAllowed)
            {
                if (!_leftDragging && !PointerRules.IsClick(_leftPress, screen))
                {
                    _leftDragging = true;
                }
                if (_leftDragging)
                {
                    LastUserTurnTime = Time.unscaledTime;
                    _flying = false;
                    float leftViewHeight = display != null && display.IsActive ? display.ViewRect.height : TargetCamera.pixelHeight;
                    DragBy(-CameraMath.ScreenDeltaToSurface(mouse.delta.ReadValue(), TargetCamera.orthographicSize, leftViewHeight), seconds);
                }
            }

            if (mouse.middleButton.isPressed)
            {
                LastUserTurnTime = Time.unscaledTime;
                _flying = false;
                float viewHeight = display != null && display.IsActive ? display.ViewRect.height : TargetCamera.pixelHeight;
                Vector2 surface = CameraMath.ScreenDeltaToSurface(mouse.delta.ReadValue(), TargetCamera.orthographicSize, viewHeight);
                DragBy(-surface, seconds); // yüzey imleçle birlikte sürüklenir (yumuşak takip ve süzülme)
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
            EaseZoom(seconds);
        }

        private void EaseZoom(float seconds)
        {
            if (_zooming)
            {
                float size = TargetCamera.orthographicSize;
                float next = GameSettings.Current.Animations
                    ? ViewEasing.Approach(size, _targetSize, ZoomSharpness, seconds, 0.002f)
                    : _targetSize; // Ayarlar → Animasyonlar kapalı: anında
                TargetCamera.orthographicSize = Mathf.Clamp(next, MinSize, MaxSize);
                _zooming = next != _targetSize;
                ApplyOrbit();
            }
        }

        // Dokunmatik (mobil, 2026-12-07): tek parmak eşiği aşınca gezegeni çevirir; iki parmak açılıp kapanınca yakınlaştırır.
        private void UpdateTouch(PointerFrame pointer, float seconds)
        {
            if (pointer.WasPressed)
            {
                _leftPress = pointer.Position;
                _leftAllowed = LeftDragAllowed == null || LeftDragAllowed(pointer.Position);
                _leftDragging = false;
            }
            if (pointer.TouchCount >= 2)
            {
                _leftDragging = false;
                if (Mathf.Abs(pointer.PinchRatio - 1f) > 0.0001f)
                {
                    _flying = false;
                    _targetSize = Mathf.Clamp(TargetCamera.orthographicSize / pointer.PinchRatio, MinSize, MaxSize);
                    _zooming = true;
                }
                return;
            }
            if (pointer.Pressed && _leftAllowed)
            {
                if (!_leftDragging && !PointerRules.IsClick(_leftPress, pointer.Position))
                {
                    _leftDragging = true;
                }
                if (_leftDragging)
                {
                    LastUserTurnTime = Time.unscaledTime;
                    _flying = false;
                    float viewHeight = display != null && display.IsActive ? display.ViewRect.height : TargetCamera.pixelHeight;
                    DragBy(-CameraMath.ScreenDeltaToSurface(pointer.Delta, TargetCamera.orthographicSize, viewHeight), seconds);
                }
            }
        }

        /// <summary>Boyutu verilen değere getirir (sınırlı). Ekran noktası gezegende yön değiştirmez.</summary>
        public void ZoomAround(Vector2 screen, float newSize)
        {
            TargetCamera.orthographicSize = Mathf.Clamp(newSize, MinSize, MaxSize);
            ApplyOrbit();
        }

        /// <summary>
        /// Home: bütün gezegeni gösterecek kadar uzaklaşır (yön değişmez). Oyun çalışırken kısa, yavaşlayarak biten bir
        /// geçişle; editörde anında.
        /// </summary>
        public void FlyHome()
        {
            if (!_hasHome)
            {
                return;
            }
            float size = PlanetRadius != null ? Mathf.Clamp(CameraMath.PlanetFrameSize(PlanetRadius(), TargetCamera.aspect), MinSize, MaxSize) : _homeSize;
            FlyTo(_yaw, _pitch, size, HomeSeconds);
        }

        /// <summary>Kamerayı yüzeydeki noktaya (merkezden yön) kısa bir geçişle çevirir; yakınlık değişmez.</summary>
        public void FlyToFace(Vector3 direction, float seconds = FaceSeconds)
        {
            Vector2 angles = CameraMath.FacePoint(direction);
            FlyTo(angles.x, angles.y, TargetCamera.orthographicSize, seconds);
        }

        /// <summary>
        /// Kameranın (uçuyorsa varacağı) yönünün, noktaya tam karşıdan bakan yönden farkı (derece; yaw ya da pitch, büyüğü).
        /// </summary>
        public float DegreesFromFace(Vector3 direction)
        {
            Vector2 angles = CameraMath.FacePoint(direction);
            float yaw = _flying && !_intro ? _flyTo.x : _yaw;
            float pitch = _flying && !_intro ? _flyTo.y : _pitch;
            return Mathf.Max(Mathf.Abs(Mathf.DeltaAngle(yaw, angles.x)), Mathf.Abs(Mathf.DeltaAngle(pitch, angles.y)));
        }

        /// <summary>
        /// Kamerayı yüzeydeki noktaya çevirir ve başlangıç yakınlığına getirir (C: son karoya dön, QoL 2026-12-08).
        /// Başlangıç görünümü yoksa yakınlık değişmez.
        /// </summary>
        public void FlyToFaceAtHomeZoom(Vector3 direction, float seconds = HomeSeconds)
        {
            Vector2 angles = CameraMath.FacePoint(direction);
            FlyTo(angles.x, angles.y, _hasHome ? _homeSize : TargetCamera.orthographicSize, seconds);
        }

        private void FlyTo(float yaw, float pitch, float size, float seconds)
        {
            _zooming = false;
            _intro = false;
            // En kısa yoldan dönsün.
            float fromYaw = _yaw;
            yaw = fromYaw + Mathf.DeltaAngle(fromYaw, yaw);
            if (!Application.isPlaying || !GameSettings.Current.AmbientMotion || seconds <= 0f)
            {
                _flying = false; // Reduce motion: kamera kendi kendine uçmaz, anında geçer
                _yaw = yaw;
                _pitch = pitch;
                TargetCamera.orthographicSize = size;
                ApplyOrbit();
                return;
            }
            // Yaylı geçiş (Ege, 2026-12-09: "geçişleri daha smooth yap"): durgunken yavaş başlar, yumuşakça oturur;
            // uçuş sürerken yeni hedef gelirse hız korunur, kamera sarsılmaz. Önce tam hızla başlayan ease-out'tu.
            if (!_flying || _intro)
            {
                _flyVelocity = Vector3.zero;
            }
            _flying = true;
            _flySeconds = seconds;
            _flySmooth = FlightSpring.SmoothTime(seconds);
            _flyStart = Time.unscaledTime;
            _flyFrom = new Vector3(_yaw, _pitch, TargetCamera.orthographicSize);
            _flyTo = new Vector3(yaw, pitch, size);
        }

        private void UpdateFlight()
        {
            if (!_flying)
            {
                return;
            }
            if (!_intro)
            {
                Vector3 pose = new Vector3(_yaw, _pitch, TargetCamera.orthographicSize);
                bool settled = FlightSpring.Step(ref pose, _flyTo, ref _flyVelocity, _flySmooth,
                    Mathf.Min(Time.unscaledDeltaTime, MaxFrameSeconds));
                _yaw = pose.x;
                _pitch = pose.y;
                TargetCamera.orthographicSize = pose.z;
                ApplyOrbit();
                _flying = !settled;
                return;
            }
            float u = _flySeconds > 0f ? (Time.unscaledTime - _flyStart) / _flySeconds : 1f;
            float done = Mathf.Clamp01(u);
            Vector3 now = CameraMath.IntroPose(done, _flyFrom, _flyTo);
            _yaw = now.x;
            _pitch = now.y;
            TargetCamera.orthographicSize = now.z;
            ApplyOrbit();
            _flying = done < 1f;
            _intro &= _flying;
        }

        /// <summary>
        /// Oyun başı açılışının toplam süresi (saniye). Ege (2026-12-09: "uzaktan yaklaşma yerine daha anlaşılır ve pratik
        /// bir şey"): önce bütün gezegen görünür (<see cref="IntroHoldSeconds"/>), sonra kısa bir yakınlaşmayla başlangıç
        /// karosuna inilir. Önce 3,4 sn'lik uzaydan süzülüştü.
        /// </summary>
        public const float IntroSeconds = 2.2f;

        /// <summary>Açılışta bütün gezegenin bekletildiği süre (saniye): oyuncu kaplayacağı gezegeni ve tek karoyu görür.</summary>
        public const float IntroHoldSeconds = 0.9f;

        /// <summary>Açılış yarıda kesilince (tık, tuş, dokunma) kalan yolun süresi (saniye).</summary>
        public const float IntroSkipSeconds = 0.35f;

        /// <summary>Açılışta yana kayma (derece): yok; kamera başlangıç karosunun tam karşısından yalnızca yaklaşır.</summary>
        public const float IntroDriftDegrees = 0f;

        /// <summary>Açılışta yukarıdan gelme payı (derece): yok.</summary>
        public const float IntroTiltDegrees = 0f;

        /// <summary>
        /// Açılışın başında yakınlık: bütün gezegen çerçevesinin bu katı (1 gezegen ekrana tam sığar). Önce 3 (gezegen
        /// yıldızların arasında küçük bir nokta); şimdi gezegen baştan okunur boyda.
        /// </summary>
        public const float IntroDistance = 1.15f;

        /// <summary>
        /// Oyun başı açılışı: kamera başlangıç karosunun tam karşısından bütün gezegeni gösterir, kısa bir an bekler (karo
        /// bu sırada iner), sonra yumuşakça oyun yakınlığına iner. Herhangi bir tık, tuş ya da dokunma açılışı hızla bitirir.
        /// Animasyonlar kapalıysa ya da başlangıç görünümü yoksa bir şey yapmaz. Süreyi döndürür.
        /// </summary>
        public float PlayIntro()
        {
            IdleSpinDegreesPerSecond = 0f;
            if (!_hasHome || !Application.isPlaying || !GameSettings.Current.AmbientMotion)
            {
                return 0f; // Reduce motion: açılış uçuşu yok
            }
            float frame = PlanetRadius != null ? CameraMath.PlanetFrameSize(PlanetRadius(), TargetCamera.aspect) : _homeSize * 2f;
            float far = Mathf.Max(_homeSize, frame * IntroDistance);
            _yaw = _homeYaw - IntroDriftDegrees;
            _pitch = Mathf.Clamp(_homePitch + IntroTiltDegrees, -MaxPitch, MaxPitch);
            TargetCamera.orthographicSize = far;
            ApplyOrbit();
            _zooming = false;
            _flying = true;
            _intro = true;
            _flySeconds = IntroSeconds;
            _flyStart = Time.unscaledTime;
            _flyFrom = new Vector3(_yaw, _pitch, far);
            _flyTo = new Vector3(_homeYaw, _homePitch, _homeSize);
            return IntroSeconds;
        }

        /// <summary>Oyun başı süzülüşü sürüyor mu.</summary>
        public bool IsPlayingIntro => _intro && _flying;

        private static bool IntroSkipPressed(Keyboard keyboard)
        {
            Mouse mouse = Mouse.current;
            Touchscreen touch = Touchscreen.current;
            return (keyboard != null && keyboard.anyKey.wasPressedThisFrame)
                || (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame
                    || mouse.middleButton.wasPressedThisFrame || mouse.scroll.ReadValue().y != 0f))
                || (touch != null && touch.primaryTouch.press.wasPressedThisFrame);
        }

        /// <summary>
        /// Kamerayı yüzey boyunca çevirir: <paramref name="surfaceDelta"/> ekranın sağı ve yukarısı yönünde, gezegenin
        /// yüzeyinde dünya birimi. Gezegen bilinmiyorsa birim yarıçap varsayılır.
        /// </summary>
        // ---------- Yumuşak çevirme (Ege, 2026-11-26: "baş döndürüyor"; seçilen: yumuşak takip + süzülme) ----------

        /// <summary>Oyuncunun çevirmesinin yumuşaklığı (MotionFeel): 2 yumuşak takip + süzülme. Animasyonlar kapalıyken anında.</summary>
        public const int TurnStyle = 2;

        private OrbitMotion _motion;
        private Vector2 _motionWritten;

        /// <summary>Reduce motion açıkken: yumuşak takip kalır, bırakınca süzülme olmaz (gezegen elinden çıkınca durur).</summary>
        public const int ReducedTurnStyle = 1;

        private int CurrentTurnStyle => TurnStyleFor(GameSettings.Current);

        /// <summary>Ayarlara göre çevirme yumuşaklığı: animasyon kapalı anında, Reduce motion süzülmesiz, yoksa seçilen.</summary>
        public static int TurnStyleFor(GameSettings settings) =>
            !settings.Animations ? 0 : settings.ReduceMotion ? ReducedTurnStyle : TurnStyle;

        /// <summary>Yüzeydeki kaymanın (dünya birimi) yörünge açısı karşılığı (derece): <see cref="Pan"/> ile aynı yön.</summary>
        private Vector2 SurfaceToDegrees(Vector2 surfaceDelta)
        {
            float radius = PlanetRadius != null ? Mathf.Max(0.5f, PlanetRadius()) : 5f;
            return new Vector2(-surfaceDelta.x / radius * Mathf.Rad2Deg, surfaceDelta.y / radius * Mathf.Rad2Deg);
        }

        // Açılar başka yoldan değiştiyse (uçuş, Home, yüze çevirme, boşta dönme) yumuşak hareket oradan sürer.
        private void SyncMotion()
        {
            if (_motion == null)
            {
                _motion = new OrbitMotion(_yaw, _pitch);
                _motionWritten = new Vector2(_yaw, _pitch);
                return;
            }
            if (Mathf.Abs(_motionWritten.x - _yaw) > 1e-4f || Mathf.Abs(_motionWritten.y - _pitch) > 1e-4f || _flying)
            {
                _motion.Reset(_yaw, _pitch);
                _motionWritten = new Vector2(_yaw, _pitch);
            }
        }

        private void DragBy(Vector2 surfaceDelta, float seconds)
        {
            SyncMotion();
            _motion.Drag(SurfaceToDegrees(surfaceDelta), seconds);
            if (CurrentTurnStyle == 0)
            {
                StepMotion(Vector2.zero, seconds); // anında: bu karede uygula
            }
        }

        private void StepMotion(Vector2 keyVelocity, float seconds)
        {
            if (_motion == null || _flying || (!_motion.Moving && keyVelocity == Vector2.zero))
            {
                return;
            }
            _motion.Step(CurrentTurnStyle, keyVelocity, seconds, MaxPitch);
            _yaw = _motion.Yaw;
            _pitch = _motion.Pitch;
            ApplyOrbit();
            _motionWritten = new Vector2(_yaw, _pitch);
        }

        public void Pan(Vector2 surfaceDelta)
        {
            float radius = PlanetRadius != null ? Mathf.Max(0.5f, PlanetRadius()) : 5f;
            _yaw -= surfaceDelta.x / radius * Mathf.Rad2Deg;
            _pitch += surfaceDelta.y / radius * Mathf.Rad2Deg;
            ApplyOrbit();
        }

        /// <summary>Çentik kadar yakınlaştırır (pozitif) ya da uzaklaştırır (negatif); sınırlıdır.</summary>
        public void ZoomBy(float notches)
        {
            Camera target = TargetCamera;
            _zooming = false;
            target.orthographicSize = CameraMath.Zoom(target.orthographicSize, notches, zoomStep, MinSize, MaxSize);
            ApplyOrbit();
        }
    }
}

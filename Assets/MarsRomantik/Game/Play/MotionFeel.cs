using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Hareket yumuşaklığı (Ege, 2026-11-26: "oyun biraz baş döndürüyor; karoları ve dünyayı döndürürken ease ekle, gözü
    /// yormasın"). Videolardan seçilen: gezegen 2 (yumuşak takip + süzülme), karo 1 (0,24 sn yumuşak kayma).
    /// </summary>
    public static class MotionFeel
    {
        // Seçenekler: gezegen 0 anında, 1 yumuşak takip, 2 yumuşak + süzülme (seçilen), 3 çok yumuşak + süzülme;
        // karo 0 hızlı kayma, 1 yumuşak kayma (seçilen), 2 yavaş yumuşak kayma, 3 anında + hafif nefes.

        public static readonly string[] TurnNames = { "Instant (today)", "Smooth follow", "Smooth + glide", "Extra soft + glide" };
        public static readonly string[] RotateNames = { "Quick slide (today)", "Smooth slide", "Slow smooth slide", "Snap + soft breath" };

        /// <summary>Gezegenin hedefe yaklaşmasının yarı ömrü (saniye); 0 anında.</summary>
        public static float TurnHalfLife(int style) => style == 1 ? 0.06f : style == 2 ? 0.07f : style == 3 ? 0.13f : 0f;

        /// <summary>Tuşla çevirmede hızın oturma süresi (saniye; ivmelenme/yavaşlama); 0 anında.</summary>
        public static float KeyRamp(int style) => style == 1 ? 0.12f : style == 2 ? 0.15f : style == 3 ? 0.25f : 0f;

        /// <summary>Bırakınca süzülmenin sönme süresi (saniye); 0 süzülme yok.</summary>
        public static float Glide(int style) => style == 2 ? 0.22f : style == 3 ? 0.32f : 0f;

        /// <summary>Karo döndürmede kaymanın süresi (saniye).</summary>
        public static float SlideSeconds(int style) => style == 1 ? 0.24f : style == 2 ? 0.34f : style == 3 ? 0f : 0.16f;

        /// <summary>Kaymanın <paramref name="u"/> (0..1) anındaki ilerlemesi.</summary>
        public static float SlideEase(int style, float u)
        {
            u = Mathf.Clamp01(u);
            switch (style)
            {
                case 1: return u * u * (3f - 2f * u); // ease-in-out
                case 2: return 0.5f - 0.5f * Mathf.Cos(u * Mathf.PI); // daha yumuşak sinüs
                default: return 1f - (1f - u) * (1f - u) * (1f - u); // ease-out cubic (bugünkü)
            }
        }

        /// <summary>"Anında + nefes" seçeneğinde karonun boyu: döndürünce hafifçe küçülüp yumuşakça geri gelir.</summary>
        public static float BreathScale(float secondsSinceRotate)
        {
            const float seconds = 0.26f;
            if (secondsSinceRotate < 0f || secondsSinceRotate >= seconds)
            {
                return 1f;
            }
            float u = secondsSinceRotate / seconds;
            return 1f - 0.07f * Mathf.Sin(u * Mathf.PI) * (1f - u * 0.3f);
        }
    }

    /// <summary>
    /// Gezegeni çevirmenin yumuşatılmış hareketi (saf; görünüm kamerayı <see cref="Yaw"/>/<see cref="Pitch"/>'e koyar).
    /// Girdi hedefi değiştirir; gösterilen açı hedefe yarı ömürle yaklaşır. Tuşla çevirmede hız ivmelenir ve yavaşlar.
    /// Süzülme açıksa sürükleme bırakılınca son hızla devam edip yavaşça durur.
    /// </summary>
    public sealed class OrbitMotion
    {
        private Vector2 _target, _shown, _keyVelocity, _dragVelocity;
        private bool _draggedThisStep;

        public OrbitMotion(float yaw, float pitch)
        {
            Reset(yaw, pitch);
        }

        public float Yaw => _shown.x;
        public float Pitch => _shown.y;

        /// <summary>Hareket sürüyor mu (gösterilen hedefe varmadı ya da süzülüyor).</summary>
        public bool Moving => (_target - _shown).sqrMagnitude > 1e-6f || _dragVelocity.sqrMagnitude > 1e-4f || _keyVelocity.sqrMagnitude > 1e-4f;

        /// <summary>Anında bir yere koyar (kamera başka yoldan değişti: uçuş, Home, yüz çevirme).</summary>
        public void Reset(float yaw, float pitch)
        {
            _target = _shown = new Vector2(yaw, pitch);
            _keyVelocity = _dragVelocity = Vector2.zero;
        }

        /// <summary>Sürükleme: açı farkı (derece) hedefe eklenir.</summary>
        public void Drag(Vector2 degrees, float dt)
        {
            _target += degrees;
            if (dt > 0f)
            {
                _dragVelocity = Vector2.Lerp(_dragVelocity, degrees / dt, 0.5f);
            }
            _draggedThisStep = true;
        }

        /// <summary>Bir kare ilerletir. <paramref name="keyDirection"/> tuş yönü (derece/sn ile çarpılmış hız hedefi).</summary>
        public void Step(int style, Vector2 keyVelocityTarget, float dt, float maxPitch)
        {
            float ramp = MotionFeel.KeyRamp(style);
            _keyVelocity = ramp <= 0f ? keyVelocityTarget : Vector2.Lerp(_keyVelocity, keyVelocityTarget, 1f - Mathf.Exp(-dt / ramp * 3f));
            _target += _keyVelocity * dt;
            float glide = MotionFeel.Glide(style);
            if (!_draggedThisStep)
            {
                if (glide > 0f)
                {
                    _target += _dragVelocity * dt;
                    _dragVelocity *= Mathf.Exp(-dt / glide * 3f);
                }
                else
                {
                    _dragVelocity = Vector2.zero;
                }
            }
            _draggedThisStep = false;
            _target.y = Mathf.Clamp(_target.y, -maxPitch, maxPitch);
            float halfLife = MotionFeel.TurnHalfLife(style);
            _shown = halfLife <= 0f ? _target : Vector2.Lerp(_shown, _target, 1f - Mathf.Pow(0.5f, dt / halfLife));
            _shown.y = Mathf.Clamp(_shown.y, -maxPitch, maxPitch);
        }
    }

    /// <summary>
    /// Eldeki karonun yumuşak hareketi (UX turu, 2026-12-09: "karoları havada gezdirme, yerleştirme ve döndürme daha
    /// smooth olmalı"). Saf: hedef konum, dönüş ve boy verilir; gösterilen değerler hedefe kısa yarı ömürle yaklaşır.
    /// Komşu hücreler arasında el gezegenin yüzeyi boyunca kayar (küresel ara değer), uzak sıçramada ise anında yerine geçip
    /// küçükten büyüyerek belirir. Hareket yönüne çok hafif eğilir (taşınan bir şey hissi; baş döndürmesin diye en çok
    /// <see cref="MaxTiltDegrees"/>).
    /// </summary>
    public sealed class HandGlide
    {
        /// <summary>Konumun hedefe yaklaşma yarı ömrü (saniye): hızlı ama ışınlanmayan.</summary>
        public const float HalfLife = 0.035f;

        /// <summary>Boyun yarı ömrü (kapalı hücrede küçülme, açıkta büyüme).</summary>
        public const float ScaleHalfLife = 0.05f;

        /// <summary>Bu açıdan (derece, gezegen merkezinden) uzak sıçramada kaymaz: yerinde belirir.</summary>
        public const float JumpDegrees = 60f;

        /// <summary>Hareket yönüne eğilmenin en büyüğü (derece).</summary>
        public const float MaxTiltDegrees = 7f;

        /// <summary>Yeni karonun belirme süresi (saniye).</summary>
        public const float PopSeconds = 0.2f;

        private Vector3 _position;
        private Quaternion _rotation = Quaternion.identity;
        private float _scale;
        private Vector3 _tiltAxis;
        private float _tilt;
        private float _popAge = PopSeconds;

        public bool HasValue { get; private set; }
        public Vector3 Position => _position;
        public Quaternion Rotation => Quaternion.AngleAxis(_tilt, _tiltAxis.sqrMagnitude > 1e-8f ? _tiltAxis : Vector3.right) * _rotation;
        public float Scale => _scale * PopScale(_popAge);

        /// <summary>Kayma sürüyor mu (gösterilen hedefe varmadı).</summary>
        public bool Moving { get; private set; }

        /// <summary>Anında hedefe koyar; <paramref name="pop"/> ise küçükten büyüyerek belirir.</summary>
        public void Snap(Vector3 position, Quaternion rotation, float scale, bool pop)
        {
            _position = position;
            _rotation = rotation;
            _scale = scale;
            _tilt = 0f;
            _popAge = pop ? 0f : PopSeconds;
            HasValue = true;
            Moving = false;
        }

        /// <summary>Yeni karo ele geldi: aynı yerde küçükten büyüyerek belirir.</summary>
        public void Pop()
        {
            _popAge = 0f;
        }

        /// <summary>Bir kare ilerletir. Konumlar gezegen merkezli yerel uzayda.</summary>
        public void Step(Vector3 position, Quaternion rotation, float scale, float dt, bool tilt)
        {
            if (!HasValue || Vector3.Angle(_position, position) > JumpDegrees)
            {
                Snap(position, rotation, scale, HasValue);
                return;
            }
            _popAge = Mathf.Min(PopSeconds, _popAge + dt);
            float k = 1f - Mathf.Pow(0.5f, Mathf.Max(0f, dt) / HalfLife);
            Vector3 before = _position;
            _position = Vector3.Slerp(_position, position, k); // yüzey boyunca: gezegenin içinden geçmez
            _rotation = Quaternion.Slerp(_rotation, rotation, k);
            _scale = Mathf.Lerp(_scale, scale, 1f - Mathf.Pow(0.5f, Mathf.Max(0f, dt) / ScaleHalfLife));
            float left = (position - _position).magnitude;
            Moving = left > 1e-4f || Mathf.Abs(scale - _scale) > 1e-4f;
            if (!Moving)
            {
                _position = position;
                _rotation = rotation;
                _scale = scale;
            }
            // Eğilme: hareketin yüzeye teğet hızına göre, öne doğru (alt kenar geride kalır).
            Vector3 up = position.sqrMagnitude > 1e-8f ? position.normalized : Vector3.up;
            Vector3 velocity = dt > 0f ? (_position - before) / dt : Vector3.zero;
            velocity -= up * Vector3.Dot(velocity, up);
            float targetTilt = 0f;
            if (tilt && velocity.sqrMagnitude > 1e-6f && scale > 0f)
            {
                _tiltAxis = Vector3.Cross(up, velocity.normalized);
                targetTilt = Mathf.Min(MaxTiltDegrees, velocity.magnitude / scale * 1.2f);
            }
            _tilt = Mathf.Lerp(_tilt, targetTilt, 1f - Mathf.Pow(0.5f, Mathf.Max(0f, dt) / 0.05f));
        }

        /// <summary>Belirmenin boy çarpanı: 0,55'ten 1'e hafif taşarak (ease-out-back).</summary>
        public static float PopScale(float age)
        {
            if (age >= PopSeconds)
            {
                return 1f;
            }
            float u = Mathf.Clamp01(age / PopSeconds) - 1f;
            const float back = 1.7f;
            float e = 1f + (back + 1f) * u * u * u + back * u * u; // 0 → 1, ortada ~1,1
            return 0.55f + 0.45f * e;
        }
    }

    /// <summary>Karonun konuşu (UX turu, 2026-12-09): ivmelenerek düşer, oturunca hafifçe basılıp toparlanır.</summary>
    public static class LandFeel
    {
        /// <summary>Oturduktan sonra basılma süresi (saniye).</summary>
        public const float SettleSeconds = 0.16f;

        /// <summary>Düşüşte kalan yükseklik oranı (1 başta, 0 yerde): yerçekimi gibi ivmelenir.</summary>
        public static float FallLeft(float u)
        {
            u = Mathf.Clamp01(u);
            return 1f - u * u;
        }

        /// <summary>Oturunca boy çarpanı: (yana, yukarı). Basılır (yana açılır, yassılaşır), sönerek toparlanır.</summary>
        public static Vector2 Squash(float secondsSinceLand)
        {
            if (secondsSinceLand < 0f || secondsSinceLand >= SettleSeconds)
            {
                return Vector2.one;
            }
            float u = secondsSinceLand / SettleSeconds;
            float s = Mathf.Sin(u * Mathf.PI) * (1f - u);
            return new Vector2(1f + 0.06f * s, 1f - 0.22f * s);
        }
    }

    /// <summary>
    /// Kameranın yaylı geçişi (Ege, 2026-12-09: "geçişleri daha smooth yap"). Kritik sönümlü yay: durgunken hızı sıfırdan
    /// başlar (ani kalkış yok), hedefe aşmadan oturur; yolda hedef değişirse hız korunur.
    /// </summary>
    public static class FlightSpring
    {
        /// <summary>Kritik sönümlü yay, yumuşatma süresinin ~3,3 katında hedefe %1 yaklaşır.</summary>
        public const float SettleFactor = 3.3f;

        /// <summary>Açı (derece) ve boyut bu kadar yakınsa geçiş biter.</summary>
        public const float DoneDegrees = 0.02f;
        public const float DoneSize = 0.0005f;

        /// <summary>Verilen sürede oturan geçişin yumuşatma süresi.</summary>
        public static float SmoothTime(float seconds)
        {
            return Mathf.Max(0.01f, seconds / SettleFactor);
        }

        /// <summary>Pozu (yaw, pitch, boyut) bir kare hedefe yaklaştırır. Oturduysa poz hedefe eşitlenir ve true döner.</summary>
        public static bool Step(ref Vector3 pose, Vector3 target, ref Vector3 velocity, float smoothTime, float deltaTime)
        {
            if (deltaTime > 0f)
            {
                pose.x = Mathf.SmoothDamp(pose.x, target.x, ref velocity.x, smoothTime, Mathf.Infinity, deltaTime);
                pose.y = Mathf.SmoothDamp(pose.y, target.y, ref velocity.y, smoothTime, Mathf.Infinity, deltaTime);
                pose.z = Mathf.SmoothDamp(pose.z, target.z, ref velocity.z, smoothTime, Mathf.Infinity, deltaTime);
            }
            bool settled = Mathf.Abs(pose.x - target.x) < DoneDegrees && Mathf.Abs(pose.y - target.y) < DoneDegrees
                && Mathf.Abs(pose.z - target.z) < DoneSize;
            if (settled)
            {
                pose = target;
                velocity = Vector3.zero;
            }
            return settled;
        }
    }

    /// <summary>
    /// Öğreticide kamera, karonun konacağı hücreye tam karşıdan bakar (Ege, 2026-12-09: "koyuyor olduğum karoyu tamamen
    /// karşıdan görmeliyim"). Fare bir hücrede durunca (<see cref="RestSeconds"/>) bir kez tetiklenir. Fare kımıldayınca yeni
    /// duruş başlar; tuşa basılı duruş (sürükleme), oyuncunun kendi çevirmesi ve karo koyma o duruşu harcar: kamera
    /// oyuncuyla yarışmaz, fare oynamadan art arda kaymaz.
    /// </summary>
    public sealed class HoverRest
    {
        /// <summary>Farenin bir hücrede durup kameranın dönmesi için gereken süre (saniye).</summary>
        public const float RestSeconds = 0.25f;

        /// <summary>Bundan az kımıldama duruşu bozmaz (piksel).</summary>
        public const float StillPixels = 3f;

        private float _since = -1f;
        private Vector2 _at;
        private bool _used;

        /// <summary>Duruşu harcar (ör. karo kondu): fare kımıldayana dek tetiklenmez.</summary>
        public void Spend()
        {
            _used = true;
        }

        /// <summary>Her kare çağrılır. Duruş yeterince sürdüyse bir kez true döner.</summary>
        public bool Step(float now, Vector2 mouse, bool buttonDown, float lastUserTurnTime)
        {
            if (_since < 0f || (mouse - _at).sqrMagnitude > StillPixels * StillPixels)
            {
                _since = now;
                _at = mouse;
                _used = buttonDown;
                return false;
            }
            if (buttonDown || lastUserTurnTime >= _since)
            {
                _used = true;
            }
            if (_used || now - _since < RestSeconds)
            {
                return false;
            }
            _used = true;
            return true;
        }
    }
}

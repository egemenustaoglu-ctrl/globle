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
}

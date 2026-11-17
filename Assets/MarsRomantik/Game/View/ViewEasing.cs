using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Görünüm geçişlerinin (el dönüşü, karo yerleşmesi, kamera, bildirim) ortak hesapları (UX turu). Yalnızca görüntüyü
    /// yumuşatır; oyun durumu anında değişir. Saf hesap olduğu için test edilebilir.
    /// </summary>
    public static class ViewEasing
    {
        /// <summary>Yavaşlayarak biten geçiş: 0 → 1, t sınırlanır.</summary>
        public static float EaseOutCubic(float t)
        {
            if (float.IsNaN(t))
            {
                return 1f;
            }
            float u = 1f - Mathf.Clamp01(t);
            return 1f - u * u * u;
        }

        /// <summary>
        /// Kare hızından bağımsız üstel yaklaşma: her saniye kalan farkın <paramref name="sharpness"/> oranında kapanan
        /// kısmı. Hedefe <paramref name="snap"/>'ten yakınsa hedefi döndürür.
        /// </summary>
        public static float Approach(float current, float target, float sharpness, float seconds, float snap)
        {
            if (float.IsNaN(current) || Mathf.Abs(target - current) <= snap)
            {
                return target;
            }
            float k = 1f - Mathf.Exp(-Mathf.Max(0f, sharpness) * Mathf.Max(0f, seconds));
            return current + (target - current) * k;
        }

        /// <summary>
        /// Süreli geçişte kalan oran (1 başta, 0 sonda), yavaşlayarak: başlangıç farkı bununla çarpılır.
        /// </summary>
        public static float Remaining(float elapsed, float duration)
        {
            if (!(duration > 0f))
            {
                return 0f;
            }
            return 1f - EaseOutCubic(elapsed / duration);
        }
    }
}
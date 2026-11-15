using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Düşük çözünürlüklü piksel ekranın hesapları (Backlog M0-7). Sahneden bağımsızdır; test edilebilir.
    /// </summary>
    public static class PixelMath
    {
        /// <summary>
        /// Düşük çözünürlüklü görüntünün ekrandaki yeri: ekrana sığan en büyük tam sayı katı, ortalanmış.
        /// Ekran görüntüden küçükse kesirli ölçekle sığdırılır. Ekran boyutu geçersizse boş dikdörtgen döner.
        /// </summary>
        public static Rect FitRect(float screenWidth, float screenHeight, int width, int height)
        {
            if (!(screenWidth > 0f) || !(screenHeight > 0f) || width <= 0 || height <= 0)
            {
                return new Rect(0f, 0f, 0f, 0f);
            }

            float fit = Mathf.Min(screenWidth / width, screenHeight / height);
            float scale = fit >= 1f ? Mathf.Floor(fit) : fit;
            float w = width * scale;
            float h = height * scale;
            return new Rect(Mathf.Floor((screenWidth - w) * 0.5f), Mathf.Floor((screenHeight - h) * 0.5f), w, h);
        }

        /// <summary>
        /// Ekran pikselini (sol alt köşe 0) düşük çözünürlüklü görüntünün pikseline çevirir. Nokta görüntünün
        /// dışındaysa false döner.
        /// </summary>
        public static bool ScreenToTarget(Rect viewRect, int width, int height, Vector2 screen, out Vector2 target)
        {
            target = default;
            if (viewRect.width <= 0f || viewRect.height <= 0f || !viewRect.Contains(screen))
            {
                return false;
            }
            target = new Vector2(
                (screen.x - viewRect.x) / viewRect.width * width,
                (screen.y - viewRect.y) / viewRect.height * height);
            return true;
        }

        /// <summary>Ortografik kamerada bir hedef pikselinin dünyadaki boyu.</summary>
        public static float TexelWorldSize(float orthographicSize, int targetHeight)
        {
            return targetHeight > 0 ? 2f * orthographicSize / targetHeight : 0f;
        }

        /// <summary>
        /// Kamera konumunu, kameranın kendi sağ ve yukarı eksenlerinde piksel adımına yuvarlar. Böylece kamera
        /// kayarken desenler ve kenarlar titremez. Bakış yönündeki bileşen değişmez.
        /// </summary>
        public static Vector3 SnapToTexel(Vector3 position, Quaternion rotation, float texel)
        {
            if (!(texel > 0f))
            {
                return position;
            }
            Vector3 right = rotation * Vector3.right;
            Vector3 up = rotation * Vector3.up;
            Vector3 forward = rotation * Vector3.forward;
            float x = Mathf.Round(Vector3.Dot(position, right) / texel) * texel;
            float y = Mathf.Round(Vector3.Dot(position, up) / texel) * texel;
            float z = Vector3.Dot(position, forward);
            return right * x + up * y + forward * z;
        }
    }
}

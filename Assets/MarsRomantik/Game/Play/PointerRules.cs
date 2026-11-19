using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>Bir karedeki fare girdisinin karşılığı olan oyuncu eylemi.</summary>
    public enum PointerAction
    {
        None = 0,
        Rotate = 1,
        Place = 2,
    }

    /// <summary>
    /// Fare tuşlarının hangi eyleme çevrileceğini söyler. Oyun kuralı değildir; girdinin nasıl
    /// yorumlanacağıdır. Sahneden bağımsız olduğu için test edilebilir.
    /// </summary>
    public static class PointerRules
    {
        /// <summary>
        /// Sağ tık döndürür, sol tık yerleştirir. Orta tuş basılıyken (kamera sürükleniyor) hiçbir
        /// şey yapılmaz. Aynı karede iki tuşa da basıldıysa yalnızca döndürülür. Yerleştirme, önceki
        /// yerleştirmeden sonra imleç oynamadıysa (<paramref name="armed"/> false) kabul edilmez.
        /// </summary>
        public static PointerAction Decide(bool rightPressed, bool leftPressed, bool middleHeld, bool armed)
        {
            if (middleHeld)
            {
                return PointerAction.None;
            }
            if (rightPressed)
            {
                return PointerAction.Rotate;
            }
            return leftPressed && armed ? PointerAction.Place : PointerAction.None;
        }

        /// <summary>
        /// Sol tuşla sürükleme eşiği (ekran pikseli): basılı tuşla bu kadar oynayan imleç gezegeni çevirir; bırakınca karo
        /// konmaz. Daha az oynayan bırakış tıklamadır (Ege, 2026-11-19: polish turu).
        /// </summary>
        public const float DragPixels = 6f;

        /// <summary>Sol tuşla yapılan hareket tıklama mı (sürükleme eşiğini aşmadı).</summary>
        public static bool IsClick(Vector2 pressed, Vector2 released) => !HasMovedEnough(released, pressed, DragPixels);

        /// <summary>İmleç son yerleştirmeden bu yana en az verilen piksel kadar oynadı mı.</summary>
        public static bool HasMovedEnough(Vector2 current, Vector2 last, float pixels)
        {
            return (current - last).sqrMagnitude >= pixels * pixels;
        }
    }
}

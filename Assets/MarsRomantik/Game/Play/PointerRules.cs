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

        /// <summary>İmleç son yerleştirmeden bu yana en az verilen piksel kadar oynadı mı.</summary>
        public static bool HasMovedEnough(Vector2 current, Vector2 last, float pixels)
        {
            return (current - last).sqrMagnitude >= pixels * pixels;
        }
    }
}

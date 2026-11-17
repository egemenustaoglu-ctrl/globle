namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Klavye ve tekerlekle döndürme (UX turu): Q saat yönünün tersine, E saat yönüne; Shift basılıyken tekerlek
    /// döndürür (yukarı saat yönü, aşağı tersi). Shift'siz tekerlek kameranın yakınlaştırmasıdır. Sahneden bağımsız,
    /// test edilebilir. E menüdeyken "oyunu bitir" kısayoludur; menü açıkken el girdisi zaten kapalıdır.
    /// </summary>
    public static class RotationInput
    {
        /// <summary>
        /// Bu karedeki dönüş adımı: +1 saat yönü, −1 tersi, 0 yok. İki tuş birden basılırsa birbirini götürür.
        /// <paramref name="wheelSteps"/> <see cref="AccumulateWheel"/>'in verdiği tekerlek adımıdır.
        /// </summary>
        public static int Decide(bool counterClockwiseKey, bool clockwiseKey, int wheelSteps)
        {
            int steps = (clockwiseKey ? 1 : 0) - (counterClockwiseKey ? 1 : 0) + wheelSteps;
            return System.Math.Max(-1, System.Math.Min(1, steps));
        }

        /// <summary>
        /// Shift + tekerlek kaymasını biriktirir; bir tam çentik (1) dolunca bir adım verir (konsey: dokunmatik yüzey ve
        /// serbest dönen tekerlek bir kaydırmayı birçok kareye yayar, her kare ayrı dönüş sayılmasın). Shift bırakılınca
        /// birikim sıfırlanır. macOS Shift + tekerleği yatay kaydırma olarak verir: dikey yoksa yatay okunur.
        /// </summary>
        public static int AccumulateWheel(ref float accumulated, bool shiftHeld, float scrollY, float scrollX)
        {
            if (!shiftHeld)
            {
                accumulated = 0f;
                return 0;
            }
            float delta = System.Math.Abs(scrollY) > 0.001f ? scrollY : scrollX;
            if (float.IsNaN(delta))
            {
                return 0;
            }
            accumulated = System.Math.Max(-1f, System.Math.Min(1f, accumulated + delta));
            if (accumulated >= 1f)
            {
                accumulated = 0f;
                return 1;
            }
            if (accumulated <= -1f)
            {
                accumulated = 0f;
                return -1;
            }
            return 0;
        }

        /// <summary>Tekerlek bu karede kamerayı yakınlaştırmalı mı (Shift basılıyken döndürür, yakınlaştırmaz).</summary>
        public static bool WheelZooms(bool shiftHeld) => WheelZooms(shiftHeld, false);

        /// <summary>
        /// Ayar dahil (Ayarlar → Tekerlek): "Tekerlek döndürür" açıkken tekerlek döndürür, Shift ile yakınlaştırır; kapalıyken
        /// tersi. Döndürme etkinse <see cref="AccumulateWheel"/>'e true verilir.
        /// </summary>
        public static bool WheelZooms(bool shiftHeld, bool wheelRotates) => shiftHeld == wheelRotates;
    }
}
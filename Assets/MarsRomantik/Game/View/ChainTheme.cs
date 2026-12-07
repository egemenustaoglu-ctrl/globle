using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Gezegen zincirinin temaları (Ege, 2026-12-07: "arkaplan rengi falan da farklı olsun, tematik olarak havası değişsin"):
    /// zemin, boş gezegen, gezegen çizgileri ve soluk renk. Karo renkleri aynı kalır (oyunun dili değişmesin).
    /// </summary>
    public static class ChainTheme
    {
        private static readonly int[,] Colors =
        {
            // zemin,   gezegen,  çizgi,    soluk
            { 0xF8EEE8, 0xE6C2B2, 0xD4A491, 0xF0DDD3 }, // şeftali şafak
            { 0xECF6F1, 0xAFD7C5, 0x8BBFA9, 0xD9EDE4 }, // nane
            { 0xF4EAF2, 0xD4B4D1, 0xBC96B9, 0xEAD9E8 }, // gül akşamı
            { 0xEAF1FA, 0xB2C9E8, 0x8FAAD7, 0xD8E4F3 }, // gökyüzü
            { 0xF7F2E4, 0xDCCEA4, 0xC4B27D, 0xEDE5CC }, // kum
        };

        /// <summary>Şu an uygulanmış tema; varsayılan renklerdeyse −1.</summary>
        public static int Current { get; private set; } = -1;

        /// <summary>Temanın zemin rengi (testler ve önizleme).</summary>
        public static Color BackgroundOf(int theme) => BauhausPalette.Hex(Colors[Wrap(theme), 0]);

        /// <summary>Temanın boş gezegen rengi.</summary>
        public static Color PlanetOf(int theme) => BauhausPalette.Hex(Colors[Wrap(theme), 1]);

        /// <summary>
        /// Temayı paletin alanlarına yazar; <paramref name="theme"/> &lt; 0 ise varsayılan (lavanta) renklere döner.
        /// Malzemelere ve kameralara yazmak çağıranın işidir (<see cref="BauhausPalette.Apply"/>).
        /// </summary>
        public static void Set(int theme)
        {
            BauhausPalette.Restore();
            Current = theme < 0 ? -1 : Wrap(theme);
            if (Current < 0)
            {
                return;
            }
            BauhausPalette.Background = BauhausPalette.Hex(Colors[Current, 0]);
            BauhausPalette.Planet = BauhausPalette.Hex(Colors[Current, 1]);
            BauhausPalette.Grid = BauhausPalette.Hex(Colors[Current, 2]);
            BauhausPalette.Muted = BauhausPalette.Hex(Colors[Current, 3]);
        }

        private static int Wrap(int theme) => ((theme % Colors.GetLength(0)) + Colors.GetLength(0)) % Colors.GetLength(0);
    }
}

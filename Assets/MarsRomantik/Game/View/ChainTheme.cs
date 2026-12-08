using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Seviye ve zincir temaları (Ege, 2026-12-07: "arkaplan rengi falan da farklı olsun"; 2026-12-08: "her bölümde gezegen
    /// rengi ve arkaplan farklı; mor, turuncu, yeşil, mavi, kırmızı"): zemin, boş gezegen, gezegen çizgileri ve soluk renk.
    /// Karo renkleri aynı kalır (oyunun dili değişmesin); gezegen tonları karonun aynı renginden koyu ve griye çalar, renkli
    /// karo boş gezegenin üstünde seçilsin.
    /// </summary>
    public static class ChainTheme
    {
        private static readonly int[,] Colors =
        {
            // zemin,   gezegen,  çizgi,    soluk
            { 0xF4F0F7, 0xBDB6DA, 0xA59DCB, 0xE2DCEB }, // mor (varsayılan lavanta)
            { 0xFBF1E7, 0xE3B48E, 0xCC946A, 0xF4DDC8 }, // turuncu
            { 0xEDF5EF, 0x95B89D, 0x79A083, 0xD6E8DA }, // yeşil
            { 0xECF1FA, 0xA4B5D8, 0x8598C4, 0xD7E0F1 }, // mavi
            { 0xFAEEEE, 0xCE9A9E, 0xB57C81, 0xF0D8D9 }, // kırmızı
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

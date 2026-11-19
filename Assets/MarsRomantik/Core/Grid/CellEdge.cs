using System;

namespace MarsRomantik.Core.Grid
{
    /// <summary>
    /// Kahire beşgeninin beş kenarı, hücrenin kendi düzleminde dışarıdan bakınca saat yönünde: 0 kısa taban (hücrenin
    /// "güneyi"), 1 sol alt, 2 sol üst, 3 sağ üst, 4 sağ alt. Sayısal değer kenar indeksidir.
    /// </summary>
    public enum CellEdge
    {
        Base = 0,
        LowerLeft = 1,
        UpperLeft = 2,
        UpperRight = 3,
        LowerRight = 4,
    }

    /// <summary>Kenar indeksleri ve Kahire karşı kenar tablosu.</summary>
    public static class CellEdges
    {
        /// <summary>Bir beşgendeki kenar sayısı.</summary>
        public const int Count = 5;

        // Komşunun bu hücreye bakan kenarı: her hücrede aynı sabit (0↔0, 1↔2, 3↔4).
        private static readonly int[] Back = { 0, 2, 1, 4, 3 };

        /// <summary>Komşunun bu kenara bakan kenarı (karşı kenar): 0↔0, 1↔2, 3↔4. Her hücrede aynıdır.</summary>
        public static CellEdge Opposite(CellEdge edge)
        {
            return (CellEdge)Back[Index(edge)];
        }

        /// <summary>İki kenar bitişik mi: i ile (i + 1) % 5. Kenar 4 ile 0 bitişiktir.</summary>
        public static bool AreAdjacent(CellEdge a, CellEdge b)
        {
            int diff = (Index(a) - Index(b) + Count) % Count;
            return diff == 1 || diff == Count - 1;
        }

        /// <summary>
        /// Kenarı saat yönünde <paramref name="steps"/> adım kaydırır (karo döndürme: içerik bir kenar kayar; beşgenin dönme
        /// simetrisi yoktur, şekil yerinde kalır). Negatif adım saat yönünün tersidir.
        /// </summary>
        public static CellEdge RotateClockwise(CellEdge edge, int steps)
        {
            int index = (Index(edge) + steps % Count + Count) % Count;
            return (CellEdge)index;
        }

        /// <summary>Tamsayı indeksi doğrulayarak kenara çevirir.</summary>
        public static CellEdge FromIndex(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "Kenar indeksi 0 ile 4 arasında olmalı.");
            }
            return (CellEdge)index;
        }

        private static int Index(CellEdge edge)
        {
            int index = (int)edge;
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(edge), edge, "Geçersiz kenar.");
            }
            return index;
        }
    }
}

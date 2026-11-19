using System;

namespace MarsRomantik.Core.Grid
{
    /// <summary>
    /// Kahire beşgeninin beş kenarı, hücrenin kendi yöneliminde yukarıdan bakınca saat yönünde. K = 0 yöneliminde:
    /// 0 kısa taban (güney), 1 sol alt, 2 sol üst, 3 sağ üst, 4 sağ alt. Diğer yönelimlerde aynı kenarlar 90°·K döner.
    /// Sayısal değer kenar indeksidir.
    /// </summary>
    public enum CellEdge
    {
        Base = 0,
        LowerLeft = 1,
        UpperLeft = 2,
        UpperRight = 3,
        LowerRight = 4,
    }

    /// <summary>Kenar indeksleri ve Kahire komşuluk tablosu.</summary>
    public static class CellEdges
    {
        /// <summary>Bir beşgendeki kenar sayısı.</summary>
        public const int Count = 5;

        // Komşunun bu hücreye bakan kenarı: yönelimden bağımsız sabit (0↔0, 1↔2, 3↔4).
        private static readonly int[] Back = { 0, 2, 1, 4, 3 };

        // [K, kenar] → (dX, dY, komşunun K'sı). claude/Arastirma/kahire-hesap/Lattice.cs ile hesaplandı.
        private static readonly (int dx, int dy, int k)[,] Steps =
        {
            { (0, -1, 2), (-1, -1, 3), (-1, 0, 1), (-1, 0, 3), (0, 0, 1) }, // K = 0
            { (0, 0, 3), (1, 0, 0), (0, -1, 2), (0, 0, 0), (0, 0, 2) },     // K = 1
            { (0, 1, 0), (0, 1, 1), (0, 0, 3), (0, 0, 1), (-1, 0, 3) },     // K = 2
            { (0, 0, 1), (0, 0, 2), (1, 1, 0), (1, 0, 2), (1, 0, 0) },      // K = 3
        };

        /// <summary>K yönelimli hücrenin kenarının karşısındaki komşuya adım: kafes farkı ve komşunun yönelimi.</summary>
        public static (int dx, int dy, int k) NeighborStep(int k, CellEdge edge)
        {
            return Steps[k, Index(edge)];
        }

        /// <summary>Komşunun bu kenara bakan kenarı (karşı kenar): 0↔0, 1↔2, 3↔4. Yönelimden bağımsızdır.</summary>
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

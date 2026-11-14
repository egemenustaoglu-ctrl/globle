using System;

namespace MarsRomantik.Core.Hex
{
    /// <summary>
    /// Sivri uçlu altıgenin altı kenarı, saat yönünde. Sayısal değer kenar indeksidir
    /// (Proje Planı 3.4).
    /// </summary>
    public enum HexDirection
    {
        East = 0,
        SouthEast = 1,
        SouthWest = 2,
        West = 3,
        NorthWest = 4,
        NorthEast = 5,
    }

    /// <summary>Kenar indeksleri üzerindeki sözleşme işlemleri.</summary>
    public static class HexDirections
    {
        /// <summary>Bir altıgendeki kenar sayısı.</summary>
        public const int Count = 6;

        private static readonly HexCoord[] Offsets =
        {
            new HexCoord(+1, 0),  // 0 Doğu
            new HexCoord(0, +1),  // 1 Güneydoğu
            new HexCoord(-1, +1), // 2 Güneybatı
            new HexCoord(-1, 0),  // 3 Batı
            new HexCoord(0, -1),  // 4 Kuzeybatı
            new HexCoord(+1, -1), // 5 Kuzeydoğu
        };

        /// <summary>Bu yöndeki komşunun (dq, dr) farkı.</summary>
        public static HexCoord Offset(HexDirection direction)
        {
            return Offsets[Index(direction)];
        }

        /// <summary>Karşı kenar: (i + 3) % 6.</summary>
        public static HexDirection Opposite(HexDirection direction)
        {
            return (HexDirection)((Index(direction) + 3) % Count);
        }

        /// <summary>İki kenar bitişik mi: i ile (i + 1) % 6. Kenar 5 ile 0 bitişiktir.</summary>
        public static bool AreAdjacent(HexDirection a, HexDirection b)
        {
            int diff = (Index(a) - Index(b) + Count) % Count;
            return diff == 1 || diff == Count - 1;
        }

        /// <summary>
        /// Yönü saat yönünde <paramref name="steps"/> adım (her adım 60°) çevirir. Negatif adım saat yönünün tersidir.
        /// Karo döndürmede i indeksindeki kenar (i + 1) % 6'ya taşınır.
        /// </summary>
        public static HexDirection RotateClockwise(HexDirection direction, int steps)
        {
            int index = (Index(direction) + steps % Count + Count) % Count;
            return (HexDirection)index;
        }

        /// <summary>Tamsayı indeksi doğrulayarak yöne çevirir.</summary>
        public static HexDirection FromIndex(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "Kenar indeksi 0 ile 5 arasında olmalı.");
            }
            return (HexDirection)index;
        }

        private static int Index(HexDirection direction)
        {
            int index = (int)direction;
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(direction), direction, "Geçersiz yön.");
            }
            return index;
        }
    }
}

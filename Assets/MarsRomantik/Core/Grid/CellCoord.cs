using System;

namespace MarsRomantik.Core.Grid
{
    /// <summary>
    /// Gezegendeki bir hücre (Ege'nin kararı, 2026-11-19: Kahire beşgenleriyle kaplı küre). Hücre, gezegenin boyu
    /// (<see cref="Planet.Size"/>) ve gezegendeki indeksiyle tanınır. Değer tipidir; sözlük anahtarı olarak
    /// kullanılabilir. Komşuluk <see cref="Grid.Planet"/>'in tablosundan gelir.
    /// </summary>
    public readonly struct CellCoord : IEquatable<CellCoord>, IComparable<CellCoord>
    {
        /// <summary>Varsayılan gezegenin başlangıç hücresi (indeks 0).</summary>
        public static readonly CellCoord Origin = new CellCoord(Planet.DefaultSize, 0);

        /// <summary>Gezegenin boyu (küp yüzünün bölünmesi).</summary>
        public readonly int PlanetSize;

        /// <summary>Hücrenin gezegendeki indeksi.</summary>
        public readonly int Index;

        public CellCoord(int planetSize, int index)
        {
            if (!Planet.IsValidSize(planetSize))
            {
                throw new ArgumentOutOfRangeException(nameof(planetSize), planetSize, "Gezegen boyu 1 ile 6 arasında olmalı.");
            }
            if (index < 0 || index >= Planet.CellCountFor(planetSize))
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "Hücre indeksi gezegenin dışında.");
            }
            PlanetSize = planetSize;
            Index = index;
        }

        /// <summary>Hücrenin gezegeni.</summary>
        public Planet Planet => Planet.Get(PlanetSize);

        /// <summary>Verilen kenarın karşısındaki komşu hücre.</summary>
        public CellCoord Neighbor(CellEdge edge)
        {
            return new CellCoord(PlanetSize, Planet.Neighbor(Index, (int)edge), true);
        }

        // Doğrulamasız kurucu: gezegen tablosundan gelen indeks zaten geçerlidir.
        private CellCoord(int planetSize, int index, bool trusted)
        {
            PlanetSize = planetSize;
            Index = index;
        }

        /// <summary>Beş komşu, kenar indeksi sırasıyla.</summary>
        public CellCoord[] Neighbors()
        {
            var result = new CellCoord[CellEdges.Count];
            for (int i = 0; i < CellEdges.Count; i++)
            {
                result[i] = Neighbor((CellEdge)i);
            }
            return result;
        }

        public static bool operator ==(CellCoord a, CellCoord b) => a.PlanetSize == b.PlanetSize && a.Index == b.Index;
        public static bool operator !=(CellCoord a, CellCoord b) => !(a == b);

        public bool Equals(CellCoord other) => this == other;
        public override bool Equals(object obj) => obj is CellCoord other && this == other;

        /// <summary>Kararlı sıra (gezegen boyu, sonra indeks): sözlük dolaşma sırasına güvenilmeyen yerlerde.</summary>
        public int CompareTo(CellCoord other)
        {
            if (PlanetSize != other.PlanetSize) return PlanetSize.CompareTo(other.PlanetSize);
            return Index.CompareTo(other.Index);
        }

        /// <summary>Deterministik hash: süreçten sürece değişmez.</summary>
        public override int GetHashCode()
        {
            unchecked
            {
                return PlanetSize * 100003 + Index;
            }
        }

        public override string ToString() => $"#{Index}";
    }
}

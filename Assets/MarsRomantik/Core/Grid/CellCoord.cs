using System;

namespace MarsRomantik.Core.Grid
{
    /// <summary>
    /// Kahire beşgen döşemesinde bir hücre (Ege'nin kararı, 2026-11-19; claude/Arastirma/2026-11-18-kahire-besgen.md).
    /// Döşeme kare bir kafestir: her kafes hücresinde dört beşgen vardır. (X, Y) kafes hücresi, K (0–3) o hücredeki
    /// beşgen ve aynı zamanda yönelimi: K numaralı beşgen, K = 0'ın 90°·K saat yönünün tersine dönmüşüdür. Değer tipidir;
    /// sözlük anahtarı olarak kullanılabilir. Komşuluk <see cref="CellEdges"/>'teki sabit tablodan gelir.
    /// </summary>
    public readonly struct CellCoord : IEquatable<CellCoord>, IComparable<CellCoord>
    {
        /// <summary>Başlangıç hücresi (dünyanın orijininde).</summary>
        public static readonly CellCoord Origin = new CellCoord(0, 0, 0);

        /// <summary>Hücrenin yönelim sayısı (bir kafes hücresindeki beşgen sayısı).</summary>
        public const int Orientations = 4;

        public readonly int X;
        public readonly int Y;
        public readonly int K;

        public CellCoord(int x, int y, int k)
        {
            if (k < 0 || k >= Orientations)
            {
                throw new ArgumentOutOfRangeException(nameof(k), k, "Yönelim 0 ile 3 arasında olmalı.");
            }
            X = x;
            Y = y;
            K = k;
        }

        /// <summary>Verilen kenarın karşısındaki komşu hücre.</summary>
        public CellCoord Neighbor(CellEdge edge)
        {
            (int dx, int dy, int k) = CellEdges.NeighborStep(K, edge);
            return new CellCoord(X + dx, Y + dy, k);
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

        public static bool operator ==(CellCoord a, CellCoord b) => a.X == b.X && a.Y == b.Y && a.K == b.K;
        public static bool operator !=(CellCoord a, CellCoord b) => !(a == b);

        public bool Equals(CellCoord other) => this == other;
        public override bool Equals(object obj) => obj is CellCoord other && this == other;

        /// <summary>Kararlı sıra (X, sonra Y, sonra K): sözlük dolaşma sırasına güvenilmeyen yerlerde.</summary>
        public int CompareTo(CellCoord other)
        {
            if (X != other.X) return X.CompareTo(other.X);
            if (Y != other.Y) return Y.CompareTo(other.Y);
            return K.CompareTo(other.K);
        }

        /// <summary>
        /// Deterministik hash: süreçten sürece değişmez. Yine de HashSet/Dictionary dolaşma sırası ekleme/silme geçmişine
        /// bağlıdır; çekirdek bu sıraya güvenmez (sıranın önemli olduğu yerde <see cref="CompareTo"/> ile sıralanır).
        /// </summary>
        public override int GetHashCode()
        {
            unchecked
            {
                return (X * 486187739 + Y) * 4 + K;
            }
        }

        public override string ToString() => $"({X}, {Y}, {K})";
    }
}

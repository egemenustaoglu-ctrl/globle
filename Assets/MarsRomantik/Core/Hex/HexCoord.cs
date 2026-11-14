using System;

namespace MarsRomantik.Core.Hex
{
    /// <summary>
    /// Eksenel (q, r) altıgen koordinatı. Değer tipidir; sözlük anahtarı olarak kullanılabilir.
    /// r ekranda aşağı doğru artar (Proje Planı 3.4).
    /// </summary>
    public readonly struct HexCoord : IEquatable<HexCoord>
    {
        public static readonly HexCoord Origin = new HexCoord(0, 0);

        public readonly int Q;
        public readonly int R;

        public HexCoord(int q, int r)
        {
            Q = q;
            R = r;
        }

        /// <summary>Küp koordinatının üçüncü ekseni: q + r + s = 0.</summary>
        public int S => -Q - R;

        /// <summary>Verilen yöndeki komşu hücre.</summary>
        public HexCoord Neighbor(HexDirection direction)
        {
            return this + HexDirections.Offset(direction);
        }

        /// <summary>Altı komşu, kenar indeksi sırasıyla (0 Doğu … 5 Kuzeydoğu).</summary>
        public HexCoord[] Neighbors()
        {
            var result = new HexCoord[HexDirections.Count];
            for (int i = 0; i < HexDirections.Count; i++)
            {
                result[i] = Neighbor((HexDirection)i);
            }
            return result;
        }

        public static HexCoord operator +(HexCoord a, HexCoord b) => new HexCoord(a.Q + b.Q, a.R + b.R);
        public static HexCoord operator -(HexCoord a, HexCoord b) => new HexCoord(a.Q - b.Q, a.R - b.R);
        public static bool operator ==(HexCoord a, HexCoord b) => a.Q == b.Q && a.R == b.R;
        public static bool operator !=(HexCoord a, HexCoord b) => !(a == b);

        public bool Equals(HexCoord other) => this == other;
        public override bool Equals(object obj) => obj is HexCoord other && this == other;

        /// <summary>
        /// Deterministik hash: süreçten sürece değişmez. Yine de HashSet/Dictionary dolaşma sırası
        /// ekleme/silme geçmişine ve çalışma zamanına bağlıdır; çekirdek bu sıraya güvenmez.
        /// Sıranın önemli olduğu yerde (ör. bot simülasyonu) sıralanmış kopya kullanılır.
        /// Koordinatlar int sınırına yaklaşırsa komşu hesabı taşar; oyunda bu uzaklığa ulaşılamaz.
        /// </summary>
        public override int GetHashCode()
        {
            unchecked
            {
                return Q * 486187739 + R;
            }
        }

        public override string ToString() => $"({Q}, {R})";
    }
}

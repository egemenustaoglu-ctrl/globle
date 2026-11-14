using System;
using System.Globalization;

namespace MarsRomantik.Core.Hex
{
    /// <summary>Harita düzlemindeki (XZ) bir nokta. Çekirdek Unity tiplerine bağlı kalmasın diye ayrı tiptir.</summary>
    public readonly struct WorldPoint
    {
        public readonly double X;
        public readonly double Z;

        public WorldPoint(double x, double z)
        {
            X = x;
            Z = z;
        }

        public bool IsFinite => !double.IsNaN(X) && !double.IsInfinity(X) && !double.IsNaN(Z) && !double.IsInfinity(Z);

        public override string ToString() =>
            string.Format(CultureInfo.InvariantCulture, "({0:0.###}, {1:0.###})", X, Z);
    }

    /// <summary>
    /// Hücre ↔ dünya konumu dönüşümü. Sivri uçlu altıgen, harita XZ düzleminde, ekranın yukarısı +Z.
    /// Hücre merkezi: x = boyut · √3 · (q + r/2), z = −boyut · 1,5 · r (Proje Planı 3.4).
    /// Boyut, merkezden köşeye uzaklıktır.
    /// </summary>
    public readonly struct HexLayout
    {
        private static readonly double Sqrt3 = Math.Sqrt(3.0);

        /// <summary>Dönüştürülebilecek en büyük koordinat büyüklüğü; ötesi int taşması riskidir.</summary>
        private const double MaxCoordinate = 1_000_000_000.0;

        public readonly double Size;

        public HexLayout(double size)
        {
            if (!(size > 0.0) || double.IsInfinity(size))
            {
                throw new ArgumentOutOfRangeException(nameof(size), size, "Altıgen boyutu pozitif ve sonlu olmalı.");
            }
            Size = size;
        }

        /// <summary>Hücrenin merkezinin dünya konumu.</summary>
        public WorldPoint CellToWorld(HexCoord cell)
        {
            EnsureValid();
            double x = Size * Sqrt3 * (cell.Q + cell.R / 2.0);
            double z = -Size * 1.5 * cell.R;
            return new WorldPoint(x, z);
        }

        /// <summary>
        /// Dünya noktasını içeren hücre (en yakın hücre merkezi). Nokta sonlu değilse ya da
        /// dönüştürülemeyecek kadar uzaktaysa ArgumentException fırlatır; fare girdisi için TryWorldToCell kullanılmalı.
        /// </summary>
        public HexCoord WorldToCell(WorldPoint point)
        {
            if (!TryWorldToCell(point, out var cell))
            {
                throw new ArgumentException($"Dünya noktası hücreye çevrilemez: {point}", nameof(point));
            }
            return cell;
        }

        /// <summary>
        /// Dünya noktasını hücreye çevirmeyi dener. Nokta NaN ya da sonsuzsa veya koordinat aralığı dışındaysa false döner.
        /// Tam kenar ya da köşe üzerindeki nokta komşu hücrelerden birine, her çağrıda aynı sonuçla düşer.
        /// </summary>
        public bool TryWorldToCell(WorldPoint point, out HexCoord cell)
        {
            EnsureValid();
            cell = default;
            if (!point.IsFinite)
            {
                return false;
            }

            double r = -point.Z / (1.5 * Size);
            double q = point.X / (Sqrt3 * Size) - r / 2.0;
            if (Math.Abs(q) > MaxCoordinate || Math.Abs(r) > MaxCoordinate)
            {
                return false;
            }

            cell = Round(q, r);
            return true;
        }

        private void EnsureValid()
        {
            if (!(Size > 0.0))
            {
                throw new InvalidOperationException("HexLayout kurucuyla, pozitif bir boyutla oluşturulmalı (default kullanılamaz).");
            }
        }

        /// <summary>Kesirli eksenel koordinatı küp yuvarlamasıyla en yakın hücreye çevirir.</summary>
        private static HexCoord Round(double fq, double fr)
        {
            double fs = -fq - fr;

            // Floor(x + 0.5): tam yarıda her yerde aynı yöne yuvarlar (işarete bağlı değil).
            double q = Math.Floor(fq + 0.5);
            double r = Math.Floor(fr + 0.5);
            double s = Math.Floor(fs + 0.5);

            double dq = Math.Abs(q - fq);
            double dr = Math.Abs(r - fr);
            double ds = Math.Abs(s - fs);

            if (dq > dr && dq > ds)
            {
                q = -r - s;
            }
            else if (dr > ds)
            {
                r = -q - s;
            }

            return new HexCoord((int)q, (int)r);
        }
    }
}

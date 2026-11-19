using System;
using System.Globalization;

namespace MarsRomantik.Core.Grid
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
    /// Hücre ↔ dünya konumu (Kahire beşgeni, kar kare duali biçimi: açılar 120°, 120°, 90°, 120°, 90°; dört uzun kenar ve
    /// √3−1 oranında kısa taban). Harita XZ düzleminde, ekranın yukarısı +Z. Boyut 1'de beşgenin alanı köşe yarıçapı 1 olan
    /// düzgün altıgeninkine eşittir (karolar eski altıgenle aynı büyüklükte). Kafes vektörleri a1 = (L, −L), a2 = (L, L);
    /// hücre merkezi X·a1 + Y·a2 + yönelimin ofseti.
    /// </summary>
    public readonly struct CellLayout
    {
        /// <summary>Dönüştürülebilecek en büyük koordinat büyüklüğü; ötesi int taşması riskidir.</summary>
        private const double MaxCoordinate = 1_000_000_000.0;

        /// <summary>Boyut 1'de kafes yarı köşegeni (L).</summary>
        public const double LatticeStep = 2.279507056954778;

        // Boyut 1'de her yönelimin merkez ofseti (Lattice.cs).
        private static readonly double[] OffsetX = { 0.0, 1.4640475385730953, 2.279507056954778, 3.094966575336461 };
        private static readonly double[] OffsetZ = { 0.0, -0.8154595183816826, 0.6485880201914128, -0.8154595183816826 };

        // Boyut 1'de K = 0 beşgeninin köşeleri, merkezine göre, köşe i = kenar i'nin başı (saat yönünde).
        private static readonly double[] CornerX;
        private static readonly double[] CornerZ;

        static CellLayout()
        {
            double b = (Math.Sqrt(3.0) - 1.0) / 2.0, c = Math.Sqrt(3.0) / 2.0, h = c + 0.5;
            // Saat yönünde: taban sağ ucu, taban sol ucu, sol 90° köşe, tepe, sağ 90° köşe.
            double[] x = { b, -b, -c, 0.0, c };
            double[] z = { 0.0, 0.0, c, h, c };
            double area = 0.0;
            for (int i = 0; i < 5; i++)
            {
                int n = (i + 1) % 5;
                area += x[i] * z[n] - x[n] * z[i];
            }
            area = Math.Abs(area) / 2.0;
            double scale = Math.Sqrt(3.0 * Math.Sqrt(3.0) / 2.0 / area);
            double cx = 0.0, cz = 0.0;
            for (int i = 0; i < 5; i++)
            {
                cx += x[i] / 5.0;
                cz += z[i] / 5.0;
            }
            CornerX = new double[5];
            CornerZ = new double[5];
            for (int i = 0; i < 5; i++)
            {
                CornerX[i] = (x[i] - cx) * scale;
                CornerZ[i] = (z[i] - cz) * scale;
            }
        }

        public readonly double Size;

        public CellLayout(double size)
        {
            if (!(size > 0.0) || double.IsInfinity(size))
            {
                throw new ArgumentOutOfRangeException(nameof(size), size, "Hücre boyutu pozitif ve sonlu olmalı.");
            }
            Size = size;
        }

        /// <summary>Hücrenin merkezinin (köşelerin ortalaması) dünya konumu.</summary>
        public WorldPoint CellToWorld(CellCoord cell)
        {
            EnsureValid();
            double x = (cell.X + cell.Y) * LatticeStep + OffsetX[cell.K];
            double z = (cell.Y - cell.X) * LatticeStep + OffsetZ[cell.K];
            return new WorldPoint(x * Size, z * Size);
        }

        /// <summary>K yönelimli hücrenin i. köşesinin merkezine göre konumu (boyut 1). Köşe i, kenar i'nin başıdır.</summary>
        public static WorldPoint LocalCorner(int k, int cornerIndex)
        {
            if (cornerIndex < 0 || cornerIndex >= CellEdges.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(cornerIndex), cornerIndex, "Köşe indeksi 0 ile 4 arasında olmalı.");
            }
            double x = CornerX[cornerIndex], z = CornerZ[cornerIndex];
            switch (k)
            {
                case 0: return new WorldPoint(x, z);
                case 1: return new WorldPoint(-z, x);
                case 2: return new WorldPoint(-x, -z);
                case 3: return new WorldPoint(z, -x);
                default: throw new ArgumentOutOfRangeException(nameof(k), k, "Yönelim 0 ile 3 arasında olmalı.");
            }
        }

        /// <summary>Hücrenin i. köşesinin dünya konumu (düzenli, titretilmemiş).</summary>
        public WorldPoint Corner(CellCoord cell, int cornerIndex)
        {
            WorldPoint center = CellToWorld(cell);
            WorldPoint local = LocalCorner(cell.K, cornerIndex);
            return new WorldPoint(center.X + local.X * Size, center.Z + local.Z * Size);
        }

        /// <summary>
        /// Dünya noktasını içeren hücre. Nokta sonlu değilse ya da dönüştürülemeyecek kadar uzaktaysa ArgumentException
        /// fırlatır; fare girdisi için TryWorldToCell kullanılmalı.
        /// </summary>
        public CellCoord WorldToCell(WorldPoint point)
        {
            if (!TryWorldToCell(point, out var cell))
            {
                throw new ArgumentException($"Dünya noktası hücreye çevrilemez: {point}", nameof(point));
            }
            return cell;
        }

        /// <summary>
        /// Dünya noktasını içeren hücreyi bulur: noktanın kafes hücresi ve çevresindeki adaylar arasında noktayı içeren beşgen;
        /// hiçbiri içermezse (yuvarlama, tam kenar) sınırına en yakın aday. Kenar üstündeki nokta her çağrıda aynı hücreye
        /// düşer. Nokta NaN ya da sonsuzsa veya koordinat aralığı dışındaysa false döner.
        /// </summary>
        public bool TryWorldToCell(WorldPoint point, out CellCoord cell)
        {
            EnsureValid();
            cell = default;
            if (!point.IsFinite)
            {
                return false;
            }
            double px = point.X / Size, pz = point.Z / Size;
            // Kafes koordinatı: x = (X+Y)·L, z = (Y−X)·L → X = (x − z)/(2L), Y = (x + z)/(2L).
            double fx = (px - pz) / (2.0 * LatticeStep);
            double fy = (px + pz) / (2.0 * LatticeStep);
            if (Math.Abs(fx) > MaxCoordinate || Math.Abs(fy) > MaxCoordinate)
            {
                return false;
            }
            int bx = (int)Math.Floor(fx), by = (int)Math.Floor(fy);
            double best = double.PositiveInfinity;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int k = 0; k < CellCoord.Orientations; k++)
                    {
                        var candidate = new CellCoord(bx + dx, by + dy, k);
                        double outside = OutsideDistance(candidate, point);
                        if (outside < best)
                        {
                            best = outside;
                            cell = candidate;
                        }
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Noktanın düzenli hücre çokgenine göre konumu: içerideyse ≤ 0 (en yakın kenara uzaklığın eksisi), dışarıdaysa en
        /// çok aşılan kenara olan dik uzaklık.
        /// </summary>
        public double OutsideDistance(CellCoord cell, WorldPoint point)
        {
            double worst = double.NegativeInfinity;
            WorldPoint first = Corner(cell, 0);
            WorldPoint previous = first;
            for (int i = 1; i <= CellEdges.Count; i++)
            {
                WorldPoint next = i == CellEdges.Count ? first : Corner(cell, i);
                // Köşeler saat yönünde: iç taraf her kenarın sağındadır (çapraz çarpım ≤ 0).
                double ex = next.X - previous.X;
                double ez = next.Z - previous.Z;
                double cross = ex * (point.Z - previous.Z) - ez * (point.X - previous.X);
                worst = Math.Max(worst, cross / Math.Sqrt(ex * ex + ez * ez));
                previous = next;
            }
            return worst;
        }

        private void EnsureValid()
        {
            if (!(Size > 0.0))
            {
                throw new InvalidOperationException("CellLayout kurucuyla, pozitif bir boyutla oluşturulmalı (default kullanılamaz).");
            }
        }
    }
}

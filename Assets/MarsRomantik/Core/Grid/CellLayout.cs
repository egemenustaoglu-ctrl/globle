using System;

namespace MarsRomantik.Core.Grid
{
    /// <summary>
    /// Hücre ↔ dünya konumu, gezegen üzerinde. Gezegenin merkezi dünyanın orijinidir. Hücre boyutu 1'de hücrelerin
    /// ortalama alanı köşe yarıçapı 1 olan düzgün altıgeninkine eşittir (karolar eski haritadakiyle aynı büyüklükte);
    /// gezegenin yarıçapı buna göre hücre sayısıyla büyür.
    /// <para>
    /// Her hücrenin kendi düzlemi vardır: yukarısı (yerel +Y) dışa bakan normal, yerel +Z hücrenin tabanından tepesine,
    /// yerel +X = Y × Z. Karo mesh'leri bu düzlemde kurulur (köşeler <see cref="LocalCorner"/>).
    /// </para>
    /// </summary>
    public readonly struct CellLayout
    {
        // Boyut 1'de altıgen alanı: 3√3/2.
        private static readonly double CellArea = 3.0 * Math.Sqrt(3.0) / 2.0;

        public readonly double Size;
        private readonly int _planetSize;

        public CellLayout(Planet planet, double size)
        {
            if (planet == null)
            {
                throw new ArgumentNullException(nameof(planet));
            }
            if (!(size > 0.0) || double.IsInfinity(size))
            {
                throw new ArgumentOutOfRangeException(nameof(size), size, "Hücre boyutu pozitif ve sonlu olmalı.");
            }
            Size = size;
            _planetSize = planet.Size;
        }

        /// <summary>Gezegen.</summary>
        public Planet Planet
        {
            get
            {
                if (_planetSize == 0)
                {
                    throw new InvalidOperationException("CellLayout kurucuyla oluşturulmalı (default kullanılamaz).");
                }
                return Planet.Get(_planetSize);
            }
        }

        /// <summary>Gezegenin dünya yarıçapı (köşeler bu küre üzerindedir).</summary>
        public double Radius => Math.Sqrt(Planet.CellCount * CellArea / (4.0 * Math.PI)) * Size;

        /// <summary>Hücre merkezinin (köşelerin ortalaması) dünya konumu.</summary>
        public Vec3 CellToWorld(CellCoord cell) => Planet.Center(cell.Index) * Radius;

        /// <summary>Hücrenin dışa bakan birim normali (yerel +Y).</summary>
        public Vec3 Normal(CellCoord cell) => Planet.Normal(cell.Index);

        /// <summary>Hücrenin yerel +Z yönü: tabandan tepeye, hücre düzleminde birim vektör.</summary>
        public Vec3 Forward(CellCoord cell)
        {
            Planet planet = Planet;
            Vec3 n = planet.Normal(cell.Index);
            Vec3 baseMid = (planet.Corner(cell.Index, 0) + planet.Corner(cell.Index, 1)) * 0.5;
            Vec3 d = baseMid - planet.Center(cell.Index);
            d = d - n * Vec3.Dot(d, n);
            return (d * -1.0).Normalized;
        }

        /// <summary>Hücrenin yerel +X yönü (Y × Z).</summary>
        public Vec3 Right(CellCoord cell) => Vec3.Cross(Normal(cell), Forward(cell));

        /// <summary>Hücrenin i. köşesinin hücre düzlemindeki konumu (x, z), boyut 1'e ölçekli. Köşe i, kenar i'nin başı.</summary>
        public (double x, double z) LocalCorner(CellCoord cell, int corner)
        {
            if (corner < 0 || corner >= CellEdges.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(corner), corner, "Köşe indeksi 0 ile 4 arasında olmalı.");
            }
            return ToLocal(cell, Planet.Corner(cell.Index, corner) * Radius, Size);
        }

        /// <summary>Hücrenin i. köşesinin dünya konumu.</summary>
        public Vec3 Corner(CellCoord cell, int corner) => Planet.Corner(cell.Index, corner) * Radius;

        /// <summary>Dünya noktasının hücre düzlemindeki yerel konumu (x, z), verilen ölçeğe bölünmüş.</summary>
        public (double x, double z) ToLocal(CellCoord cell, Vec3 world, double scale = 1.0)
        {
            Vec3 r = world - CellToWorld(cell);
            return (Vec3.Dot(r, Right(cell)) / scale, Vec3.Dot(r, Forward(cell)) / scale);
        }

        /// <summary>
        /// Işının gezegene ilk çarptığı yerdeki hücre. Işın gezegeni ıskalarsa, yön sonlu değilse false.
        /// </summary>
        public bool TryRayToCell(Vec3 origin, Vec3 direction, out CellCoord cell, out Vec3 hit)
        {
            cell = default;
            hit = default;
            if (!TryRaySphere(origin, direction, out hit))
            {
                return false;
            }
            return TryWorldToCell(hit, out cell);
        }

        /// <summary>Işının gezegen küresine ilk çarptığı nokta; ıskalarsa false.</summary>
        public bool TryRaySphere(Vec3 origin, Vec3 direction, out Vec3 hit)
        {
            hit = default;
            if (!origin.IsFinite || !direction.IsFinite || direction.Length == 0.0)
            {
                return false;
            }
            Vec3 d = direction.Normalized;
            double r = Radius;
            double b = Vec3.Dot(origin, d);
            double c = Vec3.Dot(origin, origin) - r * r;
            double disc = b * b - c;
            if (disc < 0.0)
            {
                return false;
            }
            double t = -b - Math.Sqrt(disc);
            if (t < 0.0)
            {
                t = -b + Math.Sqrt(disc);
                if (t < 0.0)
                {
                    return false;
                }
            }
            hit = origin + d * t;
            return true;
        }

        /// <summary>
        /// Gezegenin yüzeyindeki (ya da yakınındaki) noktayı içeren hücre: yönü en yakın hücre ve komşuları arasında noktayı
        /// içeren beşgen; hiçbiri içermezse sınırına en yakını. Nokta sonlu değilse ya da merkezdeyse false.
        /// </summary>
        public bool TryWorldToCell(Vec3 point, out CellCoord cell)
        {
            cell = default;
            if (!point.IsFinite || point.Length == 0.0)
            {
                return false;
            }
            Planet planet = Planet;
            Vec3 dir = point.Normalized;
            int best = 0;
            double bestDot = double.NegativeInfinity;
            for (int i = 0; i < planet.CellCount; i++)
            {
                double d = Vec3.Dot(planet.Normal(i), dir);
                if (d > bestDot)
                {
                    bestDot = d;
                    best = i;
                }
            }
            var nearest = new CellCoord(planet.Size, best);
            Vec3 onSurface = dir * Radius;
            cell = nearest;
            double bestOutside = OutsideDistance(nearest, onSurface);
            for (int e = 0; e < CellEdges.Count; e++)
            {
                CellCoord candidate = nearest.Neighbor((CellEdge)e);
                double outside = OutsideDistance(candidate, onSurface);
                if (outside < bestOutside || (outside == bestOutside && candidate.CompareTo(cell) < 0))
                {
                    bestOutside = outside;
                    cell = candidate;
                }
            }
            return true;
        }

        /// <summary>
        /// Noktanın hücre çokgenine göre konumu (hücre düzlemine izdüşümüyle, dünya biriminde): içerideyse ≤ 0, dışarıdaysa
        /// en çok aşılan kenara dik uzaklık.
        /// </summary>
        public double OutsideDistance(CellCoord cell, Vec3 point)
        {
            var p = ToLocal(cell, point);
            double worst = double.NegativeInfinity;
            var first = ToLocal(cell, Corner(cell, 0));
            var previous = first;
            for (int i = 1; i <= CellEdges.Count; i++)
            {
                var next = i == CellEdges.Count ? first : ToLocal(cell, Corner(cell, i));
                // Köşeler saat yönünde: iç taraf her kenarın sağındadır (çapraz çarpım ≤ 0).
                double ex = next.x - previous.x;
                double ez = next.z - previous.z;
                double cross = ex * (p.z - previous.z) - ez * (p.x - previous.x);
                worst = Math.Max(worst, cross / Math.Sqrt(ex * ex + ez * ez));
                previous = next;
            }
            return worst;
        }
    }
}

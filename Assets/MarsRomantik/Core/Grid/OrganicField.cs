using System;

namespace MarsRomantik.Core.Grid
{
    /// <summary>
    /// Organik Kahire alanı (Organik-Altigen-Arastirma.md, seçenek B: köşe-titretme; Kahire'ye uyarlandı, Ege 2026-11-19).
    /// Kurallar düzenli ızgarada kalır; yalnızca görüntü için her ızgara köşesi, kanonik kimliğinden (<see cref="CornerKey"/>)
    /// türeyen deterministik bir kaymayla <c>Jitter · Size</c> yarıçaplı bir diskin içine kaydırılır. Hücre hep beş
    /// kenarlıdır, merkezi kaymaz.
    /// <para>
    /// Köşe sırası görünüm sözleşmesiyle aynıdır: köşe i, kenar i'nin başıdır (hücrenin yöneliminde, yukarıdan bakınca saat
    /// yönünde). Köşenin dünya konumu yalnızca kanonik anahtarından hesaplanır; böylece köşeyi paylaşan 3 ya da 4 hücre aynı
    /// köşeyi bit düzeyinde aynı görür ve dikişte çatlak açılmaz.
    /// </para>
    /// <para>
    /// Kayma yalnızca tamsayı aritmetiğiyle üretilir (platformdan bağımsız). Kıvrım (<c>Bend</c>) varsa kenar ortaları
    /// içe/dışa itilir; hücre içbükey olabilir ama merkezden bakınca yıldız biçimli kalır.
    /// </para>
    /// </summary>
    public readonly struct OrganicField
    {
        /// <summary>İzin verilen en büyük titreme (boyuta oran).</summary>
        public const double MaxJitter = 0.2;

        /// <summary>Kayma bileşenlerinin tamsayı ölçeği (±Unit birim diske karşılık gelir).</summary>
        public const int Unit = 32767;

        private const int MaxTries = 16;

        /// <summary>İzin verilen en büyük kenar kıvrımı (boyuta oran).</summary>
        public const double MaxBend = 0.1;

        public OrganicField(CellLayout layout, uint seed, double jitter, double bend = 0.0)
        {
            if (!(layout.Size > 0.0))
            {
                throw new ArgumentException("CellLayout kurucuyla oluşturulmalı.", nameof(layout));
            }
            if (double.IsNaN(jitter) || jitter < 0.0 || jitter > MaxJitter)
            {
                throw new ArgumentOutOfRangeException(nameof(jitter), jitter, "Titreme 0 ile " + MaxJitter + " arasında olmalı.");
            }
            if (double.IsNaN(bend) || bend < 0.0 || bend > MaxBend)
            {
                throw new ArgumentOutOfRangeException(nameof(bend), bend, "Kıvrım 0 ile " + MaxBend + " arasında olmalı.");
            }
            Layout = layout;
            Seed = seed;
            Jitter = jitter;
            Bend = bend;
        }

        public CellLayout Layout { get; }

        /// <summary>Köşe kaymasının en büyük yarıçapı, hücre boyutuna oran olarak.</summary>
        public double Jitter { get; }

        /// <summary>
        /// Kenar kıvrımının en büyük genliği, hücre boyutuna oran olarak. 0 değilse her kenarın orta noktası, iki komşunun
        /// paylaştığı bir kaymayla kenar normali boyunca dışa ya da içe itilir; kenar iki parçalı olur.
        /// </summary>
        public double Bend { get; }

        /// <summary>Hücre düzenli beşgenden farklı mı (titreme ya da kıvrım var).</summary>
        public bool IsOrganic => Jitter > 0.0 || Bend > 0.0;

        /// <summary>Şekil tohumu (oyun tohumundan ayrı türetilir; deste karışımını etkilemez).</summary>
        public uint Seed { get; }

        /// <summary>Oyun tohumundan şekil tohumu: tuzlu karıştırma (aynı oyun aynı haritayı verir).</summary>
        public static uint DeriveSeed(int gameSeed)
        {
            unchecked
            {
                return Mix(Mix((uint)gameSeed ^ 0x51ED270Bu) ^ 0x0A5F3C17u);
            }
        }

        /// <summary>Hücrenin i. köşesinin kanonik anahtarı.</summary>
        public static CornerKey KeyOf(CellCoord cell, int cornerIndex)
        {
            ValidateIndex(cornerIndex);
            return CornerKey.Of(cell, cornerIndex);
        }

        /// <summary>Köşenin titretilmemiş (düzenli ızgaradaki) dünya konumu.</summary>
        public WorldPoint RegularCorner(CornerKey key) => Layout.Corner(key.Owner, key.Corner);

        /// <summary>Köşenin dünya konumu: düzenli konum + kayma.</summary>
        public WorldPoint Corner(CornerKey key)
        {
            WorldPoint regular = RegularCorner(key);
            UnitOffset(key, Seed, out int ux, out int uz);
            double scale = Jitter * Layout.Size / Unit;
            return new WorldPoint(regular.X + ux * scale, regular.Z + uz * scale);
        }

        /// <summary>Hücrenin i. köşesinin dünya konumu.</summary>
        public WorldPoint Corner(CellCoord cell, int cornerIndex) => Corner(KeyOf(cell, cornerIndex));

        /// <summary>Hücrenin beş köşesi, köşe indeksi sırasıyla (yukarıdan bakınca saat yönünde).</summary>
        public void GetCorners(CellCoord cell, WorldPoint[] into)
        {
            if (into == null || into.Length < CellEdges.Count)
            {
                throw new ArgumentException("En az beş elemanlı dizi gerekir.", nameof(into));
            }
            for (int i = 0; i < CellEdges.Count; i++)
            {
                into[i] = Corner(cell, i);
            }
        }

        /// <summary>
        /// Hücrenin i. kenarının orta noktası (kıvrım 0 ise köşeler arası düz kenarın ortası). Kenarın kanonik sahibi, kenarı
        /// paylaşan iki hücreden sırada küçük olanıdır; nokta yalnızca sahibin köşelerinden ve (sahip, kenar) anahtarından
        /// hesaplandığı için iki komşu aynı noktayı bit düzeyinde aynı görür.
        /// </summary>
        public WorldPoint EdgeMid(CellCoord cell, int edgeIndex)
        {
            ValidateIndex(edgeIndex);
            CellCoord neighbor = cell.Neighbor((CellEdge)edgeIndex);
            bool mine = cell.CompareTo(neighbor) < 0;
            CellCoord owner = mine ? cell : neighbor;
            int direction = mine ? edgeIndex : (int)CellEdges.Opposite((CellEdge)edgeIndex);
            WorldPoint a = Corner(owner, direction);
            WorldPoint b = Corner(owner, (direction + 1) % CellEdges.Count);
            double mx = (a.X + b.X) * 0.5;
            double mz = (a.Z + b.Z) * 0.5;
            if (Bend == 0.0)
            {
                return new WorldPoint(mx, mz);
            }
            double ex = b.X - a.X;
            double ez = b.Z - a.Z;
            double length = Math.Sqrt(ex * ex + ez * ez);
            // Sahibin dışa bakan normali (köşeler yukarıdan saat yönünde): (−ez, ex).
            double scale = Bend * Layout.Size * EdgeUnit(owner, direction, Seed) / Unit / length;
            return new WorldPoint(mx - ez * scale, mz + ex * scale);
        }

        /// <summary>Kenar kıvrımının birim genliği, ±<see cref="Unit"/> ölçeğinde (pozitif: sahibin dışına).</summary>
        public static int EdgeUnit(CellCoord owner, int direction, uint seed)
        {
            if (direction < 0 || direction >= CellEdges.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(direction), direction, "Kenar 0 ile 4 arasında olmalı.");
            }
            unchecked
            {
                uint h = Mix(seed ^ 0x165667B1u);
                h = Mix(h ^ (uint)owner.X);
                h = Mix(h ^ ((uint)owner.Y * 0x9E3779B9u) ^ ((uint)owner.K * 0x632BE5ABu));
                h = Mix(h ^ (0x85EBCA6Bu + (uint)direction * 0x27D4EB2Fu));
                return Math.Max(-Unit, (int)(h & 0xFFFF) - 32768);
            }
        }

        /// <summary>Hücre sınırının k. noktası: çift k köşe k/2, tek k kenar (k−1)/2'nin ortası (yukarıdan saat yönünde 10 nokta).</summary>
        public WorldPoint OutlinePoint(CellCoord cell, int k)
        {
            if (k < 0 || k >= 2 * CellEdges.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(k), k, "Sınır noktası 0 ile 9 arasında olmalı.");
            }
            return k % 2 == 0 ? Corner(cell, k / 2) : EdgeMid(cell, k / 2);
        }

        /// <summary>Nokta hücrenin (titretilmiş, kıvrılmış) çokgeninin içinde ya da kenarında mı.</summary>
        public bool Contains(CellCoord cell, WorldPoint point) => OutsideDistance(cell, point) <= 0.0;

        /// <summary>
        /// Noktanın hücre çokgenine göre konumu: içerideyse ≤ 0 (en yakın kenara uzaklığın eksisi), dışarıdaysa kıvrımsız
        /// alanda en çok aşılan kenara olan dik uzaklık, kıvrımlı alanda sınıra en kısa uzaklık.
        /// </summary>
        public double OutsideDistance(CellCoord cell, WorldPoint point)
        {
            if (Bend > 0.0)
            {
                return BentOutsideDistance(cell, point);
            }
            WorldPoint first = Corner(cell, 0);
            WorldPoint previous = first;
            double worst = double.NegativeInfinity;
            for (int i = 1; i <= CellEdges.Count; i++)
            {
                WorldPoint next = i == CellEdges.Count ? first : Corner(cell, i);
                double ex = next.X - previous.X;
                double ez = next.Z - previous.Z;
                double cross = ex * (point.Z - previous.Z) - ez * (point.X - previous.X);
                worst = Math.Max(worst, cross / Math.Sqrt(ex * ex + ez * ez));
                previous = next;
            }
            return worst;
        }

        private double BentOutsideDistance(CellCoord cell, WorldPoint point)
        {
            const int count = 2 * CellEdges.Count;
            WorldPoint first = OutlinePoint(cell, 0);
            WorldPoint previous = first;
            bool inside = false;
            double nearest = double.PositiveInfinity;
            for (int k = 1; k <= count; k++)
            {
                WorldPoint next = k == count ? first : OutlinePoint(cell, k);
                if ((previous.Z > point.Z) != (next.Z > point.Z)
                    && point.X < previous.X + (point.Z - previous.Z) * (next.X - previous.X) / (next.Z - previous.Z))
                {
                    inside = !inside;
                }
                double ex = next.X - previous.X;
                double ez = next.Z - previous.Z;
                double t = ((point.X - previous.X) * ex + (point.Z - previous.Z) * ez) / (ex * ex + ez * ez);
                t = Math.Max(0.0, Math.Min(1.0, t));
                double dx = point.X - (previous.X + ex * t);
                double dz = point.Z - (previous.Z + ez * t);
                nearest = Math.Min(nearest, Math.Sqrt(dx * dx + dz * dz));
                previous = next;
            }
            return inside ? -nearest : nearest;
        }

        /// <summary>
        /// Dünya noktasını içeren (titretilmiş) hücre. Düzenli ızgaradaki hücre bir aday verir; doğru hücre bu aday, komşuları ya
        /// da komşularının komşularıdır (4'lü köşede çapraz hücre de olabilir). Hiçbirinin içinde sayılmazsa (ortak kenarın tam
        /// üstü) kenarına en yakın aday seçilir. Nokta sonlu değilse ya da çok uzaktaysa false döner.
        /// </summary>
        public bool TryLocate(WorldPoint point, out CellCoord cell)
        {
            if (!Layout.TryWorldToCell(point, out CellCoord candidate))
            {
                cell = default;
                return false;
            }
            cell = candidate;
            if (!IsOrganic || Contains(candidate, point))
            {
                return true;
            }
            double best = OutsideDistance(candidate, point);
            for (int i = 0; i < CellEdges.Count; i++)
            {
                CellCoord neighbor = candidate.Neighbor((CellEdge)i);
                for (int j = -1; j < CellEdges.Count; j++)
                {
                    CellCoord near = j < 0 ? neighbor : neighbor.Neighbor((CellEdge)j);
                    if (near == candidate)
                    {
                        continue;
                    }
                    double outside = OutsideDistance(near, point);
                    if (outside <= 0.0)
                    {
                        cell = near;
                        return true;
                    }
                    if (outside < best)
                    {
                        best = outside;
                        cell = near;
                    }
                }
            }
            return true; // sayısal kenar durumu: kenarına en yakın aday
        }

        /// <summary>Köşenin birim diskteki kayması, ±<see cref="Unit"/> ölçeğinde (diskte düzgün dağılım; hepsi reddedilirse 0).</summary>
        public static void UnitOffset(CornerKey key, uint seed, out int x, out int z)
        {
            uint h = Hash(key, seed);
            for (int attempt = 0; attempt < MaxTries; attempt++)
            {
                int ux = (int)(h & 0xFFFF) - 32768;
                int uz = (int)(h >> 16) - 32768;
                if (ux > -32768 && uz > -32768 && (long)ux * ux + (long)uz * uz <= (long)Unit * Unit)
                {
                    x = ux;
                    z = uz;
                    return;
                }
                h = Mix(h ^ 0x68E31DA4u);
            }
            x = 0;
            z = 0;
        }

        /// <summary>Köşe anahtarının platformdan bağımsız hash'i.</summary>
        public static uint Hash(CornerKey key, uint seed)
        {
            unchecked
            {
                uint h = Mix(seed ^ 0x2C1B3C6Du);
                h = Mix(h ^ (uint)key.Owner.X);
                h = Mix(h ^ ((uint)key.Owner.Y * 0x9E3779B9u) ^ ((uint)key.Owner.K * 0x632BE5ABu));
                return Mix(h ^ (0xA511E9B3u + (uint)key.Corner * 0x3C6EF372u));
            }
        }

        private static uint Mix(uint h)
        {
            unchecked
            {
                h ^= h >> 16;
                h *= 0x7FEB352Du;
                h ^= h >> 15;
                h *= 0x846CA68Bu;
                h ^= h >> 16;
                return h;
            }
        }

        private static void ValidateIndex(int cornerIndex)
        {
            if (cornerIndex < 0 || cornerIndex >= CellEdges.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(cornerIndex), cornerIndex, "Köşe indeksi 0 ile 4 arasında olmalı.");
            }
        }
    }
}

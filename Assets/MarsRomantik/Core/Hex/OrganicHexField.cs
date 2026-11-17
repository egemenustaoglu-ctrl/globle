using System;

namespace MarsRomantik.Core.Hex
{
    /// <summary>
    /// Organik altıgen alanı (Organik-Altigen-Arastirma.md, seçenek B: köşe-titretme). Kurallar düzenli ızgarada kalır;
    /// yalnızca görüntü için her ızgara köşesi, kimliğinden türeyen deterministik bir kaymayla <c>Jitter · Size</c>
    /// yarıçaplı bir diskin içine kaydırılır. Hücre hep altı kenarlıdır, merkezi kaymaz.
    /// <para>
    /// Köşe sırası görünüm sözleşmesiyle aynıdır: köşe i, kenar i ile kenar i − 1'in ortak köşesidir (açı 30° − 60°·i,
    /// yukarıdan bakınca saat yönünde). Köşenin dünya konumu yalnızca anahtarından hesaplanır; böylece komşu hücreler
    /// aynı köşeyi bit düzeyinde aynı görür ve dikişte çatlak açılmaz.
    /// </para>
    /// <para>
    /// Kayma yalnızca tamsayı aritmetiğiyle üretilir (platformdan bağımsız). <c>Jitter</c> &lt; 0,25 iken köşelerin
    /// oluşturduğu altıgen dışbükeydir ve en kısa kenarı ≥ (1 − 2·Jitter)·Size'dır. Kıvrım (<c>Bend</c>) varsa kenar
    /// ortaları içe/dışa itilir; hücre içbükey olabilir ama merkezden bakınca yıldız biçimli kalır.
    /// </para>
    /// </summary>
    public readonly struct OrganicHexField
    {
        /// <summary>İzin verilen en büyük titreme (boyuta oran). Dışbükeylik sınırı 0,25'in altında pay bırakır.</summary>
        public const double MaxJitter = 0.2;

        /// <summary>Kayma bileşenlerinin tamsayı ölçeği (±Unit birim diske karşılık gelir).</summary>
        public const int Unit = 32767;

        private const int MaxTries = 16;

        // Köşe i'nin sahibi: hücreye eklenen fark ve sahibin üst köşesi mi (TileGeometry.CornerBefore sözleşmesi).
        private static readonly HexCoord[] OwnerOffsets =
        {
            new HexCoord(+1, -1), // 0:   30°, Kuzeydoğu komşunun alt köşesi
            new HexCoord(0, +1),  // 1:  −30°, Güneydoğu komşunun üst köşesi
            new HexCoord(0, 0),   // 2:  −90°, kendi alt köşesi
            new HexCoord(-1, +1), // 3: −150°, Güneybatı komşunun üst köşesi
            new HexCoord(0, -1),  // 4:  150°, Kuzeybatı komşunun alt köşesi
            new HexCoord(0, 0),   // 5:   90°, kendi üst köşesi
        };

        private static readonly bool[] OwnerTop = { false, true, false, true, false, true };

        /// <summary>
        /// İzin verilen en büyük kenar kıvrımı (boyuta oran). Köşe kaymasıyla birlikte kenar noktası merkezden en çok
        /// (MaxJitter + MaxBend)·Size içeri girer; hücre merkezden bakınca yıldız biçimli kalır ve doğru hücre düzenli
        /// adayın komşuluğunda bulunur.
        /// </summary>
        public const double MaxBend = 0.1;

        public OrganicHexField(HexLayout layout, uint seed, double jitter, double bend = 0.0)
        {
            if (!(layout.Size > 0.0))
            {
                throw new ArgumentException("HexLayout kurucuyla oluşturulmalı.", nameof(layout));
            }
            if (double.IsNaN(jitter) || jitter < 0.0 || jitter > MaxJitter)
            {
                throw new ArgumentOutOfRangeException(nameof(jitter), jitter,
                    "Titreme 0 ile " + MaxJitter + " arasında olmalı (dışbükeylik sınırı).");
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

        public HexLayout Layout { get; }

        /// <summary>Köşe kaymasının en büyük yarıçapı, altıgen boyutuna oran olarak.</summary>
        public double Jitter { get; }

        /// <summary>
        /// Kenar kıvrımının en büyük genliği, altıgen boyutuna oran olarak. 0 değilse her kenarın orta noktası, iki
        /// komşunun paylaştığı bir kaymayla kenar normali boyunca dışa ya da içe itilir; kenar iki parçalı olur.
        /// </summary>
        public double Bend { get; }

        /// <summary>Hücre düzenli altıgenden farklı mı (titreme ya da kıvrım var).</summary>
        public bool IsOrganic => Jitter > 0.0 || Bend > 0.0;

        /// <summary>Şekil tohumu (oyun tohumundan ayrı türetilir; deste karışımını etkilemez).</summary>
        public uint Seed { get; }

        /// <summary>
        /// Oyun tohumundan şekil tohumu: tuzlu karıştırma. Aynı oyun aynı haritayı verir, ama şekil deste karışımından
        /// bağımsızdır (komşu oyun tohumları ilişkisiz şekiller verir).
        /// </summary>
        public static uint DeriveSeed(int gameSeed)
        {
            unchecked
            {
                return Mix(Mix((uint)gameSeed ^ 0x51ED270Bu) ^ 0x0A5F3C17u);
            }
        }

        /// <summary>Hücrenin i. köşesinin kanonik anahtarı.</summary>
        public static CornerKey KeyOf(HexCoord cell, int cornerIndex)
        {
            ValidateIndex(cornerIndex);
            return new CornerKey(cell + OwnerOffsets[cornerIndex], OwnerTop[cornerIndex]);
        }

        /// <summary>Köşenin titretilmemiş (düzenli ızgaradaki) dünya konumu.</summary>
        public WorldPoint RegularCorner(CornerKey key)
        {
            WorldPoint center = Layout.CellToWorld(key.Owner);
            return new WorldPoint(center.X, center.Z + (key.Top ? Layout.Size : -Layout.Size));
        }

        /// <summary>Köşenin dünya konumu: düzenli konum + kayma.</summary>
        public WorldPoint Corner(CornerKey key)
        {
            WorldPoint regular = RegularCorner(key);
            UnitOffset(key, Seed, out int ux, out int uz);
            double scale = Jitter * Layout.Size / Unit;
            return new WorldPoint(regular.X + ux * scale, regular.Z + uz * scale);
        }

        /// <summary>Hücrenin i. köşesinin dünya konumu.</summary>
        public WorldPoint Corner(HexCoord cell, int cornerIndex) => Corner(KeyOf(cell, cornerIndex));

        /// <summary>Hücrenin altı köşesi, köşe indeksi sırasıyla (yukarıdan bakınca saat yönünde).</summary>
        public void GetCorners(HexCoord cell, WorldPoint[] into)
        {
            if (into == null || into.Length < HexDirections.Count)
            {
                throw new ArgumentException("En az altı elemanlı dizi gerekir.", nameof(into));
            }
            for (int i = 0; i < HexDirections.Count; i++)
            {
                into[i] = Corner(cell, i);
            }
        }

        /// <summary>
        /// Hücrenin i. kenarının orta noktası (kıvrım 0 ise köşeler arası düz kenarın ortası). Kenarın kanonik sahibi
        /// kenarı 0–2 yönünde gören hücredir; nokta yalnızca sahibin köşelerinden ve (sahip, yön) anahtarından
        /// hesaplandığı için iki komşu aynı noktayı bit düzeyinde aynı görür.
        /// </summary>
        public WorldPoint EdgeMid(HexCoord cell, int edgeIndex)
        {
            ValidateIndex(edgeIndex);
            HexCoord owner = edgeIndex < 3 ? cell : cell.Neighbor((HexDirection)edgeIndex);
            int direction = edgeIndex < 3 ? edgeIndex : edgeIndex - 3;
            WorldPoint a = Corner(owner, direction);
            WorldPoint b = Corner(owner, direction + 1);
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

        /// <summary>
        /// Kenar kıvrımının birim genliği, ±<see cref="Unit"/> tamsayı ölçeğinde (pozitif: sahibin dışına). Köşe
        /// kaymasından ayrı tuzla üretilir.
        /// </summary>
        public static int EdgeUnit(HexCoord owner, int direction, uint seed)
        {
            if (direction < 0 || direction >= 3)
            {
                throw new ArgumentOutOfRangeException(nameof(direction), direction, "Kenar yönü 0 ile 2 arasında olmalı.");
            }
            unchecked
            {
                uint h = Mix(seed ^ 0x165667B1u);
                h = Mix(h ^ (uint)owner.Q);
                h = Mix(h ^ ((uint)owner.R * 0x9E3779B9u));
                h = Mix(h ^ (0x85EBCA6Bu + (uint)direction * 0x27D4EB2Fu));
                return Math.Max(-Unit, (int)(h & 0xFFFF) - 32768);
            }
        }

        /// <summary>
        /// Hücre sınırının k. noktası: çift k köşe k/2, tek k kenar (k−1)/2'nin orta noktası (yukarıdan saat yönünde
        /// 12 nokta).
        /// </summary>
        public WorldPoint OutlinePoint(HexCoord cell, int k)
        {
            if (k < 0 || k >= 2 * HexDirections.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(k), k, "Sınır noktası 0 ile 11 arasında olmalı.");
            }
            return k % 2 == 0 ? Corner(cell, k / 2) : EdgeMid(cell, k / 2);
        }

        /// <summary>Nokta hücrenin (titretilmiş, kıvrılmış) çokgeninin içinde ya da kenarında mı.</summary>
        public bool Contains(HexCoord cell, WorldPoint point) => OutsideDistance(cell, point) <= 0.0;

        /// <summary>
        /// Noktanın hücre çokgenine göre konumu: içerideyse ≤ 0 (en yakın kenara uzaklığın eksisi), dışarıdaysa
        /// kıvrımsız alanda en çok aşılan kenara olan dik uzaklık, kıvrımlı alanda sınıra en kısa uzaklık.
        /// </summary>
        public double OutsideDistance(HexCoord cell, WorldPoint point)
        {
            if (Bend > 0.0)
            {
                return BentOutsideDistance(cell, point);
            }
            WorldPoint first = Corner(cell, 0);
            WorldPoint previous = first;
            double worst = double.NegativeInfinity;
            for (int i = 1; i <= HexDirections.Count; i++)
            {
                WorldPoint next = i == HexDirections.Count ? first : Corner(cell, i);
                // Köşeler saat yönünde: iç taraf her kenarın sağındadır (çapraz çarpım ≤ 0).
                double ex = next.X - previous.X;
                double ez = next.Z - previous.Z;
                double cross = ex * (point.Z - previous.Z) - ez * (point.X - previous.X);
                worst = Math.Max(worst, cross / Math.Sqrt(ex * ex + ez * ez));
                previous = next;
            }
            return worst;
        }

        // Kıvrımlı hücre içbükey olabilir (orta nokta içe kıvrılınca): içerisi ışın kesişimiyle, uzaklık 12 parçaya en
        // kısa uzaklıkla bulunur. Ortak kenar iki komşuda ters yönde dolaşıldığından tam kenar üstündeki nokta son bitte
        // ikisinde de ya da hiçbirinde "içeride" sayılabilir; TryLocate en yakın adayla bunu karşılar.
        private double BentOutsideDistance(HexCoord cell, WorldPoint point)
        {
            const int count = 2 * HexDirections.Count;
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
        /// Dünya noktasını içeren (titretilmiş) hücre. Düzenli ızgaradaki hücre bir aday verir; doğru hücre bu aday ya da
        /// altı komşusundan biridir (köşe kayması ve kenar kıvrımı birlikte en çok (0,2 + 0,1)·boyut; düzenli ızgarada
        /// iki adım uzaktaki hücreler arasındaki boyut kadar boşluğu aşamaz). Kenar üstündeki nokta önce adaya, sonra yön sırasıyla komşulara düşer. Yuvarlama yüzünden
        /// hiçbirinin içinde sayılmazsa (ortak kenarın tam üstü) kenarına en yakın aday seçilir. Nokta sonlu değilse ya
        /// da çok uzaktaysa false döner.
        /// </summary>
        public bool TryLocate(WorldPoint point, out HexCoord cell)
        {
            if (!Layout.TryWorldToCell(point, out HexCoord candidate))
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
            for (int i = 0; i < HexDirections.Count; i++)
            {
                HexCoord neighbor = candidate.Neighbor((HexDirection)i);
                double outside = OutsideDistance(neighbor, point);
                if (outside <= 0.0)
                {
                    cell = neighbor;
                    return true;
                }
                if (outside < best)
                {
                    best = outside;
                    cell = neighbor;
                }
            }
            return true; // sayısal kenar durumu: kenarına en yakın aday
        }

        /// <summary>
        /// Köşenin birim diskteki kayması, ±<see cref="Unit"/> tamsayı ölçeğinde. Kare içinde üretilir ve disk dışına
        /// düşen deneme reddedilir (diskte düzgün dağılım); hepsi reddedilirse kayma sıfırdır.
        /// </summary>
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

        /// <summary>Köşe anahtarının platformdan bağımsız hash'i (System.HashCode süreç başına tohumlandığı için kullanılmaz).</summary>
        public static uint Hash(CornerKey key, uint seed)
        {
            unchecked
            {
                // Tohum ayrı karıştırılır: tohum ile Q aynı XOR'a girseydi komşu tohumlar, sütunları yer değiştirmiş
                // aynı deseni verirdi (konsey incelemesi).
                uint h = Mix(seed ^ 0x2C1B3C6Du);
                h = Mix(h ^ (uint)key.Owner.Q);
                h = Mix(h ^ ((uint)key.Owner.R * 0x9E3779B9u));
                return Mix(h ^ (key.Top ? 0xA511E9B3u : 0x3C6EF372u));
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
            if (cornerIndex < 0 || cornerIndex >= HexDirections.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(cornerIndex), cornerIndex, "Köşe indeksi 0 ile 5 arasında olmalı.");
            }
        }
    }
}

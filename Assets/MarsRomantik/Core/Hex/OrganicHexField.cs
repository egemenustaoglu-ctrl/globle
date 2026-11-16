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
    /// Kayma yalnızca tamsayı aritmetiğiyle üretilir (platformdan bağımsız). <c>Jitter</c> &lt; 0,25 iken her hücre
    /// dışbükeydir ve en kısa kenarı ≥ (1 − 2·Jitter)·Size'dır.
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

        public OrganicHexField(HexLayout layout, uint seed, double jitter)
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
            Layout = layout;
            Seed = seed;
            Jitter = jitter;
        }

        public HexLayout Layout { get; }

        /// <summary>Köşe kaymasının en büyük yarıçapı, altıgen boyutuna oran olarak.</summary>
        public double Jitter { get; }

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

        /// <summary>Nokta hücrenin (titretilmiş) çokgeninin içinde ya da kenarında mı.</summary>
        public bool Contains(HexCoord cell, WorldPoint point) => OutsideDistance(cell, point) <= 0.0;

        /// <summary>
        /// Noktanın hücre çokgenine göre konumu: içerideyse ≤ 0 (en yakın kenara uzaklığın eksisi), dışarıdaysa en çok
        /// aşılan kenara olan dik uzaklık.
        /// </summary>
        public double OutsideDistance(HexCoord cell, WorldPoint point)
        {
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

        /// <summary>
        /// Dünya noktasını içeren (titretilmiş) hücre. Düzenli ızgaradaki hücre bir aday verir; doğru hücre bu aday ya da
        /// altı komşusundan biridir (köşe kayması düzenli ızgarada iki adım uzaktaki hücreler arasındaki boyut kadar
        /// boşluğu aşamaz). Kenar üstündeki nokta önce adaya, sonra yön sırasıyla komşulara düşer. Yuvarlama yüzünden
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
            if (Jitter == 0.0 || Contains(candidate, point))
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

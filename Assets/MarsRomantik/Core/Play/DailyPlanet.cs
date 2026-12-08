using System;
using System.Globalization;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Günlük gezegen (Ege, 2026-12-03): herkes aynı gün aynı desteyle oynar. Gün UTC takvim günüdür ve yyyymmdd sayısıyla
    /// anılır (20261203); tohum yalnızca bu sayıdan gelir. Seviye <see cref="Level"/> (96 hücre, Line'lı).
    /// </summary>
    public static class DailyPlanet
    {
        /// <summary>Günlük oyunun seviyesi: Globle 2.</summary>
        public const int Level = 2;

        /// <summary>Tarihin gün sayısı: 2026-12-03 → 20261203.</summary>
        public static int KeyOf(DateTime date) => date.Year * 10000 + date.Month * 100 + date.Day;

        /// <summary>Bugünün (UTC) gün sayısı.</summary>
        public static int Today => KeyOf(DateTime.UtcNow);

        /// <summary>Gün sayısı geçerli bir tarih mi.</summary>
        public static bool TryDate(int key, out DateTime date)
        {
            return DateTime.TryParseExact(key.ToString(CultureInfo.InvariantCulture), "yyyyMMdd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date);
        }

        /// <summary>Bir önceki gün; geçersizse 0.</summary>
        public static int PreviousDay(int key) => TryDate(key, out DateTime date) ? KeyOf(date.AddDays(-1)) : 0;

        /// <summary>Günün tohumu: gün sayısının karıştırılmışı; hiçbir gün 0 vermez, ardışık günler birbirine benzemez.</summary>
        public static int SeedFor(int key)
        {
            unchecked
            {
                uint x = (uint)key * 2654435761u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                x *= 3266489917u;
                x ^= x >> 16;
                int seed = (int)x;
                return seed == 0 ? 1 : seed;
            }
        }

        /// <summary>Sıradaki günlük gezegene kalan süre (UTC gece yarısına).</summary>
        public static TimeSpan UntilNext(DateTime utcNow)
        {
            DateTime next = utcNow.Date.AddDays(1);
            return next - utcNow;
        }

        /// <summary>Kalan sürenin kısa yazısı (UX turu, 2026-12-08): "5h 12m", bir saatten azsa "42m", bir dakikadan azsa "1m".</summary>
        public static string Countdown(TimeSpan left)
        {
            int minutes = Math.Max(1, (int)Math.Ceiling(left.TotalMinutes));
            int hours = minutes / 60;
            return hours > 0 ? hours + "h " + (minutes % 60) + "m" : minutes + "m";
        }

        /// <summary>Kısa gün adı: "Dec 3".</summary>
        public static string Label(int key)
        {
            return TryDate(key, out DateTime date) ? date.ToString("MMM d", CultureInfo.InvariantCulture) : "?";
        }
    }
}

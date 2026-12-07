using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Yarım kalan oyunun kaydı (Ege, 2026-11-29: "Save and Continue"; tarayıcı yenilenince ya da sekme kapanınca oyun
    /// kayboluyordu). Oyunun durumu yazılmaz; seviye, tohum ve eylemler yazılır: aynı tohumla kurulan oturum eylemleri
    /// yeniden oynayınca aynı oyun döner (<see cref="PlacementSession.Replay"/>). Kural sürümü değişince kayıt geçersizdir.
    /// Gezegen sayacı menüde göstermek için ayrıca yazılır. Değişmez.
    /// </summary>
    public sealed class SavedGame
    {
        /// <summary>Yazım biçiminin başı; biçim değişirse artar.</summary>
        public const string Header = "G1";

        public SavedGame(int rulesVersion, int level, int seed, int covered, int cellCount, IReadOnlyList<int> actions, int daily = 0)
        {
            Daily = daily;
            RulesVersion = rulesVersion;
            Level = level;
            Seed = seed;
            Covered = covered;
            CellCount = cellCount;
            Actions = actions == null ? Array.Empty<int>() : new List<int>(actions).ToArray();
        }

        public int RulesVersion { get; }

        /// <summary>Oyunun seviyesi (Globle 1, 2, 3).</summary>
        public int Level { get; }

        public int Seed { get; }

        /// <summary>Kaydedildiğinde kaplanmış hücre sayısı (menüdeki "31/96").</summary>
        public int Covered { get; }

        public int CellCount { get; }

        /// <summary>Günlük gezegen oyunuysa günü (yyyymmdd, <see cref="DailyPlanet"/>); normal oyunda 0.</summary>
        public int Daily { get; }

        /// <summary>Oturumun eylemleri (<see cref="PlacementSession.Actions"/>).</summary>
        public IReadOnlyList<int> Actions { get; }

        /// <summary>Oturumdan kayıt (seviye ve tohum oturumu kuranın bildiğidir).</summary>
        public static SavedGame Of(PlacementSession session, int level, int seed, int daily = 0)
        {
            if (session == null)
            {
                throw new ArgumentNullException(nameof(session));
            }
            return new SavedGame(GameConfig.RulesVersion, level, seed, session.Map.Count, session.Map.Planet.CellCount, session.Actions, daily);
        }

        /// <summary>Tek satır: "G1;sürüm;seviye;tohum;kaplanan;hücre;eylem,eylem,…" (günlük oyunda sonda ";gün").</summary>
        public string Serialize()
        {
            var text = new StringBuilder();
            text.Append(Header).Append(';')
                .Append(RulesVersion.ToString(CultureInfo.InvariantCulture)).Append(';')
                .Append(Level.ToString(CultureInfo.InvariantCulture)).Append(';')
                .Append(Seed.ToString(CultureInfo.InvariantCulture)).Append(';')
                .Append(Covered.ToString(CultureInfo.InvariantCulture)).Append(';')
                .Append(CellCount.ToString(CultureInfo.InvariantCulture)).Append(';');
            for (int i = 0; i < Actions.Count; i++)
            {
                if (i > 0)
                {
                    text.Append(',');
                }
                text.Append(Actions[i].ToString(CultureInfo.InvariantCulture));
            }
            if (Daily != 0)
            {
                text.Append(';').Append(Daily.ToString(CultureInfo.InvariantCulture));
            }
            return text.ToString();
        }

        /// <summary>Kaydı okur; boş, bozuk ya da başka biçimdeyse false.</summary>
        public static bool TryParse(string text, out SavedGame game)
        {
            game = null;
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            string[] parts = text.Split(';');
            if ((parts.Length != 7 && parts.Length != 8) || parts[0] != Header)
            {
                return false;
            }
            var numbers = new int[5];
            for (int i = 0; i < numbers.Length; i++)
            {
                if (!int.TryParse(parts[i + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out numbers[i]))
                {
                    return false;
                }
            }
            var actions = new List<int>();
            if (parts[6].Length > 0)
            {
                foreach (string part in parts[6].Split(','))
                {
                    if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out int action))
                    {
                        return false;
                    }
                    actions.Add(action);
                }
            }
            int daily = 0;
            if (parts.Length == 8 && !int.TryParse(parts[7], NumberStyles.Integer, CultureInfo.InvariantCulture, out daily))
            {
                return false;
            }
            game = new SavedGame(numbers[0], numbers[1], numbers[2], numbers[3], numbers[4], actions, daily);
            return true;
        }
    }
}

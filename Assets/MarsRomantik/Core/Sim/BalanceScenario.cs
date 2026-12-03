using System;
using System.Collections.Generic;
using System.Globalization;
using MarsRomantik.Core.Play;

namespace MarsRomantik.Core.Sim
{
    /// <summary>
    /// Denge laboratuvarının bir senaryosu: bugünkü ayarların üstüne yazılan değişiklikler, oynatılacak botlar, oyun
    /// sayısı ve ilk tohum. Bütün botlar aynı tohumlarla (aynı destelerle) oynar; karşılaştırmalar eşlidir.
    /// </summary>
    public sealed class BalanceScenario
    {
        public BalanceScenario(string name, string description, IReadOnlyDictionary<string, string> overrides,
            IReadOnlyList<BotKind> bots, int games, int firstSeed)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Senaryonun adı olmalı.", nameof(name));
            }
            if (games < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(games), games, "Oyun sayısı en az 1 olmalı.");
            }
            if (bots == null || bots.Count == 0)
            {
                throw new ArgumentException("En az bir bot gerekir.", nameof(bots));
            }
            Name = name;
            Description = description ?? string.Empty;
            Overrides = new Dictionary<string, string>(overrides ?? new Dictionary<string, string>(), StringComparer.Ordinal);
            Bots = new List<BotKind>(bots);
            Games = games;
            FirstSeed = firstSeed;
        }

        public string Name { get; }
        public string Description { get; }

        /// <summary>Ayar anahtarı → değer (<see cref="BalanceConfigKeys"/>).</summary>
        public IReadOnlyDictionary<string, string> Overrides { get; }

        public IReadOnlyList<BotKind> Bots { get; }
        public int Games { get; }
        public int FirstSeed { get; }

        /// <summary>Senaryonun oyun ayarları: temel ayarlar + değişiklikler. Geçersizse ArgumentException (anahtar adıyla).</summary>
        public GameConfig BuildConfig(GameConfig baseConfig)
        {
            return BalanceConfigKeys.Apply(baseConfig, Overrides, Name);
        }
    }

    /// <summary>
    /// Senaryo dosyasındaki ayar anahtarları ve <see cref="GameConfig"/>'e uygulanması. Anahtarlar Türkçe, ASCII ve
    /// küçük-büyük harfe duyarlıdır; bilinmeyen anahtar hatadır (yazım hatası sessizce yok sayılmasın).
    /// </summary>
    public static class BalanceConfigKeys
    {
        /// <summary>Anahtar → açıklama (rapor ve dosya başlığı için).</summary>
        public static readonly IReadOnlyDictionary<string, string> Known = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "deste", "Başlangıç destesi (karo)" },
            { "bukalemun", "Bukalemun karo: her n karoda bir (0 kapalı)" },
            { "gezegen", "Gezegen boyu: 2 (96 hücre), 3 (216), 4 (384)" },
            { "gezegenBonus", "Gezegen tamamen kaplanınca skor çarpanı (%)" },
            { "delikKomsu", "Delik kuralı: en az bu kadar komşusu dolu hücrede hat kısıtı yok (5; 6 kapalı)" },
            { "tipSayisiAgirlik", "0,1,2,3,4+ tipli karo ağırlıkları (5 sayı)" },
            { "tipAgirlik", "Nötr,Daire,Üçgen,Kare,Artı,Şimşek,Hat ağırlıkları (7 sayı, Nötr 0)" },
            { "bolunme", "Element yayının bölünme olasılığı (%)" },
            { "hatKenarEnAz", "Hatlı karoda en az hat kenarı" },
            { "hatKenarEnCok", "Hatlı karoda en çok hat kenarı" },
            { "altaGonderme", "Ücretsiz alta gönderme hakkı" },
            { "enerji", "Enerjili grubun üretim çarpanı (%)" },
            { "gorevOlasilik", "Karo başına görev olasılığı (%)" },
            { "gorevAzalma", "Açık görev başına olasılık çarpanı (%)" },
            { "buyutmeTaban", "Büyütme hedefi tabanı" },
            { "buyutmeAdim", "Büyütme tabanı her N karoda +1" },
            { "gorevOdul", "Görev ödülü (karo)" },
            { "hatGorevTaban", "Hat görevi hedefi tabanı" },
            { "hatGorevAdim", "Hat görevi tabanı her N karoda +1" },
            { "enerjiGorev", "İhtiyaç bloğundaki görevin Enerji olma olasılığı (%)" },
            { "bayrak", "Tamamlanan görevden bayrak doğma olasılığı (%)" },
            { "desteDengesi", "Deste dengesi (%): az üretilen ihtiyaç tipi öne alınır (0 kapalı)" },
            { "enerjiOdul", "Kural denemesi: Enerji görevinin ödülü (yoksa görev ödülü)" },
            { "bayrakOdul", "Kural denemesi: bayrak görevinin ödülü (yoksa görev ödülü)" },
            { "odulAzalmaAdim", "Kural denemesi: görev ödülü her N konan karoda 1 azalır (0 kapalı)" },
            { "odulEnAz", "Kural denemesi: azalan ödülün alt sınırı (varsayılan 2)" },
            { "enerjiKosul", "Kural denemesi: 0 aktif Şimşek (bugün), 1 grubun karosunda herhangi bir Şimşek kenarı" },
        };

        /// <summary>Değişiklikleri uygular; geçersiz anahtar ya da değerde senaryo ve anahtar adını söyleyen ArgumentException.</summary>
        public static GameConfig Apply(GameConfig baseConfig, IReadOnlyDictionary<string, string> overrides, string scenario)
        {
            if (baseConfig == null)
            {
                throw new ArgumentNullException(nameof(baseConfig));
            }
            int deck = baseConfig.StartingDeckSize;
            int[] typeCount = new int[GameConfig.TypeCountBuckets];
            for (int i = 0; i < typeCount.Length; i++) typeCount[i] = baseConfig.TypeCountWeight(i);
            int[] typeWeights = new int[Tiles.EdgeTypes.Count];
            for (int i = 0; i < typeWeights.Length; i++) typeWeights[i] = baseConfig.TypeWeight((Tiles.EdgeType)i);
            int split = baseConfig.ArcSplitPercent, trackMin = baseConfig.TrackEdgesMin, trackMax = baseConfig.TrackEdgesMax;
            int sends = baseConfig.FreeSends, energy = baseConfig.EnergyPercent, chance = baseConfig.QuestChancePercent;
            int decay = baseConfig.QuestDecayPercent, growBase = baseConfig.GrowBase, growStep = baseConfig.GrowBaseStep;
            int reward = baseConfig.QuestReward, trackBase = baseConfig.TrackQuestBase, trackStep = baseConfig.TrackQuestBaseStep;
            int energyQuest = baseConfig.EnergyQuestPercent, flag = baseConfig.FlagPercent;
            int deckBalance = baseConfig.DeckBalancePercent;
            int planet = baseConfig.PlanetSize, planetBonus = baseConfig.PlanetBonusPercent, hole = baseConfig.HoleNeighbors;
            int adaptive = baseConfig.AdaptiveEvery;
            QuestVariant v = baseConfig.QuestVariant;
            int energyReward = v.EnergyReward, flagReward = v.FlagReward, decayStep = v.RewardDecayStep, rewardMin = v.RewardMin;
            int softEnergy = v.SoftEnergy ? 1 : 0;

            foreach (KeyValuePair<string, string> pair in overrides ?? new Dictionary<string, string>())
            {
                string where = $"Senaryo '{scenario}', anahtar '{pair.Key}'";
                switch (pair.Key)
                {
                    case "deste": deck = Int(pair.Value, where); break;
                    case "bukalemun": adaptive = Int(pair.Value, where); break;
                    case "gezegen": planet = Int(pair.Value, where); break;
                    case "gezegenBonus": planetBonus = Int(pair.Value, where); break;
                    case "delikKomsu": hole = Int(pair.Value, where); break;
                    case "tipSayisiAgirlik": typeCount = Ints(pair.Value, GameConfig.TypeCountBuckets, where); break;
                    case "tipAgirlik": typeWeights = Ints(pair.Value, Tiles.EdgeTypes.Count, where); break;
                    case "bolunme": split = Int(pair.Value, where); break;
                    case "hatKenarEnAz": trackMin = Int(pair.Value, where); break;
                    case "hatKenarEnCok": trackMax = Int(pair.Value, where); break;
                    case "altaGonderme": sends = Int(pair.Value, where); break;
                    case "enerji": energy = Int(pair.Value, where); break;
                    case "gorevOlasilik": chance = Int(pair.Value, where); break;
                    case "gorevAzalma": decay = Int(pair.Value, where); break;
                    case "buyutmeTaban": growBase = Int(pair.Value, where); break;
                    case "buyutmeAdim": growStep = Int(pair.Value, where); break;
                    case "gorevOdul": reward = Int(pair.Value, where); break;
                    case "hatGorevTaban": trackBase = Int(pair.Value, where); break;
                    case "hatGorevAdim": trackStep = Int(pair.Value, where); break;
                    case "enerjiGorev": energyQuest = Int(pair.Value, where); break;
                    case "bayrak": flag = Int(pair.Value, where); break;
                    case "desteDengesi": deckBalance = Int(pair.Value, where); break;
                    case "enerjiOdul": energyReward = Int(pair.Value, where); break;
                    case "bayrakOdul": flagReward = Int(pair.Value, where); break;
                    case "odulAzalmaAdim": decayStep = Int(pair.Value, where); break;
                    case "odulEnAz": rewardMin = Int(pair.Value, where); break;
                    case "enerjiKosul":
                        softEnergy = Int(pair.Value, where);
                        if (softEnergy != 0 && softEnergy != 1)
                        {
                            throw new ArgumentException($"{where}: 0 ya da 1 olmalı.");
                        }
                        break;
                    default:
                        throw new ArgumentException($"{where}: bilinmeyen ayar. Bilinenler: {string.Join(", ", Known.Keys)}.");
                }
            }
            try
            {
                return new GameConfig(deck, typeCount, typeWeights, split, trackMin, trackMax, sends, energy, chance, decay,
                    growBase, growStep, reward, trackBase, trackStep, energyQuest, flag, deckBalance,
                    new QuestVariant(energyReward, flagReward, decayStep, rewardMin, softEnergy == 1), planet, planetBonus, hole, adaptive);
            }
            catch (ArgumentException exception)
            {
                throw new ArgumentException($"Senaryo '{scenario}': geçersiz ayar. {exception.Message}", exception);
            }
        }

        private static int Int(string text, string where)
        {
            if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                throw new ArgumentException($"{where}: tam sayı bekleniyordu, gelen '{text}'.");
            }
            return value;
        }

        private static int[] Ints(string text, int count, string where)
        {
            string[] parts = text.Split(',');
            if (parts.Length != count)
            {
                throw new ArgumentException($"{where}: {count} sayı bekleniyordu (virgülle), gelen {parts.Length}.");
            }
            var values = new int[count];
            for (int i = 0; i < count; i++)
            {
                values[i] = Int(parts[i], where);
            }
            return values;
        }
    }

    /// <summary>
    /// Senaryo dosyası (INI benzeri, UTF-8). <c>#</c> ya da <c>;</c> ile başlayan satır yorumdur. <c>[genel]</c> bölümü
    /// bütün senaryoların varsayılanlarıdır (oyun, tohum, botlar ve ayarlar); her <c>[ad]</c> bölümü bir senaryodur.
    /// Bölüm içinde <c>anahtar = değer</c>. Özel anahtarlar: <c>aciklama</c>, <c>oyun</c>, <c>tohum</c>, <c>botlar</c>
    /// (virgülle: Rastgele, Acgozlu, AcgozluElektriksiz, Uyumcu, Planlayici). Hata, satır numarasıyla bildirilir.
    /// </summary>
    public static class BalanceScenarioFile
    {
        public const string GeneralSection = "genel";
        public const int DefaultGames = 400;
        public const int DefaultFirstSeed = 1000;

        public static readonly IReadOnlyList<BotKind> DefaultBots = new[] { BotKind.Random, BotKind.Matcher, BotKind.Planner };

        /// <summary>Dosya metnini senaryolara çevirir (dosyadaki sırayla).</summary>
        public static List<BalanceScenario> Parse(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }
            var sections = new List<(string name, int line, Dictionary<string, string> values)>();
            Dictionary<string, string> current = null;
            string[] lines = text.Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                int number = i + 1;
                if (line.Length == 0 || line[0] == '#' || line[0] == ';')
                {
                    continue;
                }
                if (line[0] == '[')
                {
                    if (!line.EndsWith("]") || line.Length < 3)
                    {
                        throw new FormatException($"Satır {number}: bölüm başlığı [ad] biçiminde olmalı.");
                    }
                    string name = line.Substring(1, line.Length - 2).Trim();
                    foreach (var section in sections)
                    {
                        if (section.name == name)
                        {
                            throw new FormatException($"Satır {number}: '{name}' bölümü iki kez tanımlanmış (ilki satır {section.line}).");
                        }
                    }
                    current = new Dictionary<string, string>(StringComparer.Ordinal);
                    sections.Add((name, number, current));
                    continue;
                }
                int equals = line.IndexOf('=');
                if (equals <= 0)
                {
                    throw new FormatException($"Satır {number}: 'anahtar = değer' bekleniyordu.");
                }
                if (current == null)
                {
                    throw new FormatException($"Satır {number}: ayar bir bölümün ([ad]) içinde olmalı.");
                }
                string key = line.Substring(0, equals).Trim();
                string value = line.Substring(equals + 1).Trim();
                if (current.ContainsKey(key))
                {
                    throw new FormatException($"Satır {number}: '{key}' bu bölümde iki kez verilmiş.");
                }
                if (!IsSpecial(key) && !BalanceConfigKeys.Known.ContainsKey(key))
                {
                    throw new FormatException($"Satır {number}: bilinmeyen anahtar '{key}'. Bilinenler: aciklama, oyun, tohum, botlar, " +
                        string.Join(", ", BalanceConfigKeys.Known.Keys) + ".");
                }
                current.Add(key, value);
            }

            Dictionary<string, string> general = new Dictionary<string, string>(StringComparer.Ordinal);
            var scenarios = new List<BalanceScenario>();
            foreach (var section in sections)
            {
                if (section.name == GeneralSection)
                {
                    if (scenarios.Count > 0)
                    {
                        throw new FormatException($"Satır {section.line}: [genel] bölümü senaryolardan önce gelmeli.");
                    }
                    general = section.values;
                    continue;
                }
                var merged = new Dictionary<string, string>(general, StringComparer.Ordinal);
                foreach (var pair in section.values)
                {
                    merged[pair.Key] = pair.Value;
                }
                try
                {
                    scenarios.Add(Build(section.name, merged));
                }
                catch (Exception exception) when (exception is ArgumentException || exception is FormatException)
                {
                    throw new FormatException($"Satır {section.line} ([{section.name}]): {exception.Message}", exception);
                }
            }
            if (scenarios.Count == 0)
            {
                throw new FormatException("Dosyada hiç senaryo yok.");
            }
            return scenarios;
        }

        private static bool IsSpecial(string key) => key == "aciklama" || key == "oyun" || key == "tohum" || key == "botlar";

        private static BalanceScenario Build(string name, Dictionary<string, string> values)
        {
            int games = DefaultGames, seed = DefaultFirstSeed;
            IReadOnlyList<BotKind> bots = DefaultBots;
            string description = string.Empty;
            var overrides = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var pair in values)
            {
                switch (pair.Key)
                {
                    case "aciklama": description = pair.Value; break;
                    case "oyun": games = ParseInt(pair.Value, "oyun"); break;
                    case "tohum": seed = ParseInt(pair.Value, "tohum"); break;
                    case "botlar": bots = ParseBots(pair.Value); break;
                    default: overrides.Add(pair.Key, pair.Value); break;
                }
            }
            var scenario = new BalanceScenario(name, description, overrides, bots, games, seed);
            scenario.BuildConfig(GameConfig.Default); // ayarlar şimdiden doğrulanır
            return scenario;
        }

        private static int ParseInt(string text, string key)
        {
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                throw new FormatException($"'{key}' tam sayı olmalı, gelen '{text}'.");
            }
            return value;
        }

        /// <summary>Bot adı (dosyadaki) → bot.</summary>
        public static IReadOnlyList<BotKind> ParseBots(string text)
        {
            var bots = new List<BotKind>();
            foreach (string part in text.Split(','))
            {
                string name = part.Trim();
                BotKind bot;
                switch (name)
                {
                    case "Rastgele": bot = BotKind.Random; break;
                    case "Acgozlu": bot = BotKind.Greedy; break;
                    case "AcgozluElektriksiz": bot = BotKind.GreedyNoEnergy; break;
                    case "Uyumcu": bot = BotKind.Matcher; break;
                    case "Planlayici": bot = BotKind.Planner; break;
                    default:
                        throw new FormatException($"Bilinmeyen bot '{name}'. Bilinenler: Rastgele, Acgozlu, AcgozluElektriksiz, Uyumcu, Planlayici.");
                }
                if (bots.Contains(bot))
                {
                    throw new FormatException($"'{name}' botu iki kez verilmiş.");
                }
                bots.Add(bot);
            }
            return bots;
        }

        /// <summary>Botun dosyadaki ve rapordaki adı.</summary>
        public static string BotName(BotKind bot)
        {
            switch (bot)
            {
                case BotKind.Random: return "Rastgele";
                case BotKind.Greedy: return "Acgozlu";
                case BotKind.GreedyNoEnergy: return "AcgozluElektriksiz";
                case BotKind.Matcher: return "Uyumcu";
                default: return "Planlayici";
            }
        }
    }
}

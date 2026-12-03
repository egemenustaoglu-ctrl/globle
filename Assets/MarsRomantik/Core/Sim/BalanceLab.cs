using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MarsRomantik.Core.Play;

namespace MarsRomantik.Core.Sim
{
    /// <summary>Bir senaryoda bir botun oyunlarının özeti (denge laboratuvarı).</summary>
    public sealed class LabBotSummary
    {
        public BotKind Bot;
        public int Games;
        public double MeanScore, StdScore, CvScore;
        public int MedianScore, P10Score, P90Score, MinScore, MaxScore;
        public double MeanLength;
        public int P99Length, MaxLength;
        public double PlanetFullRate;       // gezegeni tamamen kaplayan oyun oranı
        public double MeanEmptyCells;       // oyun sonunda boş kalan hücre, ortalama
        public double QuestsGoodShare, FullIfQuestsGood;  // görevlerin çoğunu (≥%50) başaran oyunlar: oranı ve gezegen kaplama oranı
        public double QuestsPoorShare, FullIfQuestsPoor;  // görevlerin azını (<%30) başaran oyunlar
        public double PerfectRate;          // kusursuz hücre / konan karo
        public double TilesFromPerfect;     // oyun başına
        public double TilesFromQuests;      // oyun başına
        public double[] Bottlenecks = new double[ScoreRules.Needs.Count];
        public double UnplaceableRate;      // konamayan karo / hamle
        public double BlockedCellRatio;     // hiçbir dönüşte konamayan sınır hücresi / sınır hücresi
        public double SendsPerGame, PaidSendsPerGame;
        public double EnergyScoreShare;     // (skor − elektriksiz skor) / skor
        public double CollapseRate;         // bonussuz skoru ortancanın %40'ından düşük oyun
        public double NeedGap;              // oyun sonu (en yüksek − en düşük ihtiyaç) / en yüksek, ortalama
        public double QuestsPer10Tiles;     // haritaya çıkan görev / 10 konan karo
        public int[] QuestSpawned = new int[GameResult.QuestKinds];
        public int[] QuestCompleted = new int[GameResult.QuestKinds];
        public int[] QuestDropped = new int[GameResult.QuestKinds];
        public int[] QuestOpen = new int[GameResult.QuestKinds];
        public int[] QuestInstant = new int[GameResult.QuestKinds];
        public double[] QuestMeanTurns = new double[GameResult.QuestKinds];
        public int[] QuestStale = new int[GameResult.QuestKinds];
        public int EnergyConverted;
        public double NonFlagQuestsPer10Tiles; // bayrak hariç doğan görev / 10 konan karo

        // Evre (tempo) özeti.
        public double[] PhaseReach = new double[GameResult.Phases];      // o evreye ulaşan oyun oranı
        public double[] PhaseOptions = new double[GameResult.Phases];    // hamle başına konabilecek (hücre, dönüş) seçeneği
        public double[] PhaseFrontier = new double[GameResult.Phases];   // hamle başına sınır hücresi
        public double[] PhaseBlocked = new double[GameResult.Phases];    // hiçbir dönüşte konamayan sınır hücresi oranı
        public double[] PhaseScorePer10 = new double[GameResult.Phases]; // 10 hamlede skor artışı
        public double[] PhaseTilesPer10 = new double[GameResult.Phases]; // 10 hamlede kazanılan karo
        public int[] QuestByPhase = new int[GameResult.Phases * GameResult.QuestKinds * GameResult.Outcomes];
        public double HardSeedRate;   // skoru o botun ortancasının %60'ından düşük oyun

        /// <summary>Evrede doğan görevlerin başarısı: tamam / (tamam + düşen + uzun süre açık).</summary>
        public double PhaseSuccess(int phase, int kind, out int resolved)
        {
            int done = QuestByPhase[GameResult.QuestIndex(phase, kind, 0)];
            resolved = done + QuestByPhase[GameResult.QuestIndex(phase, kind, 1)] + QuestByPhase[GameResult.QuestIndex(phase, kind, 2)];
            return resolved > 0 ? (double)done / resolved : 0;
        }

        /// <summary>
        /// Başarı oranı (denetimlerde kullanılır, konsey): tamamlanan / (tamamlanan + düşen + uzun süredir açık kalan). Oyun
        /// sonunda yeni doğmuş, süresi yetmemiş görevler sayılmaz.
        /// </summary>
        public double SuccessRate(int kind)
        {
            int resolved = QuestCompleted[kind] + QuestDropped[kind] + QuestStale[kind];
            return resolved > 0 ? (double)QuestCompleted[kind] / resolved : 0;
        }

        public int Resolved(int kind) => QuestCompleted[kind] + QuestDropped[kind] + QuestStale[kind];

        public double CompletionRate(int kind) => QuestSpawned[kind] > 0 ? (double)QuestCompleted[kind] / QuestSpawned[kind] : 0;
        public double DropRate(int kind) => QuestSpawned[kind] > 0 ? (double)QuestDropped[kind] / QuestSpawned[kind] : 0;
        public double OpenRate(int kind) => QuestSpawned[kind] > 0 ? (double)QuestOpen[kind] / QuestSpawned[kind] : 0;
        public double InstantRate(int kind) => QuestCompleted[kind] > 0 ? (double)QuestInstant[kind] / QuestCompleted[kind] : 0;

        /// <summary>Görev başarısı eşikleri (oyun başına tamamlanan / doğan görev).</summary>
        public const double GoodQuests = 0.5, PoorQuests = 0.3;

        /// <summary>Oyunun görev başarısı: tamamlanan / doğan (görev doğmadıysa 0).</summary>
        public static double QuestSuccess(GameResult game)
        {
            int spawned = game.QuestSpawned.Sum();
            return spawned > 0 ? (double)game.QuestCompleted.Sum() / spawned : 0;
        }

        private static double FullRate(IEnumerable<GameResult> games)
        {
            var list = games.ToList();
            return list.Count > 0 ? list.Count(g => g.PlanetFull) / (double)list.Count : 0;
        }

        public static LabBotSummary Of(BotKind bot, IReadOnlyList<GameResult> games)
        {
            if (games == null || games.Count == 0)
            {
                throw new ArgumentException("En az bir oyun gerekir.", nameof(games));
            }
            var scores = games.Select(g => g.Score).OrderBy(s => s).ToList();
            var lengths = games.Select(g => g.Placed).OrderBy(s => s).ToList();
            double mean = scores.Average();
            double std = Math.Sqrt(scores.Sum(s => (s - mean) * (s - mean)) / scores.Count);
            long placed = games.Sum(g => (long)g.Placed);
            long moves = games.Sum(g => (long)g.Moves);
            long frontier = games.Sum(g => g.FrontierCellChecks);
            int median = Quantile(scores, 0.5);
            // Çöküş bonussuz skorla: oyunların yarısı gezegeni kaplayınca ortanca ×1,5'e kayar, eşik boş yere yükselirdi (2026-12-03).
            int baseMedian = Quantile(games.Select(g => g.BaseScore).OrderBy(b => b).ToList(), 0.5);
            var summary = new LabBotSummary
            {
                Bot = bot,
                Games = games.Count,
                MeanScore = mean,
                StdScore = std,
                CvScore = mean > 0 ? std / mean : 0,
                MedianScore = median,
                P10Score = Quantile(scores, 0.1),
                P90Score = Quantile(scores, 0.9),
                MinScore = scores[0],
                MaxScore = scores[scores.Count - 1],
                MeanLength = lengths.Average(),
                P99Length = Quantile(lengths, 0.99),
                MaxLength = lengths[lengths.Count - 1],
                PlanetFullRate = games.Count(g => g.PlanetFull) / (double)games.Count,
                MeanEmptyCells = games.Average(g => g.EmptyCells),
                QuestsGoodShare = games.Count(g => QuestSuccess(g) >= GoodQuests) / (double)games.Count,
                FullIfQuestsGood = FullRate(games.Where(g => QuestSuccess(g) >= GoodQuests)),
                QuestsPoorShare = games.Count(g => QuestSuccess(g) < PoorQuests) / (double)games.Count,
                FullIfQuestsPoor = FullRate(games.Where(g => QuestSuccess(g) < PoorQuests)),
                PerfectRate = placed > 0 ? games.Sum(g => (double)g.Perfect) / placed : 0,
                TilesFromPerfect = games.Average(g => g.TilesFromPerfect),
                TilesFromQuests = games.Average(g => g.TilesFromQuests),
                UnplaceableRate = moves > 0 ? games.Sum(g => (double)g.Unplaceable) / moves : 0,
                BlockedCellRatio = frontier > 0 ? games.Sum(g => (double)g.BlockedCellChecks) / frontier : 0,
                SendsPerGame = games.Average(g => g.Sends),
                PaidSendsPerGame = games.Average(g => g.PaidSends),
                EnergyScoreShare = games.Average(g => g.Score > 0 ? (double)(g.Score - g.ScoreWithoutEnergy) / g.Score : 0),
                CollapseRate = games.Count(g => g.BaseScore < 0.4 * baseMedian) / (double)games.Count,
                NeedGap = games.Average(g => g.MaxNeedValue > 0 ? (double)(g.MaxNeedValue - g.MinNeedValue) / g.MaxNeedValue : 0),
                QuestsPer10Tiles = placed > 0 ? games.Sum(g => (double)g.QuestSpawned.Sum()) * 10 / placed : 0,
            };
            foreach (GameResult game in games)
            {
                for (int i = 0; i < summary.Bottlenecks.Length; i++)
                {
                    summary.Bottlenecks[i] += game.BottleneckShare[i] / games.Count;
                }
                for (int k = 0; k < GameResult.QuestKinds; k++)
                {
                    summary.QuestSpawned[k] += game.QuestSpawned[k];
                    summary.QuestCompleted[k] += game.QuestCompleted[k];
                    summary.QuestDropped[k] += game.QuestDropped[k];
                    summary.QuestOpen[k] += game.QuestOpenAtEnd[k];
                    summary.QuestInstant[k] += game.QuestInstant[k];
                    summary.QuestStale[k] += game.QuestStale[k];
                }
                summary.EnergyConverted += game.EnergyConverted;
            }
            for (int k = 0; k < GameResult.QuestKinds; k++)
            {
                long turns = games.Sum(g => g.QuestTurns[k]);
                summary.QuestMeanTurns[k] = summary.QuestCompleted[k] > 0 ? (double)turns / summary.QuestCompleted[k] : 0;
            }
            for (int p = 0; p < GameResult.Phases; p++)
            {
                int phase = p;
                long phaseMoves = games.Sum(g => (long)g.PhaseMoves[phase]);
                long frontierCells = games.Sum(g => g.PhaseFrontier[phase]);
                summary.PhaseReach[p] = games.Count(g => g.PhaseMoves[phase] > 0) / (double)games.Count;
                summary.PhaseOptions[p] = phaseMoves > 0 ? games.Sum(g => (double)g.PhaseCandidates[phase]) / phaseMoves : 0;
                summary.PhaseFrontier[p] = phaseMoves > 0 ? (double)frontierCells / phaseMoves : 0;
                summary.PhaseBlocked[p] = frontierCells > 0 ? games.Sum(g => (double)g.PhaseBlocked[phase]) / frontierCells : 0;
                summary.PhaseScorePer10[p] = phaseMoves > 0 ? games.Sum(g => (double)g.PhaseScoreGain[phase]) * 10 / phaseMoves : 0;
                summary.PhaseTilesPer10[p] = phaseMoves > 0 ? games.Sum(g => (double)g.PhaseTilesGained[phase]) * 10 / phaseMoves : 0;
            }
            foreach (GameResult game in games)
            {
                for (int i = 0; i < summary.QuestByPhase.Length; i++)
                {
                    summary.QuestByPhase[i] += game.QuestByPhase[i];
                }
            }
            summary.HardSeedRate = games.Count(g => g.Score < 0.6 * median) / (double)games.Count;
            long nonFlag = games.Sum(g => (long)(g.QuestSpawned.Sum() - g.QuestSpawned[(int)QuestKind.Close]));
            summary.NonFlagQuestsPer10Tiles = placed > 0 ? nonFlag * 10.0 / placed : 0;
            return summary;
        }

        /// <summary>Sıralı listenin q kantili (en yakın sıra).</summary>
        public static int Quantile(IReadOnlyList<int> sorted, double q)
        {
            int index = (int)Math.Round(q * (sorted.Count - 1), MidpointRounding.AwayFromZero);
            return sorted[Math.Max(0, Math.Min(sorted.Count - 1, index))];
        }
    }

    /// <summary>Denge denetiminin sonucu.</summary>
    public enum CheckStatus
    {
        Pass = 0,
        Warn = 1,
        Fail = 2,
        Skipped = 3,
    }

    /// <summary>Bir denge denetimi: ad, ölçülen değer, eşikler ve sonuç.</summary>
    public sealed class BalanceCheck
    {
        public BalanceCheck(string id, string name, string measured, string target, CheckStatus status)
        {
            Id = id;
            Name = name;
            Measured = measured;
            Target = target;
            Status = status;
        }

        public string Id { get; }
        public string Name { get; }
        public string Measured { get; }
        public string Target { get; }
        public CheckStatus Status { get; }
    }

    /// <summary>Bir senaryonun bütün sonuçları.</summary>
    public sealed class ScenarioResult
    {
        public BalanceScenario Scenario;
        public GameConfig Config;
        public Dictionary<BotKind, List<GameResult>> Games = new Dictionary<BotKind, List<GameResult>>();
        public Dictionary<BotKind, LabBotSummary> Summaries = new Dictionary<BotKind, LabBotSummary>();
        public double SkillRatio = double.NaN;        // Planlayıcı / Rastgele ortalama skor
        public double SeedLuckR2 = double.NaN;        // Rastgele ve ana botun aynı tohumdaki skorlarının r²'si
        public double DeckLuckR2 = double.NaN;        // başlangıç destesindeki en az ihtiyaç kenarı ile ana bot skorunun r²'si
        public double StartingNeedSpread;             // başlangıç destesi: (en çok − en az ihtiyaç kenarı) / ortalama
        public double SkilledSeedR2 = double.NaN;     // aynı tohumda Uyumcu ↔ ana bot skor r² (tohumun zorluğu ne kadar ortak)
        public List<BalanceCheck> Checks = new List<BalanceCheck>();
        public double Seconds;

        /// <summary>Denetimlerde kullanılan bot: Planlayıcı, yoksa listedeki son bot.</summary>
        public BotKind MainBot => Summaries.ContainsKey(BotKind.Planner) ? BotKind.Planner : Scenario.Bots[Scenario.Bots.Count - 1];

        public int Count(CheckStatus status) => Checks.Count(c => c.Status == status);
    }

    /// <summary>
    /// Denge hedefleri (eşikler). Değerler tasarım önerisidir; Ege'yle ayarlanır. Her denetim "geçti" aralığı ve daha geniş
    /// "uyarı" aralığıyla tanımlıdır; ikisinin de dışı "kaldı".
    /// </summary>
    public static class BalanceTargets
    {
        public const double BottleneckPassLow = 0.17, BottleneckPassHigh = 0.33, BottleneckWarnLow = 0.12, BottleneckWarnHigh = 0.40;
        public const double SkillPass = 1.6, SkillWarn = 1.3;
        public const double SeedLuckPass = 0.40, SeedLuckWarn = 0.60;
        public const double QuestPassLow = 0.30, QuestPassHigh = 0.85, QuestWarnLow = 0.15, QuestWarnHigh = 0.95;
        public const int QuestMinSamples = 30;
        public const double InstantPass = 0.10, InstantWarn = 0.20;
        public const double UnplaceablePass = 0.005, UnplaceableWarn = 0.02;
        public const double CollapsePass = 0.02, CollapseWarn = 0.05;
        public const double RunawayPass = 3.0, RunawayWarn = 4.0;
        public const double QuestRatePassLow = 0.5, QuestRatePassHigh = 2.0, QuestRateWarnLow = 0.25, QuestRateWarnHigh = 3.0;
        public const double CvPass = 0.35, CvWarn = 0.50;
        public const double BlockedPass = 0.15, BlockedWarn = 0.25;
        public const double LateQuestPass = 0.35, LateQuestWarn = 0.25;
        public const int LatePhase = 3; // Geç 51–80
    }

    /// <summary>
    /// Denge laboratuvarı: senaryoları (dosyadan) oynatır, özetler, denetler, Markdown ve CSV rapor üretir. Oyunlar
    /// paralel oynanır ama sonuçlar tohum sırasıyla toplanır: aynı senaryo dosyası her zaman aynı raporu verir (süre hariç).
    /// </summary>
    public static class BalanceLab
    {
        /// <summary>Bir senaryoyu oynatır. <paramref name="threads"/> 1 ise sırayla (testler için).</summary>
        public static ScenarioResult Run(BalanceScenario scenario, GameConfig baseConfig, int threads = 0)
        {
            if (scenario == null)
            {
                throw new ArgumentNullException(nameof(scenario));
            }
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var result = new ScenarioResult { Scenario = scenario, Config = scenario.BuildConfig(baseConfig) };
            var options = new ParallelOptions { MaxDegreeOfParallelism = threads > 0 ? threads : Environment.ProcessorCount };
            foreach (BotKind bot in scenario.Bots)
            {
                var games = new GameResult[scenario.Games];
                Parallel.For(0, scenario.Games, options, i =>
                {
                    games[i] = BotSimulation.Play(bot, unchecked(scenario.FirstSeed + i), result.Config);
                });
                result.Games[bot] = games.ToList();
                result.Summaries[bot] = LabBotSummary.Of(bot, games);
            }
            Analyze(result);
            result.Seconds = watch.Elapsed.TotalSeconds;
            return result;
        }

        private static void Analyze(ScenarioResult result)
        {
            BotKind main = result.MainBot;
            List<GameResult> mainGames = result.Games[main];
            result.StartingNeedSpread = mainGames.Average(g =>
            {
                double avg = g.StartingNeedEdges.Average();
                return avg > 0 ? (g.StartingNeedEdges.Max() - g.StartingNeedEdges.Min()) / avg : 0;
            });
            result.DeckLuckR2 = RSquared(mainGames.Select(g => (double)g.StartingNeedEdges.Min()).ToList(),
                mainGames.Select(g => (double)g.Score).ToList());
            if (result.Games.TryGetValue(BotKind.Random, out List<GameResult> random) && main != BotKind.Random)
            {
                result.SkillRatio = result.Summaries[BotKind.Random].MeanScore > 0
                    ? result.Summaries[main].MeanScore / result.Summaries[BotKind.Random].MeanScore
                    : double.NaN;
                result.SeedLuckR2 = RSquared(random.Select(g => (double)g.Score).ToList(), mainGames.Select(g => (double)g.Score).ToList());
            }
            if (result.Games.TryGetValue(BotKind.Matcher, out List<GameResult> matcher) && main != BotKind.Matcher)
            {
                result.SkilledSeedR2 = RSquared(matcher.Select(g => (double)g.Score).ToList(), mainGames.Select(g => (double)g.Score).ToList());
            }
            result.Checks = Evaluate(result);
        }

        /// <summary>Pearson korelasyonunun karesi; değişkenlerden biri sabitse 0.</summary>
        public static double RSquared(IReadOnlyList<double> x, IReadOnlyList<double> y)
        {
            if (x.Count != y.Count || x.Count < 2)
            {
                return double.NaN;
            }
            double mx = x.Average(), my = y.Average();
            double sxy = 0, sxx = 0, syy = 0;
            for (int i = 0; i < x.Count; i++)
            {
                sxy += (x[i] - mx) * (y[i] - my);
                sxx += (x[i] - mx) * (x[i] - mx);
                syy += (y[i] - my) * (y[i] - my);
            }
            return sxx > 0 && syy > 0 ? sxy * sxy / (sxx * syy) : 0;
        }

        private static readonly string[] QuestNames = { "Büyütme", "Hat", "Enerji", "Bayrak" };
        private static readonly string[] NeedNames = { "Daire", "Üçgen", "Kare", "Artı" };

        /// <summary>Denetimler (<see cref="BalanceTargets"/>).</summary>
        public static List<BalanceCheck> Evaluate(ScenarioResult result)
        {
            var checks = new List<BalanceCheck>();
            LabBotSummary s = result.Summaries[result.MainBot];
            string bot = BalanceScenarioFile.BotName(result.MainBot);

            double low = s.Bottlenecks.Min(), high = s.Bottlenecks.Max();
            checks.Add(new BalanceCheck("D1", "Darboğaz adaleti (" + bot + ")",
                string.Join(" / ", s.Bottlenecks.Select((v, i) => NeedNames[i] + " " + P(v))),
                $"her ihtiyaç {P(BalanceTargets.BottleneckPassLow)}–{P(BalanceTargets.BottleneckPassHigh)}",
                Range(low, high, BalanceTargets.BottleneckPassLow, BalanceTargets.BottleneckPassHigh,
                    BalanceTargets.BottleneckWarnLow, BalanceTargets.BottleneckWarnHigh)));

            checks.Add(double.IsNaN(result.SkillRatio)
                ? new BalanceCheck("D2", "Beceri farkı", "—", "Rastgele bot gerekir", CheckStatus.Skipped)
                : new BalanceCheck("D2", "Beceri farkı (" + bot + " / Rastgele skor)", "×" + F2(result.SkillRatio),
                    $"≥ ×{F2(BalanceTargets.SkillPass)}", AtLeast(result.SkillRatio, BalanceTargets.SkillPass, BalanceTargets.SkillWarn)));

            checks.Add(double.IsNaN(result.SeedLuckR2)
                ? new BalanceCheck("D3", "Deste şansı", "—", "Rastgele bot gerekir", CheckStatus.Skipped)
                : new BalanceCheck("D3", "Deste şansı (aynı destede Rastgele ↔ " + bot + " skor r²)", F2(result.SeedLuckR2),
                    $"≤ {F2(BalanceTargets.SeedLuckPass)}", AtMost(result.SeedLuckR2, BalanceTargets.SeedLuckPass, BalanceTargets.SeedLuckWarn)));

            for (int k = 0; k < GameResult.QuestKinds; k++)
            {
                string id = "D4." + (k + 1);
                if (s.Resolved(k) < BalanceTargets.QuestMinSamples)
                {
                    checks.Add(new BalanceCheck(id, QuestNames[k] + " görevi başarısı", s.Resolved(k) + " sonuçlanan görev",
                        $"en az {BalanceTargets.QuestMinSamples} örnek", CheckStatus.Skipped));
                    continue;
                }
                double rate = s.SuccessRate(k);
                string converted = k == (int)QuestKind.Energy && s.EnergyConverted > 0
                    ? $"; ayrıca {s.EnergyConverted} Enerji görevi enerjili gruba konup Büyütme'ye döndü" : "";
                checks.Add(new BalanceCheck(id, QuestNames[k] + " görevi başarısı (" + bot + ")",
                    $"{P(rate)} (ham: tamam {P(s.CompletionRate(k))}, düşen {P(s.DropRate(k))}, sonda açık {P(s.OpenRate(k))}; " +
                    $"{s.QuestSpawned[k]} görev{converted})",
                    $"{P(BalanceTargets.QuestPassLow)}–{P(BalanceTargets.QuestPassHigh)}",
                    Range(rate, rate, BalanceTargets.QuestPassLow, BalanceTargets.QuestPassHigh,
                        BalanceTargets.QuestWarnLow, BalanceTargets.QuestWarnHigh)));
            }

            int completed = s.QuestCompleted.Sum();
            int instant = s.QuestInstant.Sum() - s.QuestInstant[(int)QuestKind.Close]; // bayrağın anında kapanması ayrı bir durum
            int completedNoFlag = completed - s.QuestCompleted[(int)QuestKind.Close];
            double instantRate = completedNoFlag > 0 ? (double)instant / completedNoFlag : 0;
            checks.Add(new BalanceCheck("D5", "Anında tamamlanan görev (bayrak hariç)", P(instantRate) + $" ({instant}/{completedNoFlag})",
                $"≤ {P(BalanceTargets.InstantPass)}", AtMost(instantRate, BalanceTargets.InstantPass, BalanceTargets.InstantWarn)));

            checks.Add(new BalanceCheck("D6", "Hiçbir yere konamayan karo", P(s.UnplaceableRate, 2),
                $"≤ {P(BalanceTargets.UnplaceablePass, 1)}", AtMost(s.UnplaceableRate, BalanceTargets.UnplaceablePass, BalanceTargets.UnplaceableWarn)));

            checks.Add(new BalanceCheck("D7", "Erken çöküş (bonussuz skor < ortancanın %40'ı)", P(s.CollapseRate),
                $"≤ {P(BalanceTargets.CollapsePass)}", AtMost(s.CollapseRate, BalanceTargets.CollapsePass, BalanceTargets.CollapseWarn)));

            double runaway = (double)s.P99Length / result.Config.StartingDeckSize;
            checks.Add(new BalanceCheck("D8", "Kaçak uzama (oyun uzunluğu %99 dilim / deste)", $"×{F2(runaway)} ({s.P99Length} karo)",
                $"≤ ×{F2(BalanceTargets.RunawayPass)}", AtMost(runaway, BalanceTargets.RunawayPass, BalanceTargets.RunawayWarn)));

            checks.Add(new BalanceCheck("D9", "Görev sıklığı (10 karoda doğan görev, bayrak hariç)", F2(s.NonFlagQuestsPer10Tiles),
                $"{F2(BalanceTargets.QuestRatePassLow)}–{F2(BalanceTargets.QuestRatePassHigh)}",
                Range(s.NonFlagQuestsPer10Tiles, s.NonFlagQuestsPer10Tiles, BalanceTargets.QuestRatePassLow, BalanceTargets.QuestRatePassHigh,
                    BalanceTargets.QuestRateWarnLow, BalanceTargets.QuestRateWarnHigh)));

            checks.Add(new BalanceCheck("D10", "Skor tutarlılığı (değişim katsayısı σ/ort.)", F2(s.CvScore),
                $"≤ {F2(BalanceTargets.CvPass)}", AtMost(s.CvScore, BalanceTargets.CvPass, BalanceTargets.CvWarn)));

            checks.Add(new BalanceCheck("D11", "Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi)", P(s.BlockedCellRatio),
                $"≤ {P(BalanceTargets.BlockedPass)}", AtMost(s.BlockedCellRatio, BalanceTargets.BlockedPass, BalanceTargets.BlockedWarn)));

            // Seviye akışı: geç oyunda (51–80. karo) doğan Büyütme ve Hat görevleri hâlâ yapılabilir olmalı (zorluk artar ama duvar olmaz).
            double grow = s.PhaseSuccess(BalanceTargets.LatePhase, (int)QuestKind.Grow, out int growResolved);
            double track = s.PhaseSuccess(BalanceTargets.LatePhase, (int)QuestKind.Track, out int trackResolved);
            var late = new List<double>();
            if (growResolved >= BalanceTargets.QuestMinSamples) late.Add(grow);
            if (trackResolved >= BalanceTargets.QuestMinSamples) late.Add(track);
            checks.Add(late.Count == 0
                ? new BalanceCheck("D12", "Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı)", "—", "örnek yetersiz", CheckStatus.Skipped)
                : new BalanceCheck("D12", "Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı)",
                    $"Büyütme {P(grow)} ({growResolved}), Hat {P(track)} ({trackResolved})",
                    $"ikisi de ≥ {P(BalanceTargets.LateQuestPass)}", AtLeast(late.Min(), BalanceTargets.LateQuestPass, BalanceTargets.LateQuestWarn)));
            return checks;
        }

        private static CheckStatus Range(double low, double high, double passLow, double passHigh, double warnLow, double warnHigh)
        {
            if (low >= passLow && high <= passHigh) return CheckStatus.Pass;
            if (low >= warnLow && high <= warnHigh) return CheckStatus.Warn;
            return CheckStatus.Fail;
        }

        private static CheckStatus AtLeast(double value, double pass, double warn) =>
            value >= pass ? CheckStatus.Pass : value >= warn ? CheckStatus.Warn : CheckStatus.Fail;

        private static CheckStatus AtMost(double value, double pass, double warn) =>
            value <= pass ? CheckStatus.Pass : value <= warn ? CheckStatus.Warn : CheckStatus.Fail;

        private static readonly CultureInfo C = CultureInfo.InvariantCulture;
        private static string P(double value, int decimals = 1) => "%" + (value * 100).ToString(decimals == 2 ? "0.00" : "0.0", C);
        private static string F1(double value) => double.IsNaN(value) ? "—" : value.ToString("0.0", C);
        private static string F2(double value) => double.IsNaN(value) ? "—" : value.ToString("0.00", C);

        private static string Icon(CheckStatus status)
        {
            switch (status)
            {
                case CheckStatus.Pass: return "GEÇTİ";
                case CheckStatus.Warn: return "UYARI";
                case CheckStatus.Fail: return "KALDI";
                default: return "—";
            }
        }

        /// <summary>
        /// Markdown rapor: özet tablosu (senaryo başına ana ölçüler ve denetim sayıları), tabana göre farklar ve her
        /// senaryonun ayrıntısı. <paramref name="baseline"/> karşılaştırma senaryosunun adı (yoksa ilki).
        /// </summary>
        public static string Markdown(IReadOnlyList<ScenarioResult> results, string sourceFile, string date, double seconds,
            string baseline = "taban")
        {
            var md = new StringBuilder();
            md.AppendLine("# Denge laboratuvarı raporu");
            md.AppendLine();
            int games = results.Sum(r => r.Games.Values.Sum(g => g.Count));
            md.AppendLine($"Tarih: {date}. Senaryo dosyası: `{sourceFile}`. {results.Count} senaryo, {games} bot oyunu, " +
                          $"{seconds.ToString("0", C)} sn. Kural sürümü {GameConfig.RulesVersion}.");
            md.AppendLine();
            md.AppendLine("Ana bot: Planlayıcı (görev ve kusursuzu önceden gören iyi oyuncu); Rastgele alt sınır, Uyumcu orta. " +
                          "Bütün botlar ve senaryolar aynı tohumlarla oynar (eşli karşılaştırma). Denetimlerin eşikleri " +
                          "`BalanceTargets` içinde; tanımlar raporun sonunda.");
            md.AppendLine();

            ScenarioResult reference = results.FirstOrDefault(r => r.Scenario.Name == baseline) ?? results[0];
            md.AppendLine("## Özet");
            md.AppendLine();
            md.AppendLine("| Senaryo | Değişiklik | Skor (ana) | Δ taban | Rastgele | Beceri × | Şans r² | Uzunluk | Gezegen kaplandı | Görev başarısı B/H/E/Bay | Darboğaz en az–en çok | Geçti/Uyarı/Kaldı |");
            md.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|");
            foreach (ScenarioResult r in results)
            {
                LabBotSummary s = r.Summaries[r.MainBot];
                LabBotSummary refMain = reference.Summaries.TryGetValue(r.MainBot, out LabBotSummary x) ? x : null;
                string delta = refMain != null && r != reference
                    ? (s.MeanScore - refMain.MeanScore).ToString("+0.0;-0.0;0.0", C)
                    : "—";
                string random = r.Summaries.TryGetValue(BotKind.Random, out LabBotSummary rs) ? F1(rs.MeanScore) : "—";
                string quests = string.Join("/", Enumerable.Range(0, GameResult.QuestKinds)
                    .Select(k => s.Resolved(k) > 0 ? (s.SuccessRate(k) * 100).ToString("0", C) : "—"));
                md.AppendLine($"| {r.Scenario.Name} | {Changes(r.Scenario)} | {F1(s.MeanScore)} | {delta} | {random} | " +
                              $"{F2(r.SkillRatio)} | {F2(r.SeedLuckR2)} | {F1(s.MeanLength)} | {P(s.PlanetFullRate)} | {quests} | " +
                              $"{P(s.Bottlenecks.Min())}–{P(s.Bottlenecks.Max())} | {r.Count(CheckStatus.Pass)}/{r.Count(CheckStatus.Warn)}/{r.Count(CheckStatus.Fail)} |");
            }
            md.AppendLine();

            foreach (ScenarioResult r in results)
            {
                AppendScenario(md, r);
            }

            md.AppendLine("## Ölçülerin tanımı");
            md.AppendLine();
            md.AppendLine("- **Skor:** oyun boyunca biriken puan (kural sürümü 11'den beri: karo, uyan kenar, hat, kusursuz, görev; gezegen kaplanırsa ×1,5). **Uzunluk:** konan karo.");
            md.AppendLine("- **Beceri ×:** ana bot / Rastgele ortalama skor. Yerleştirme kararının ne kadar önemli olduğu.");
            md.AppendLine("- **Şans r²:** aynı tohumla (aynı desteyle) oynayan Rastgele ve ana botun skorları arasındaki korelasyonun karesi. " +
                          "1'e yakınsa sonucu deste belirliyor, oyuncu değil.");
            md.AppendLine("- **Deste r²:** başlangıç destesinde en az bulunan ihtiyacın kenar sayısı ile ana bot skoru arasındaki r².");
            md.AppendLine("- **Görev başarısı:** tamamlanan / (tamamlanan + düşen + oyun sonunda en az " + BotSimulation.StaleTurns +
                          " hamledir açık olan); B Büyütme, H Hat, E Enerji, Bay bayrak. Oyun sonunda yeni doğmuş, süresi yetmemiş görev " +
                          "sayılmaz (konsey). Ham oranlar senaryo ayrıntısında. Enerjili gruba konan Enerji görevi kural gereği Büyütme'ye " +
                          "döner ve Büyütme sayılır; sayısı Enerji denetiminde ayrıca yazılır.");
            md.AppendLine("- **Anında:** görevin haritaya çıktığı hamlede tamamlanması (bedava ödül).");
            md.AppendLine("- **Erken çöküş:** gezegen bonusu öncesi skoru o botun ortancasının %40'ından düşük oyun. **Kaçak uzama:** %99 dilim oyun uzunluğunun desteye oranı.");
            md.AppendLine("- **Evreler:** Açılış 1–10, Erken 11–25, Orta 26–50, Geç 51–80, Uzun 81+ (konmuş karo). Görev başarısı görevin doğduğu evreye göre; **zorluk eğrisi (D12)** geç oyunda doğan Büyütme ve Hat görevlerinin başarısıdır.");
            md.AppendLine("- **Sınır:** botlar alta göndermeyi yalnızca karo hiçbir yere konamıyorsa kullanır (pratikte hiç); alta gönderme hakkının etkisi bu yüzden ölçülemez. Planlayıcı bütün seçenekleri koyup geri alarak tek hamle ileri bakar.");
            return md.ToString();
        }

        private static void AppendScenario(StringBuilder md, ScenarioResult r)
        {
            md.AppendLine($"## {r.Scenario.Name}");
            md.AppendLine();
            if (r.Scenario.Description.Length > 0)
            {
                md.AppendLine(r.Scenario.Description);
                md.AppendLine();
            }
            md.AppendLine($"Değişiklik: {Changes(r.Scenario)}. Bot başına {r.Scenario.Games} oyun, tohum {r.Scenario.FirstSeed}–" +
                          $"{r.Scenario.FirstSeed + r.Scenario.Games - 1}. Süre {r.Seconds.ToString("0.0", C)} sn.");
            md.AppendLine();
            var bots = r.Scenario.Bots.Select(b => r.Summaries[b]).ToList();
            md.AppendLine("| Ölçü | " + string.Join(" | ", bots.Select(b => BalanceScenarioFile.BotName(b.Bot))) + " |");
            md.AppendLine("|---|" + string.Concat(bots.Select(_ => "---|")));
            Row(md, "Skor ort. (σ)", bots, b => $"{F1(b.MeanScore)} ({F1(b.StdScore)})");
            Row(md, "Skor %10 / ortanca / %90", bots, b => $"{b.P10Score} / {b.MedianScore} / {b.P90Score}");
            Row(md, "Skor en düşük–en yüksek", bots, b => $"{b.MinScore}–{b.MaxScore}");
            Row(md, "Uzunluk ort. (%99 / en çok)", bots, b => $"{F1(b.MeanLength)} ({b.P99Length} / {b.MaxLength})");
            Row(md, "Gezegen kaplandı (oyun) · sonda boş hücre", bots, b => $"{P(b.PlanetFullRate)} · {F1(b.MeanEmptyCells)}");
            Row(md, "Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı", bots, b => $"{P(b.QuestsGoodShare)} · {P(b.FullIfQuestsGood)}");
            Row(md, "Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı", bots, b => $"{P(b.QuestsPoorShare)} · {P(b.FullIfQuestsPoor)}");
            Row(md, "Kusursuz oranı", bots, b => P(b.PerfectRate));
            Row(md, "Oyun başına kazanılan karo: kusursuz / görev", bots, b => $"{F1(b.TilesFromPerfect)} / {F1(b.TilesFromQuests)}");
            Row(md, "10 karoda doğan görev", bots, b => F2(b.QuestsPer10Tiles));
            for (int k = 0; k < GameResult.QuestKinds; k++)
            {
                int kind = k;
                Row(md, QuestNames[k] + ": başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle", bots, b => b.QuestSpawned[kind] == 0
                    ? "—"
                    : $"{P(b.SuccessRate(kind))} · {P(b.CompletionRate(kind))} / {P(b.DropRate(kind))} / {P(b.OpenRate(kind))} ({b.QuestSpawned[kind]}) · " +
                      $"{P(b.InstantRate(kind))} · {F1(b.QuestMeanTurns[kind])}");
            }
            for (int i = 0; i < NeedNames.Length; i++)
            {
                int need = i;
                Row(md, "Darboğaz: " + NeedNames[i], bots, b => P(b.Bottlenecks[need]));
            }
            Row(md, "İhtiyaç farkı (en yüksek − en düşük) / en yüksek", bots, b => P(b.NeedGap));
            Row(md, "Skorun elektrikten gelen payı", bots, b => P(b.EnergyScoreShare));
            Row(md, "Konamayan karo / alta gönderme (oyun başına)", bots, b => $"{P(b.UnplaceableRate, 2)} / {F2(b.SendsPerGame)}");
            Row(md, "Hiçbir dönüşte konamayan sınır hücresi", bots, b => P(b.BlockedCellRatio));
            Row(md, "Erken çöküş", bots, b => P(b.CollapseRate));
            md.AppendLine();
            md.AppendLine($"Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = {P(r.StartingNeedSpread)}; " +
                          $"deste r² = {F2(r.DeckLuckR2)}; şans r² = {F2(r.SeedLuckR2)}; beceri ×{F2(r.SkillRatio)}.");
            md.AppendLine();
            AppendPhases(md, r);
            md.AppendLine("| Denetim | Ölçülen | Hedef | Sonuç |");
            md.AppendLine("|---|---|---|---|");
            foreach (BalanceCheck check in r.Checks)
            {
                md.AppendLine($"| {check.Id} {check.Name} | {check.Measured} | {check.Target} | {Icon(check.Status)} |");
            }
            md.AppendLine();
        }

        private static readonly string[] PhaseNames = { "Açılış 1–10", "Erken 11–25", "Orta 26–50", "Geç 51–80", "Uzun 81+" };

        // Evre (tempo) tablosu, ana bot: oyunun ilerleyişinde seçenek, kısıt, skor ve ödül akışı; görevlerin doğduğu evreye
        // göre başarısı (zorluk eğrisi).
        private static void AppendPhases(StringBuilder md, ScenarioResult r)
        {
            LabBotSummary s = r.Summaries[r.MainBot];
            md.AppendLine($"Evreler ({BalanceScenarioFile.BotName(r.MainBot)}; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; " +
                          $"tohum zorluğu: skoru ortancanın %60'ından düşük oyun {P(s.HardSeedRate)}, Uyumcu ↔ ana bot aynı tohum r² {F2(r.SkilledSeedR2)}):");
            md.AppendLine();
            md.AppendLine("| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |");
            md.AppendLine("|---|---|---|---|---|---|---|---|");
            for (int p = 0; p < GameResult.Phases; p++)
            {
                int phase = p;
                string quests = string.Join("/", Enumerable.Range(0, GameResult.QuestKinds).Select(k =>
                {
                    double rate = s.PhaseSuccess(phase, k, out int resolved);
                    return resolved >= 20 ? (rate * 100).ToString("0", C) : "—";
                }));
                md.AppendLine($"| {PhaseNames[p]} | {P(s.PhaseReach[p])} | {F1(s.PhaseOptions[p])} | {F1(s.PhaseFrontier[p])} | " +
                              $"{P(s.PhaseBlocked[p])} | {F1(s.PhaseScorePer10[p])} | {F1(s.PhaseTilesPer10[p])} | {quests} |");
            }
            md.AppendLine();
        }

        /// <summary>Senaryonun değişikliklerinin kısa yazımı ("taban" için "—").</summary>
        public static string Changes(BalanceScenario scenario)
        {
            return scenario.Overrides.Count == 0
                ? "—"
                : string.Join(", ", scenario.Overrides.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => p.Key + "=" + p.Value));
        }

        private static void Row(StringBuilder md, string name, List<LabBotSummary> bots, Func<LabBotSummary, string> cell)
        {
            md.AppendLine("| " + name + " | " + string.Join(" | ", bots.Select(cell)) + " |");
        }

        /// <summary>Oyun başına bir satır CSV (ayrıntılı analiz için; ondalık ayırıcı nokta).</summary>
        public static string Csv(IReadOnlyList<ScenarioResult> results)
        {
            var csv = new StringBuilder();
            csv.AppendLine("senaryo,bot,tohum,skor,uzunluk,kusursuz,kusursuz_karo,gorev_karo,alta_gonderme,konamayan," +
                           "darbogaz_daire,darbogaz_ucgen,darbogaz_kare,darbogaz_arti,elektriksiz_skor,deste_daire,deste_ucgen,deste_kare,deste_arti,deste_simsek,deste_hat," +
                           "buyutme_dogan,buyutme_tamam,hat_dogan,hat_tamam,enerji_dogan,enerji_tamam,bayrak_dogan,bayrak_tamam,aninda");
            foreach (ScenarioResult r in results)
            {
                foreach (BotKind bot in r.Scenario.Bots)
                {
                    foreach (GameResult g in r.Games[bot])
                    {
                        csv.Append(r.Scenario.Name).Append(',').Append(BalanceScenarioFile.BotName(bot)).Append(',')
                            .Append(g.Seed).Append(',').Append(g.Score).Append(',').Append(g.Placed).Append(',').Append(g.Perfect).Append(',')
                            .Append(g.TilesFromPerfect).Append(',').Append(g.TilesFromQuests).Append(',').Append(g.Sends).Append(',')
                            .Append(g.Unplaceable).Append(',');
                        for (int i = 0; i < 4; i++) csv.Append(g.BottleneckShare[i].ToString("0.###", C)).Append(',');
                        csv.Append(g.ScoreWithoutEnergy).Append(',');
                        for (int i = 0; i < 4; i++) csv.Append(g.StartingNeedEdges[i]).Append(',');
                        csv.Append(g.StartingBoltEdges).Append(',').Append(g.StartingTrackEdges).Append(',');
                        for (int k = 0; k < GameResult.QuestKinds; k++)
                        {
                            csv.Append(g.QuestSpawned[k]).Append(',').Append(g.QuestCompleted[k]).Append(',');
                        }
                        csv.Append(g.QuestInstant.Sum()).AppendLine();
                    }
                }
            }
            return csv.ToString();
        }
    }
}

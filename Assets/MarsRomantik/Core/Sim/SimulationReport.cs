using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using MarsRomantik.Core.Play;

namespace MarsRomantik.Core.Sim
{
    /// <summary>Bir botun oyunlarının özeti (Backlog M4-1 çıktısı).</summary>
    public sealed class BotSummary
    {
        public BotKind Bot;
        public int Games;
        public double MeanScore;
        public int MedianScore;
        public int MinScore;
        public int MaxScore;
        public double MeanLength;
        public double PerfectRate;        // kusursuz hücre / konan karo
        public double QuestsPerTile;      // tamamlanan görev / konan karo
        public double[] Bottlenecks = new double[ScoreRules.Needs.Count]; // oyun payı (eşitlikte paylaştırılmış)
        public double EnergizedGroupRatio; // enerjili ihtiyaç grubu / ihtiyaç grubu
        public double BlockedCellRatio;    // hiçbir dönüşte konamayan sınır hücresi / sınır hücresi
        public double UnplaceableRate;     // hiçbir yere konamayan karo / hamle
        public double TrackQuestSuccess;   // tamamlanan / (tamamlanan + düşen + açık kalan) hat görevi
        public double TrackQuestDropped;   // düşen / hepsi
        public double TrackQuestOpen;      // oyun sonunda açık kalan / hepsi
        public double EnergyScoreShare;    // (skor − elektriksiz skor) / skor, oyunlar üzerinden ortalama
        public double MeanMaxEnergyShare;
        public double WorstMaxEnergyShare;

        public static BotSummary Of(BotKind bot, IReadOnlyList<GameResult> games)
        {
            if (games == null || games.Count == 0)
            {
                throw new ArgumentException("En az bir oyun gerekir.", nameof(games));
            }
            var scores = games.Select(g => g.Score).OrderBy(s => s).ToList();
            long placed = games.Sum(g => (long)g.Placed);
            long moves = games.Sum(g => (long)g.Moves);
            long groups = games.Sum(g => (long)g.NeedGroups);
            long trackDone = games.Sum(g => (long)g.TrackQuestsCompleted);
            long trackDropped = games.Sum(g => (long)g.TrackQuestsDropped);
            long trackOpen = games.Sum(g => (long)g.TrackQuestsOpenAtEnd);
            long trackAll = trackDone + trackDropped + trackOpen;
            long frontier = games.Sum(g => g.FrontierCellChecks);
            var summary = new BotSummary
            {
                Bot = bot,
                Games = games.Count,
                MeanScore = scores.Average(),
                MedianScore = scores[scores.Count / 2],
                MinScore = scores[0],
                MaxScore = scores[scores.Count - 1],
                MeanLength = games.Average(g => g.Placed),
                PerfectRate = placed > 0 ? games.Sum(g => (double)g.Perfect) / placed : 0,
                QuestsPerTile = placed > 0 ? games.Sum(g => (double)g.QuestsCompleted) / placed : 0,
                EnergizedGroupRatio = groups > 0 ? games.Sum(g => (double)g.EnergizedNeedGroups) / groups : 0,
                BlockedCellRatio = frontier > 0 ? games.Sum(g => (double)g.BlockedCellChecks) / frontier : 0,
                UnplaceableRate = moves > 0 ? games.Sum(g => (double)g.Unplaceable) / moves : 0,
                TrackQuestSuccess = trackAll > 0 ? (double)trackDone / trackAll : 0,
                TrackQuestDropped = trackAll > 0 ? (double)trackDropped / trackAll : 0,
                TrackQuestOpen = trackAll > 0 ? (double)trackOpen / trackAll : 0,
                EnergyScoreShare = games.Average(g => g.Score > 0 ? (double)(g.Score - g.ScoreWithoutEnergy) / g.Score : 0),
                MeanMaxEnergyShare = games.Average(g => g.MaxEnergyShare),
                WorstMaxEnergyShare = games.Max(g => g.MaxEnergyShare),
            };
            foreach (GameResult game in games)
            {
                for (int i = 0; i < summary.Bottlenecks.Length; i++)
                {
                    summary.Bottlenecks[i] += game.BottleneckShare[i];
                }
            }
            return summary;
        }
    }

    /// <summary>Simülasyonu çalıştırır ve Türkçe Markdown rapor üretir (Backlog M4-1).</summary>
    public static class SimulationReport
    {
        /// <summary>Botu <paramref name="games"/> oyun oynatır; tohumlar firstSeed, firstSeed+1, …</summary>
        public static List<GameResult> Run(BotKind bot, int games, int firstSeed, GameConfig config)
        {
            if (games <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(games), games, "Oyun sayısı pozitif olmalı.");
            }
            var results = new List<GameResult>(games);
            for (int i = 0; i < games; i++)
            {
                results.Add(BotSimulation.Play(bot, unchecked(firstSeed + i), config));
            }
            return results;
        }

        /// <summary>Özetlerden rapor.</summary>
        public static string Markdown(IReadOnlyList<BotSummary> summaries, GameConfig config, string date, double seconds)
        {
            var c = CultureInfo.InvariantCulture;
            var md = new StringBuilder();
            md.AppendLine("# Simülasyon raporu (Backlog M4-1)");
            md.AppendLine();
            md.AppendLine($"Tarih: {date}. Toplam {summaries.Sum(s => s.Games)} bot oyunu, {seconds.ToString("0", c)} sn. " +
                          "Üreten: `MarsRomantik/Simülasyon raporu` (editör menüsü) ya da batchmode `SimulationMenu.RunBatch`.");
            md.AppendLine();
            md.AppendLine($"Ayarlar: deste {config.StartingDeckSize}, ücretsiz alta gönderme {config.FreeSends}, enerji çarpanı %{config.EnergyPercent}, " +
                          $"görev olasılığı %{config.QuestChancePercent} (açık görev başına ×%{config.QuestDecayPercent}), büyütme tabanı {config.GrowBase} (+1 / {config.GrowBaseStep} karo), görev ödülü {config.QuestReward}.");
            md.AppendLine();
            md.AppendLine("| Ölçü | " + string.Join(" | ", summaries.Select(s => Name(s.Bot))) + " |");
            md.AppendLine("|---|" + string.Concat(summaries.Select(_ => "---|")));
            Row(md, "Oyun", summaries, s => s.Games.ToString(c));
            Row(md, "Skor ortalama", summaries, s => s.MeanScore.ToString("0.0", c));
            Row(md, "Skor ortanca (en düşük–en yüksek)", summaries, s => $"{s.MedianScore} ({s.MinScore}–{s.MaxScore})");
            Row(md, "Oyun uzunluğu (konan karo)", summaries, s => s.MeanLength.ToString("0.0", c));
            Row(md, "Kusursuz oranı", summaries, s => Percent(s.PerfectRate));
            Row(md, "Karo başına görev", summaries, s => s.QuestsPerTile.ToString("0.000", c));
            Row(md, "Enerjili ihtiyaç grubu oranı", summaries, s => Percent(s.EnergizedGroupRatio));
            Row(md, "Hat kısıtıyla geçersiz sınır hücresi (hiçbir dönüşte konamayan / sınır)", summaries, s => Percent(s.BlockedCellRatio));
            Row(md, "Hiçbir yere konamayan karo", summaries, s => Percent(s.UnplaceableRate));
            Row(md, "Hat görevi tamamlanma / düşen / sonda açık", summaries,
                s => Percent(s.TrackQuestSuccess) + " / " + Percent(s.TrackQuestDropped) + " / " + Percent(s.TrackQuestOpen));
            Row(md, "Skorun elektrikten gelen payı ((skor − elektriksiz) / skor)", summaries, s => Percent(s.EnergyScoreShare));
            Row(md, "Tek enerjili grubun üretim payı (ort. / en kötü)", summaries,
                s => Percent(s.MeanMaxEnergyShare) + " / " + Percent(s.WorstMaxEnergyShare));
            for (int i = 0; i < ScoreRules.Needs.Count; i++)
            {
                int need = i;
                Row(md, "Darboğaz: " + NeedName(i), summaries, s => Percent(s.Bottlenecks[need] / s.Games));
            }
            md.AppendLine();

            BotSummary random = summaries.FirstOrDefault(s => s.Bot == BotKind.Random);
            BotSummary greedy = summaries.FirstOrDefault(s => s.Bot == BotKind.Greedy);
            BotSummary noEnergy = summaries.FirstOrDefault(s => s.Bot == BotKind.GreedyNoEnergy);
            md.AppendLine("## Karşılaştırmalar");
            md.AppendLine();
            if (random != null && greedy != null)
            {
                md.AppendLine($"- Açgözlü − rastgele skor farkı: {(greedy.MeanScore - random.MeanScore).ToString("+0.0;-0.0", c)} " +
                              $"(oran ×{Ratio(greedy.MeanScore, random.MeanScore)}). Yerleştirme kararının skora etkisi.");
            }
            if (greedy != null && noEnergy != null)
            {
                md.AppendLine($"- Elektriği yok sayan / kullanan açgözlü skor oranı: {Ratio(noEnergy.MeanScore, greedy.MeanScore)}. " +
                              "1'e yakınsa elektrik kararı skoru az etkiliyor.");
            }
            BotSummary matcher = summaries.FirstOrDefault(s => s.Bot == BotKind.Matcher);
            if (matcher != null && greedy != null)
            {
                md.AppendLine($"- Uyumcu bot: kusursuz {Percent(matcher.PerfectRate)} (açgözlü {Percent(greedy.PerfectRate)}), " +
                              $"skor {matcher.MeanScore.ToString("0.0", c)}, oyun uzunluğu {matcher.MeanLength.ToString("0.0", c)}.");
            }
            md.AppendLine("- Bütün botlar aynı tohumlarla (aynı destelerle) oynar: karşılaştırmalar eşlidir.");
            md.AppendLine("- **Tasarım bulgusu (konsey, Şüpheci):** bir tipin üretimi o tipteki kenarların toplamıdır; nereye " +
                          "konduğu skoru doğrudan yalnızca elektrikle, dolaylı olarak da kusursuz ve görev ödülü karolarıyla (daha uzun oyun) " +
                          "etkiler. Elektriksiz açgözlü bot rastgele botla aynı skoru alır; uyum arayan bot ise kusursuzlarla oyunu uzatıp " +
                          "skoru belirgin artırır.");
            md.AppendLine("- Tek enerjili grubun payı (eski ölçü): en büyük enerjili grubun enerji fazlasının toplam üretime oranı; " +
                          "skor en düşük ihtiyaç olduğu için \"skorun elektrikten gelen payı\" daha doğru ölçüdür.");
            return md.ToString();
        }

        private static void Row(StringBuilder md, string name, IReadOnlyList<BotSummary> summaries, Func<BotSummary, string> cell)
        {
            md.AppendLine("| " + name + " | " + string.Join(" | ", summaries.Select(cell)) + " |");
        }

        private static string Percent(double value) => "%" + (value * 100).ToString("0.0", CultureInfo.InvariantCulture);

        private static string Ratio(double a, double b) =>
            b > 0 ? (a / b).ToString("0.00", CultureInfo.InvariantCulture) : "—";

        private static string Name(BotKind bot)
        {
            switch (bot)
            {
                case BotKind.Random: return "Rastgele";
                case BotKind.Greedy: return "Açgözlü";
                case BotKind.Matcher: return "Uyumcu";
                default: return "Açgözlü (elektriksiz)";
            }
        }

        private static string NeedName(int index)
        {
            switch (index)
            {
                case 0: return "Daire";
                case 1: return "Üçgen";
                case 2: return "Kare";
                default: return "Artı";
            }
        }
    }
}

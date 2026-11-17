using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Sim;
using MarsRomantik.Game.Play;
using UnityEditor;

namespace MarsRomantik.EditorTools
{
    /// <summary>
    /// Bot simülasyonu raporu (Backlog M4-1): rastgele, açgözlü ve elektriği yok sayan açgözlü botlarla oyunlar oynatır,
    /// sonucu claude/Simulasyon-Raporu.md'ye yazar. Oyun ayarları proje varlığından (GameConfig.asset) okunur.
    /// Komut satırı: -executeMethod MarsRomantik.EditorTools.SimulationMenu.RunBatch [-simGames N] [-simGreedyGames N]
    /// </summary>
    public static class SimulationMenu
    {
        public const string ReportPath = "claude/Simulasyon-Raporu.md";
        private const string ConfigPath = "Assets/MarsRomantik/Data/GameConfig.asset";
        public const int DefaultRandomGames = 5000;
        public const int DefaultGreedyGames = 2000;
        public const int FirstSeed = 1000;

        [MenuItem("MarsRomantik/Simülasyon raporu")]
        public static void RunFromMenu()
        {
            Run(DefaultRandomGames, DefaultGreedyGames);
            EditorUtility.RevealInFinder(ReportPath);
        }

        public static void RunBatch()
        {
            int random = Argument("-simGames", DefaultRandomGames);
            int greedy = Argument("-simGreedyGames", DefaultGreedyGames);
            Run(random, greedy);
        }

        public static string Run(int randomGames, int greedyGames)
        {
            GameConfig config = GameConfig.Default;
            var asset = AssetDatabase.LoadAssetAtPath<GameConfigAsset>(ConfigPath);
            if (asset != null)
            {
                config = asset.ToConfig();
            }
            var watch = Stopwatch.StartNew();
            // Eşli karşılaştırma: bütün botlar aynı tohumlarla, aynı sayıda oyun (randomGames kullanılmaz; geriye uyum).
            var summaries = new List<BotSummary>
            {
                BotSummary.Of(BotKind.Random, SimulationReport.Run(BotKind.Random, greedyGames, FirstSeed, config)),
                BotSummary.Of(BotKind.Greedy, SimulationReport.Run(BotKind.Greedy, greedyGames, FirstSeed, config)),
                BotSummary.Of(BotKind.GreedyNoEnergy, SimulationReport.Run(BotKind.GreedyNoEnergy, greedyGames, FirstSeed, config)),
                BotSummary.Of(BotKind.Matcher, SimulationReport.Run(BotKind.Matcher, greedyGames, FirstSeed, config)),
            };

            string report = SimulationReport.Markdown(summaries, config, DateTime.Now.ToString("yyyy-MM-dd"),
                watch.Elapsed.TotalSeconds);
            File.WriteAllText(ReportPath, report, new System.Text.UTF8Encoding(false));
            UnityEngine.Debug.Log("Simülasyon raporu yazıldı: " + Path.GetFullPath(ReportPath));
            return report;
        }

        private static int Argument(string name, int fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name && int.TryParse(args[i + 1], out int value) && value > 0)
                {
                    return value;
                }
            }
            return fallback;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Sim;
using MarsRomantik.Game.Play;
using UnityEditor;

namespace MarsRomantik.EditorTools
{
    /// <summary>
    /// Denge laboratuvarı (Unity menüsü ve batchmode). Komut satırı aracı (Tools/DengeLab) ile aynı çekirdeği çalıştırır; tek
    /// fark temel ayarların proje varlığından (GameConfig.asset) okunmasıdır. Kullanım: claude/Denge/README.md.
    /// Batchmode: -executeMethod MarsRomantik.EditorTools.BalanceMenu.RunBatch [-dengeSenaryolar dosya] [-dengeOyun N]
    /// [-dengeYalniz ad1,ad2]
    /// </summary>
    public static class BalanceMenu
    {
        public const string ScenarioPath = "claude/Denge/Senaryolar.ini";
        public const string ReportPath = "claude/Denge/Denge-Raporu.md";
        public const string CsvPath = "DengeCiktilari/Denge-Oyunlari.csv";

        [MenuItem("MarsRomantik/Denge laboratuvarı (bütün senaryolar)")]
        public static void RunFromMenu()
        {
            Run(ScenarioPath, null, null);
            EditorUtility.RevealInFinder(ReportPath);
        }

        [MenuItem("MarsRomantik/Denge laboratuvarı (hızlı: senaryo başına 100 oyun)")]
        public static void RunQuickFromMenu()
        {
            Run(ScenarioPath, 100, null);
            EditorUtility.RevealInFinder(ReportPath);
        }

        public static void RunBatch()
        {
            try
            {
                string file = Argument("-dengeSenaryolar") ?? ScenarioPath;
                string games = Argument("-dengeOyun");
                string only = Argument("-dengeYalniz");
                List<ScenarioResult> results = Run(file, games != null ? int.Parse(games) : (int?)null,
                    only?.Split(',').Select(s => s.Trim()).ToList());
                EditorApplication.Exit(results.Any(r => r.Count(CheckStatus.Fail) > 0) ? 1 : 0);
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogException(exception);
                EditorApplication.Exit(2);
            }
        }

        public static List<ScenarioResult> Run(string file, int? games, IReadOnlyList<string> only)
        {
            GameConfig config = GameConfig.Default;
            var asset = AssetDatabase.LoadAssetAtPath<GameConfigAsset>(MainSceneSetup.ConfigPath);
            if (asset != null)
            {
                config = asset.ToConfig(); // geçersizse hata: yanlış temelle rapor üretilmesin
            }
            List<BalanceScenario> scenarios = BalanceScenarioFile.Parse(File.ReadAllText(file));
            if (only != null)
            {
                scenarios = scenarios.Where(s => only.Contains(s.Name) || s.Name == "taban").ToList();
            }
            if (games.HasValue)
            {
                scenarios = scenarios.Select(s => new BalanceScenario(s.Name, s.Description, s.Overrides, s.Bots, games.Value,
                    s.FirstSeed)).ToList();
            }
            var watch = Stopwatch.StartNew();
            var results = new List<ScenarioResult>();
            for (int i = 0; i < scenarios.Count; i++)
            {
                EditorUtility.DisplayProgressBar("Denge laboratuvarı", scenarios[i].Name, i / (float)scenarios.Count);
                try
                {
                    results.Add(BalanceLab.Run(scenarios[i], config));
                }
                finally
                {
                    EditorUtility.ClearProgressBar();
                }
            }
            Write(ReportPath, BalanceLab.Markdown(results, file, DateTime.Now.ToString("yyyy-MM-dd"), watch.Elapsed.TotalSeconds));
            Write(CsvPath, BalanceLab.Csv(results));
            UnityEngine.Debug.Log("Denge raporu yazıldı: " + Path.GetFullPath(ReportPath));
            return results;
        }

        private static void Write(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            File.WriteAllText(path, text, new System.Text.UTF8Encoding(false));
        }

        private static string Argument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name)
                {
                    return args[i + 1];
                }
            }
            return null;
        }
    }
}
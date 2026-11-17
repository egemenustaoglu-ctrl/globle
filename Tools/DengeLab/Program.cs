using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Sim;

namespace MarsRomantik.Tools.DengeLab
{
    /// <summary>
    /// Denge laboratuvarı komut satırı. Senaryo dosyasını okur, her senaryoyu oynatır, Markdown rapor ve oyun başına CSV yazar.
    /// Çıkış kodu: 0 bütün denetimler geçti ya da yalnızca uyarı var; 1 en az bir denetim kaldı (--sıkı ile uyarı da 1);
    /// 2 dosya ya da ayar hatası.
    /// </summary>
    public static class Program
    {
        public static int Main(string[] args)
        {
            string file = "claude/Denge/Senaryolar.ini";
            string report = "claude/Denge/Denge-Raporu.md";
            string csv = "DengeCiktilari/Denge-Oyunlari.csv";
            string baseline = "taban";
            int? games = null;
            HashSet<string> only = null;
            bool strict = false;
            int threads = 0;
            try
            {
                for (int i = 0; i < args.Length; i++)
                {
                    switch (args[i])
                    {
                        case "--senaryolar": file = args[++i]; break;
                        case "--rapor": report = args[++i]; break;
                        case "--csv": csv = args[++i]; break;
                        case "--taban": baseline = args[++i]; break;
                        case "--oyun": games = int.Parse(args[++i]); break;
                        case "--yalniz": only = new HashSet<string>(args[++i].Split(',').Select(s => s.Trim())); break;
                        case "--is": threads = int.Parse(args[++i]); break;
                        case "--siki": strict = true; break;
                        case "--yardim":
                        case "-h":
                        case "--help":
                            Console.WriteLine("Kullanım: dotnet run --project Tools/DengeLab -c Release -- [--senaryolar dosya] " +
                                "[--rapor dosya.md] [--csv dosya.csv] [--oyun N] [--yalniz ad1,ad2] [--taban ad] [--is N] [--siki]");
                            return 0;
                        default:
                            throw new ArgumentException("Bilinmeyen seçenek: " + args[i]);
                    }
                }

                List<BalanceScenario> scenarios = BalanceScenarioFile.Parse(File.ReadAllText(file));
                if (only != null)
                {
                    foreach (string name in only)
                    {
                        if (scenarios.All(s => s.Name != name))
                        {
                            throw new ArgumentException("Dosyada böyle senaryo yok: " + name);
                        }
                    }
                    scenarios = scenarios.Where(s => only.Contains(s.Name) || s.Name == baseline).ToList();
                }
                if (games.HasValue)
                {
                    scenarios = scenarios.Select(s => new BalanceScenario(s.Name, s.Description, s.Overrides, s.Bots,
                        games.Value, s.FirstSeed)).ToList();
                }

                var watch = Stopwatch.StartNew();
                var results = new List<ScenarioResult>();
                foreach (BalanceScenario scenario in scenarios)
                {
                    ScenarioResult result = BalanceLab.Run(scenario, GameConfig.Default, threads);
                    results.Add(result);
                    LabBotSummary main = result.Summaries[result.MainBot];
                    Console.WriteLine($"{scenario.Name,-24} skor {main.MeanScore,6:0.0}  uzunluk {main.MeanLength,6:0.0}  " +
                        $"geçti/uyarı/kaldı {result.Count(CheckStatus.Pass)}/{result.Count(CheckStatus.Warn)}/{result.Count(CheckStatus.Fail)}  " +
                        $"({result.Seconds:0.0} sn)");
                }

                string markdown = BalanceLab.Markdown(results, file.Replace('\\', '/'), DateTime.Now.ToString("yyyy-MM-dd"),
                    watch.Elapsed.TotalSeconds, baseline);
                Write(report, markdown);
                Write(csv, BalanceLab.Csv(results));
                Console.WriteLine($"Rapor: {Path.GetFullPath(report)}");
                Console.WriteLine($"CSV:   {Path.GetFullPath(csv)}");

                bool failed = results.Any(r => r.Count(CheckStatus.Fail) > 0);
                bool warned = results.Any(r => r.Count(CheckStatus.Warn) > 0);
                return failed || (strict && warned) ? 1 : 0;
            }
            catch (Exception exception) when (exception is ArgumentException || exception is FormatException
                || exception is IOException || exception is IndexOutOfRangeException)
            {
                Console.Error.WriteLine("Hata: " + exception.Message);
                return 2;
            }
        }

        private static void Write(string path, string text)
        {
            string directory = Path.GetDirectoryName(Path.GetFullPath(path));
            Directory.CreateDirectory(directory);
            File.WriteAllText(path, text, new System.Text.UTF8Encoding(false));
        }
    }
}
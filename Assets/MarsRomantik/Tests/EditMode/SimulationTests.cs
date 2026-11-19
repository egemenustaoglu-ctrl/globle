using System.Collections.Generic;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Sim;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M4-1 bot simülasyonu.</summary>
    public class SimulationTests
    {
        [TestCase(BotKind.Random)]
        [TestCase(BotKind.Greedy)]
        [TestCase(BotKind.GreedyNoEnergy)]
        [TestCase(BotKind.Matcher)]
        public void Bot_PlaysAWholeGame_Deterministically(BotKind bot)
        {
            GameResult a = BotSimulation.Play(bot, 7, GameConfig.Default);
            GameResult b = BotSimulation.Play(bot, 7, GameConfig.Default);
            Assert.Greater(a.Placed, 20, "Oyun sonuna kadar oynanmalı");
            Assert.AreEqual(a.Score, b.Score);
            Assert.AreEqual(a.Placed, b.Placed);
            Assert.AreEqual(a.QuestsCompleted, b.QuestsCompleted);
            Assert.GreaterOrEqual(a.Moves, a.Placed);
            Assert.That(a.Bottleneck, Is.InRange(0, 3));
            Assert.That(a.MaxEnergyShare, Is.InRange(0.0, 1.0));
            Assert.LessOrEqual(a.ScoreWithoutEnergy, a.Score, "Elektrik skoru düşürmez (çarpan ≥ %100)");
            double shares = 0;
            foreach (double share in a.BottleneckShare) shares += share;
            Assert.AreEqual(1.0, shares, 1e-9, "Darboğaz payları toplamı 1");
        }

        [Test]
        public void Points_DependOnPlacement_AndIgnoreEnergy()
        {
            // Kural sürümü 11 (Ege, 2026-11-19): skor biriken puandır. Eski "elektriksiz skor yerleştirmeden bağımsız"
            // bulgusu artık geçmez: uyan kenar puan verdiği için iyi yerleştiren bot aynı destede daha çok puan alır.
            // Enerji yalnızca ihtiyaç göstergesini büyütür, puana girmez.
            long random = 0, greedy = 0;
            for (int seed = 200; seed < 215; seed++)
            {
                GameResult r = BotSimulation.Play(BotKind.Random, seed, GameConfig.Default);
                GameResult g = BotSimulation.Play(BotKind.Greedy, seed, GameConfig.Default);
                Assert.AreEqual(r.Score, r.ScoreWithoutEnergy, "Enerji puana girmez");
                random += r.Score;
                greedy += g.Score;
            }
            Assert.Greater(greedy, random, "Uyum arayan bot rastgeleden çok puan alır");
        }

        [Test]
        public void Report_IsDeterministic()
        {
            var a = new List<BotSummary> { BotSummary.Of(BotKind.Greedy, SimulationReport.Run(BotKind.Greedy, 4, 50, GameConfig.Default)) };
            var b = new List<BotSummary> { BotSummary.Of(BotKind.Greedy, SimulationReport.Run(BotKind.Greedy, 4, 50, GameConfig.Default)) };
            Assert.AreEqual(SimulationReport.Markdown(a, GameConfig.Default, "x", 0), SimulationReport.Markdown(b, GameConfig.Default, "x", 0));
        }

        [Test]
        public void Greedy_BeatsRandom_OnAverage()
        {
            List<GameResult> random = SimulationReport.Run(BotKind.Random, 20, 100, GameConfig.Default);
            List<GameResult> greedy = SimulationReport.Run(BotKind.Greedy, 20, 100, GameConfig.Default);
            BotSummary r = BotSummary.Of(BotKind.Random, random);
            BotSummary g = BotSummary.Of(BotKind.Greedy, greedy);
            Assert.Greater(g.MeanScore, r.MeanScore, "Yerleştirme kararı skoru etkilemeli");
        }

        [Test]
        public void Report_ContainsEveryRequiredMeasure()
        {
            var summaries = new List<BotSummary>
            {
                BotSummary.Of(BotKind.Random, SimulationReport.Run(BotKind.Random, 3, 1, GameConfig.Default)),
                BotSummary.Of(BotKind.Greedy, SimulationReport.Run(BotKind.Greedy, 3, 1, GameConfig.Default)),
                BotSummary.Of(BotKind.GreedyNoEnergy, SimulationReport.Run(BotKind.GreedyNoEnergy, 3, 1, GameConfig.Default)),
            };
            string report = SimulationReport.Markdown(summaries, GameConfig.Default, "2026-11-17", 1.0);
            foreach (string measure in new[] { "Oyun uzunluğu", "Kusursuz oranı", "Karo başına görev", "Darboğaz",
                         "Enerjili ihtiyaç grubu", "Hat kısıtıyla geçersiz", "konamayan karo", "Hat görevi tamamlanma", "elektrikten gelen payı",
                         "rastgele skor farkı", "Elektriği yok sayan", "Tek enerjili grubun" })
            {
                StringAssert.Contains(measure, report);
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Sim;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using NUnit.Framework;
using UnityEditor;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Denge laboratuvarı: senaryo dosyası, ayar uygulama, tekrar edilebilirlik (paralel = sıralı), görev sayımının
    /// tutarlılığı, Planlayıcı bot ve deste dengesi seçeneği.
    /// </summary>
    public class BalanceLabTests
    {
        private const string Sample = @"
# yorum
[genel]
oyun = 7
tohum = 50
botlar = Rastgele, Planlayici

[taban]
aciklama = Bugünkü

[kisa]
deste = 20
oyun = 3
botlar = Uyumcu
";

        [Test]
        public void Parse_MergesGeneralDefaults_IntoEveryScenario()
        {
            List<BalanceScenario> scenarios = BalanceScenarioFile.Parse(Sample);
            Assert.AreEqual(2, scenarios.Count);
            Assert.AreEqual("taban", scenarios[0].Name);
            Assert.AreEqual("Bugünkü", scenarios[0].Description);
            Assert.AreEqual(7, scenarios[0].Games);
            Assert.AreEqual(50, scenarios[0].FirstSeed);
            CollectionAssert.AreEqual(new[] { BotKind.Random, BotKind.Planner }, scenarios[0].Bots);
            Assert.AreEqual(0, scenarios[0].Overrides.Count);
            Assert.AreEqual(3, scenarios[1].Games, "Senaryo genel değeri ezer");
            CollectionAssert.AreEqual(new[] { BotKind.Matcher }, scenarios[1].Bots);
            Assert.AreEqual(20, scenarios[1].BuildConfig(GameConfig.Default).StartingDeckSize);
        }

        [TestCase("[a]\nbilinmeyen = 3", "bilinmeyen")]
        [TestCase("[a]\ndeste = 3\ndeste = 4", "iki kez")]
        [TestCase("[a]\n[a]", "iki kez")]
        [TestCase("[a]\ndeste = on", "tam sayı")]
        [TestCase("[a]\ntipAgirlik = 0,1,2", "7 sayı")]
        [TestCase("[a]\ndeste = 0", "geçersiz")]
        [TestCase("[a]\ntipAgirlik = 5,21,21,21,21,10,6", "Nötr")]
        [TestCase("[a]\n[genel]\noyun = 3", "önce")]
        [TestCase("[a]\nbotlar = Usta", "Bilinmeyen bot")]
        [TestCase("[a]\nbotlar = Uyumcu, Uyumcu", "iki kez")]
        [TestCase("deste = 3", "bölümün")]
        [TestCase("[a]\nsatir", "anahtar = değer")]
        [TestCase("# boş", "hiç senaryo")]
        [TestCase("[a]\noyun = 0", "Oyun sayısı")]
        public void Parse_RejectsMistakes_WithALineNumber(string text, string expected)
        {
            var exception = Assert.Throws<FormatException>(() => BalanceScenarioFile.Parse(text));
            StringAssert.Contains(expected, exception.Message);
            if (!text.StartsWith("#"))
            {
                StringAssert.Contains("Satır", exception.Message, "Hata satırı söylemeli");
            }
        }

        [Test]
        public void Overrides_SetEveryKey()
        {
            var values = new Dictionary<string, string>
            {
                { "deste", "33" }, { "tipSayisiAgirlik", "1,2,3,4,5" }, { "tipAgirlik", "0,1,2,3,4,5,6" }, { "bolunme", "11" },
                { "hatKenarEnAz", "2" }, { "hatKenarEnCok", "4" }, { "altaGonderme", "7" }, { "enerji", "250" },
                { "gorevOlasilik", "12" }, { "gorevAzalma", "70" }, { "buyutmeTaban", "6" }, { "buyutmeAdim", "13" },
                { "gorevOdul", "3" }, { "hatGorevTaban", "4" }, { "hatGorevAdim", "17" }, { "enerjiGorev", "35" },
                { "bayrak", "60" }, { "desteDengesi", "80" }, { "enerjiOdul", "8" }, { "bayrakOdul", "2" },
                { "odulAzalmaAdim", "30" }, { "odulEnAz", "1" }, { "enerjiKosul", "1" },
                { "gezegen", "3" }, { "gezegenBonus", "200" }, { "delikKomsu", "3" },
            };
            CollectionAssert.AreEquivalent(BalanceConfigKeys.Known.Keys, values.Keys, "Her anahtar test edilmeli");
            GameConfig c = BalanceConfigKeys.Apply(GameConfig.Default, values, "deneme");
            Assert.AreEqual(33, c.StartingDeckSize);
            Assert.AreEqual(3, c.PlanetSize);
            Assert.AreEqual(200, c.PlanetBonusPercent);
            Assert.AreEqual(3, c.HoleNeighbors);
            Assert.AreEqual(4, c.TypeCountWeight(3));
            Assert.AreEqual(6, c.TypeWeight(EdgeType.Track));
            Assert.AreEqual(11, c.ArcSplitPercent);
            Assert.AreEqual(2, c.TrackEdgesMin);
            Assert.AreEqual(4, c.TrackEdgesMax);
            Assert.AreEqual(7, c.FreeSends);
            Assert.AreEqual(250, c.EnergyPercent);
            Assert.AreEqual(12, c.QuestChancePercent);
            Assert.AreEqual(70, c.QuestDecayPercent);
            Assert.AreEqual(6, c.GrowBase);
            Assert.AreEqual(13, c.GrowBaseStep);
            Assert.AreEqual(3, c.QuestReward);
            Assert.AreEqual(4, c.TrackQuestBase);
            Assert.AreEqual(17, c.TrackQuestBaseStep);
            Assert.AreEqual(35, c.EnergyQuestPercent);
            Assert.AreEqual(60, c.FlagPercent);
            Assert.AreEqual(80, c.DeckBalancePercent);
            Assert.AreEqual(8, c.QuestVariant.EnergyReward);
            Assert.AreEqual(2, c.QuestVariant.FlagReward);
            Assert.AreEqual(30, c.QuestVariant.RewardDecayStep);
            Assert.AreEqual(1, c.QuestVariant.RewardMin);
            Assert.IsTrue(c.QuestVariant.SoftEnergy);
            Assert.IsTrue(GameConfig.Default.QuestVariant.SoftEnergy, "Kural paketi 1: yumuşak Enerji");
            Assert.AreEqual(GameConfig.DefaultFlagReward, GameConfig.Default.QuestVariant.FlagReward, "Kural paketi 1: bayrak ödülü");
            Assert.Throws<ArgumentException>(() => BalanceConfigKeys.Apply(GameConfig.Default,
                new Dictionary<string, string> { { "enerjiKosul", "2" } }, "x"));
            GameConfig same = BalanceConfigKeys.Apply(GameConfig.Default, new Dictionary<string, string>(), "boş");
            Assert.AreEqual(GameConfig.Default.QuestChancePercent, same.QuestChancePercent, "Değişiklik yoksa taban");
        }

        [Test]
        public void ProjectScenarioFile_Parses_AndHasABaseline()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "claude/Denge/Senaryolar.ini");
            List<BalanceScenario> scenarios = BalanceScenarioFile.Parse(File.ReadAllText(path));
            Assert.AreEqual("taban", scenarios[0].Name);
            Assert.Greater(scenarios.Count, 30, "Onlarca senaryo");
            foreach (BalanceScenario scenario in scenarios)
            {
                Assert.DoesNotThrow(() => scenario.BuildConfig(GameConfig.Default), scenario.Name);
            }
        }

        [Test]
        public void ProjectConfigAsset_EqualsCoreDefaults()
        {
            // Komut satırı aracı GameConfig.Default'la, oyun GameConfig.asset'le çalışır: ikisi aynı olmalı.
            var asset = AssetDatabase.LoadAssetAtPath<GameConfigAsset>("Assets/MarsRomantik/Data/GameConfig.asset");
            Assert.IsNotNull(asset);
            GameConfig a = asset.ToConfig(), d = GameConfig.Default;
            Assert.AreEqual(Describe(d), Describe(a), "GameConfig.asset varsayılanlardan ayrıldı: denge raporu oyunu yansıtmaz");
        }

        private static string Describe(GameConfig c)
        {
            var parts = new List<int> { c.StartingDeckSize, c.ArcSplitPercent, c.TrackEdgesMin, c.TrackEdgesMax, c.FreeSends,
                c.EnergyPercent, c.QuestChancePercent, c.QuestDecayPercent, c.GrowBase, c.GrowBaseStep, c.QuestReward,
                c.TrackQuestBase, c.TrackQuestBaseStep, c.EnergyQuestPercent, c.FlagPercent, c.DeckBalancePercent,
                c.QuestVariant.EnergyReward, c.QuestVariant.FlagReward, c.QuestVariant.RewardDecayStep, c.QuestVariant.RewardMin,
                c.QuestVariant.SoftEnergy ? 1 : 0 };
            for (int i = 0; i < GameConfig.TypeCountBuckets; i++) parts.Add(c.TypeCountWeight(i));
            for (int i = 0; i < EdgeTypes.Count; i++) parts.Add(c.TypeWeight((EdgeType)i));
            return string.Join(",", parts);
        }

        [Test]
        public void Lab_IsRepeatable_ParallelEqualsSequential()
        {
            var scenario = new BalanceScenario("tekrar", "", new Dictionary<string, string> { { "deste", "25" } },
                new[] { BotKind.Random, BotKind.Matcher, BotKind.Planner }, 6, 300);
            ScenarioResult a = BalanceLab.Run(scenario, GameConfig.Default, 1);
            ScenarioResult b = BalanceLab.Run(scenario, GameConfig.Default, 4);
            Assert.AreEqual(BalanceLab.Csv(new[] { a }), BalanceLab.Csv(new[] { b }));
            a.Seconds = b.Seconds = 0; // süre dışında her şey aynı olmalı
            Assert.AreEqual(BalanceLab.Markdown(new[] { a }, "x", "t", 0), BalanceLab.Markdown(new[] { b }, "x", "t", 0));
            Assert.AreEqual(BalanceCheckCount, a.Checks.Count);
        }

        private const int BalanceCheckCount = 15; // D1–D3, D4.1–D4.4, D5–D12

        [Test]
        public void QuestAccounting_IsConsistent()
        {
            foreach (BotKind bot in new[] { BotKind.Random, BotKind.Matcher, BotKind.Planner })
            {
                for (int seed = 1; seed <= 15; seed++)
                {
                    GameResult g = BotSimulation.Play(bot, seed, GameConfig.Default);
                    Assert.AreEqual(g.QuestsCompleted, g.QuestCompleted.Sum(), $"{bot} {seed}");
                    Assert.AreEqual(g.TrackQuestsCompleted, g.QuestCompleted[(int)QuestKind.Track]);
                    for (int k = 0; k < GameResult.QuestKinds; k++)
                    {
                        Assert.AreEqual(g.QuestSpawned[k], g.QuestCompleted[k] + g.QuestDropped[k] + g.QuestOpenAtEnd[k]);
                        Assert.LessOrEqual(g.QuestStale[k], g.QuestOpenAtEnd[k]);
                        Assert.LessOrEqual(g.QuestInstant[k], g.QuestCompleted[k]);
                    }
                    int rewards = 0;
                    for (int k = 0; k < GameResult.QuestKinds; k++)
                    {
                        rewards += g.QuestCompleted[k] * GameConfig.Default.QuestVariant.RewardFor((QuestKind)k, GameConfig.DefaultQuestReward, 0);
                    }
                    Assert.AreEqual(rewards, g.TilesFromQuests, "Her görev türünün ödülünü verir");
                    Assert.AreEqual(g.Placed, g.Moves - g.Unplaceable, "Her hamle ya konur ya gönderilir");
                    Assert.AreEqual(GameConfig.Default.StartingDeckSize * MarsRomantik.Core.Grid.CellEdges.Count, g.StartingNeedEdges.Sum() + g.StartingBoltEdges + g.StartingTrackEdges + g.StartingNeutralEdges);
                }
            }
        }

        [Test]
        public void Planner_IsDeterministic_AndBeatsRandom()
        {
            GameResult a = BotSimulation.Play(BotKind.Planner, 9, GameConfig.Default);
            GameResult b = BotSimulation.Play(BotKind.Planner, 9, GameConfig.Default);
            Assert.AreEqual(a.Score, b.Score);
            Assert.AreEqual(a.Placed, b.Placed);
            double planner = 0, random = 0;
            for (int seed = 20; seed < 40; seed++)
            {
                planner += BotSimulation.Play(BotKind.Planner, seed, GameConfig.Default).Score;
                random += BotSimulation.Play(BotKind.Random, seed, GameConfig.Default).Score;
            }
            Assert.Greater(planner, random * 1.5);
        }

        [Test]
        public void QuestVariant_RewardFor()
        {
            Assert.AreEqual(4, QuestVariant.None.RewardFor(QuestKind.Energy, 4, 100), "Kapalıyken herkese taban ödül");
            var v = new QuestVariant(energyReward: 8, flagReward: 2, rewardDecayStep: 25, rewardMin: 2);
            Assert.AreEqual(8, v.RewardFor(QuestKind.Energy, 5, 0));
            Assert.AreEqual(2, v.RewardFor(QuestKind.Close, 5, 0));
            Assert.AreEqual(5, v.RewardFor(QuestKind.Grow, 5, 24));
            Assert.AreEqual(4, v.RewardFor(QuestKind.Grow, 5, 25), "Her 25 karoda 1 azalır");
            Assert.AreEqual(2, v.RewardFor(QuestKind.Grow, 5, 1000), "Alt sınır");
            Assert.AreEqual(2, v.RewardFor(QuestKind.Close, 5, 1000), "Taban alt sınırdan küçükse aynı kalır");
            Assert.Throws<ArgumentOutOfRangeException>(() => new QuestVariant(energyReward: -2));
        }

        [Test]
        public void SoftEnergy_CompletesMoreEnergyQuests_AndRewardsFollowTheVariant()
        {
            GameConfig hard = BalanceConfigKeys.Apply(GameConfig.Default, new Dictionary<string, string> { { "enerjiKosul", "0" } }, "x");
            GameConfig soft = BalanceConfigKeys.Apply(GameConfig.Default, new Dictionary<string, string> { { "enerjiKosul", "1" }, { "enerjiOdul", "7" } }, "x");
            int hardDone = 0, softDone = 0;
            for (int seed = 1; seed <= 30; seed++)
            {
                hardDone += BotSimulation.Play(BotKind.Planner, seed, hard).QuestCompleted[(int)QuestKind.Energy];
                GameResult g = BotSimulation.Play(BotKind.Planner, seed, soft);
                softDone += g.QuestCompleted[(int)QuestKind.Energy];
                int expected = 0;
                for (int k = 0; k < GameResult.QuestKinds; k++)
                {
                    expected += g.QuestCompleted[k] * (k == (int)QuestKind.Energy ? 7
                        : k == (int)QuestKind.Close ? GameConfig.DefaultFlagReward : GameConfig.DefaultQuestReward);
                }
                Assert.AreEqual(expected, g.TilesFromQuests, "Enerji görevi kendi ödülünü verir");
            }
            Assert.Greater(softDone, hardDone * 2, "Yumuşak koşulda Enerji görevi belirgin daha sık tamamlanmalı");
        }

        [Test]
        public void RSquared_Basics()
        {
            Assert.AreEqual(1.0, BalanceLab.RSquared(new double[] { 1, 2, 3 }, new double[] { 2, 4, 6 }), 1e-12);
            Assert.AreEqual(1.0, BalanceLab.RSquared(new double[] { 1, 2, 3 }, new double[] { 6, 4, 2 }), 1e-12);
            Assert.AreEqual(0.0, BalanceLab.RSquared(new double[] { 1, 2, 3 }, new double[] { 5, 5, 5 }));
            Assert.IsNaN(BalanceLab.RSquared(new double[] { 1 }, new double[] { 1 }));
        }

        // ---------- Deste dengesi ----------

        [Test]
        public void BalancedWeight_FavoursTheScarceNeed()
        {
            GameConfig on = Config(100);
            int[] counts = { 10, 30, 20, 20 };
            int scarce = TileGenerator.BalancedWeight(on, EdgeType.Circle, counts);
            int plenty = TileGenerator.BalancedWeight(on, EdgeType.Triangle, counts);
            int even = TileGenerator.BalancedWeight(on, EdgeType.Square, counts);
            Assert.Greater(scarce, 2100);
            Assert.Less(plenty, 2100);
            Assert.AreEqual(2100, even, "Ortalamadaki tip değişmez (×100 ölçek)");
            Assert.AreEqual(1000, TileGenerator.BalancedWeight(on, EdgeType.Bolt, counts), "İhtiyaç olmayan tip değişmez (×100 ölçek)");
            Assert.AreEqual(21, TileGenerator.BalancedWeight(Config(0), EdgeType.Circle, counts), "Kapalıyken aynı");
            Assert.AreEqual(21, TileGenerator.BalancedWeight(on, EdgeType.Circle, null), "Sayaç yoksa ölçeksiz");
            int[] extreme = { 0, 1000, 1000, 1000 };
            Assert.LessOrEqual(TileGenerator.BalancedWeight(on, EdgeType.Circle, extreme), 8400, "En çok ×4");
            Assert.GreaterOrEqual(TileGenerator.BalancedWeight(on, EdgeType.Triangle, extreme), 1, "En az 1");
            Assert.Throws<ArgumentException>(() => Config(101));
        }

        [Test]
        public void DeckBalanceZero_KeepsTodaysDeck()
        {
            // Denge 0 iken deste, sayaçsız üretimle (Paket G öncesi deste) birebir aynı.
            GameConfig off = Config(0);
            var zero = new TileDeck(77, off);
            var random = new SeededRandom(77);
            for (int i = 0; i < off.StartingDeckSize; i++)
            {
                Assert.AreEqual(TileGenerator.Generate(random, off), zero.Peek(i));
            }
        }

        [Test]
        public void DeckBalance_NarrowsTheNeedSpread()
        {
            double off = 0, on = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                off += Spread(new TileDeck(seed, Config(0)));
                on += Spread(new TileDeck(seed, Config(100)));
            }
            Assert.Less(on, off * 0.6, "Deste dengesi dört ihtiyacın kenar farkını belirgin azaltmalı");
        }

        [Test]
        public void DeckBalance_IsUndoSafe()
        {
            // Ödül karoları dengeyle üretilir; geri alınıp yeniden kazanılınca aynı karolar gelmeli.
            var deck = new TileDeck(5, Config(100));
            for (int i = 0; i < 10; i++) deck.TryDraw(out _);
            TileSourceState state = deck.SaveState();
            deck.AddTiles(4);
            var first = Enumerable.Range(0, deck.Remaining).Select(deck.Peek).ToList();
            deck.RestoreState(state);
            deck.AddTiles(4);
            var second = Enumerable.Range(0, deck.Remaining).Select(deck.Peek).ToList();
            CollectionAssert.AreEqual(first, second);
        }

        private static double Spread(TileDeck deck)
        {
            var counts = new int[4];
            for (int i = 0; deck.TryPeek(i, out Tile tile); i++)
            {
                TileGenerator.CountNeedEdges(tile, counts);
            }
            double mean = counts.Average();
            return mean > 0 ? (counts.Max() - counts.Min()) / mean : 0;
        }

        private static GameConfig Config(int balance)
        {
            return BalanceConfigKeys.Apply(GameConfig.Default,
                new Dictionary<string, string> { { "desteDengesi", balance.ToString() } }, "deneme");
        }
    }
}
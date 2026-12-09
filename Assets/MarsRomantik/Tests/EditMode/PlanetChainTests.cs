using System.Collections.Generic;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Gezegen zinciri (sonsuz mod, Ege 2026-12-07): gezegenler büyür, karolar taşınır, skor birikir, tema değişir.</summary>
    public class PlanetChainTests
    {
        private readonly List<Object> _created = new List<Object>();
        private PlacementController _controller;
        private HudView _hud;
        private MemoryHighScoreStore _chainScores;

        [SetUp]
        public void SetUp()
        {
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            GameSettings.Current.TutorialDone = true;
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            LevelProgress.Current.Complete(1); // zincir Globle 1 kaplanınca açılır
            LevelProgress.Current.Select(1);
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var material = new Material(Shader.Find("Unlit/Color"));
            _created.Add(material);
            var host = new GameObject("Zincir testi");
            _created.Add(host);
            host.AddComponent<MapView>().Configure(palette, material, 1f);
            _controller = host.AddComponent<PlacementController>();
            _controller.HighScores = new MemoryHighScoreStore();
            _chainScores = new MemoryHighScoreStore();
            _controller.ChainScores = _chainScores;
            _hud = host.AddComponent<HudView>();
            _hud.Configure(_controller, null, null);
            _controller.Begin(new ListSource(new[] { Tile.Uniform(EdgeType.Neutral) }));
            _hud.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _controller.LeaveDaily();
            _hud.Unbind();
            _hud.ReleaseResources();
            _controller.ReleaseResources();
            foreach (Object item in _created)
            {
                Object.DestroyImmediate(item);
            }
            _created.Clear();
            ChainTheme.Set(-1);
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
        }

        [Test]
        public void Chain_IsLocked_UntilGlobleOneIsCovered()
        {
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            _hud.ShowMainMenu();
            Assert.IsTrue(_hud.TryGetButton(HudButton.Chain, out HudButtonSlot locked));
            Assert.IsFalse(locked.Enabled, "Yeni oyuncu eğitimi atlamasın");
            StringAssert.Contains("Globle 1", locked.Label);
            Assert.IsFalse(_hud.Press(HudButton.Chain));
            Assert.IsFalse(_controller.IsChain);
        }

        [Test]
        public void Stages_GrowToGlobleFour_AndThemesCycle()
        {
            Assert.AreEqual(1, PlanetChain.LevelOf(1));
            Assert.AreEqual(3, PlanetChain.LevelOf(3));
            Assert.AreEqual(4, PlanetChain.LevelOf(4));
            Assert.AreEqual(4, PlanetChain.LevelOf(9), "Sonrası hep 384 hücre");
            Assert.AreEqual(0, PlanetChain.ThemeOf(1));
            Assert.AreEqual(0, PlanetChain.ThemeOf(1 + PlanetChain.ThemeCount), "Temalar döner");
            Assert.AreNotEqual(PlanetChain.SeedFor(5, 1), PlanetChain.SeedFor(5, 2));
            Assert.AreNotEqual(ChainTheme.BackgroundOf(0), ChainTheme.BackgroundOf(1));
        }

        [Test]
        public void Chain_StartsThemed_AndLeavingRestoresTheDefaultColors()
        {
            Color lavender = BauhausPalette.Background;
            _hud.ShowMainMenu();
            Assert.IsTrue(_hud.TryGetButton(HudButton.Chain, out HudButtonSlot button));
            Assert.AreEqual("Planet chain", button.Label);
            Assert.IsTrue(_hud.Press(HudButton.Chain));
            Assert.IsTrue(_controller.IsChain);
            Assert.AreEqual(1, _controller.ChainStage);
            Assert.AreEqual(12, _controller.Session.Map.Planet.CellCount, "Globle 1'den başlar");
            Assert.AreEqual(0, ChainTheme.Current);
            Assert.AreEqual(ChainTheme.BackgroundOf(0), BauhausPalette.Background, "Zemin temanın rengi");
            Assert.AreEqual(lavender, BauhausPalette.Background, "İlk gezegen mor (lavanta)");

            _controller.Begin(false); // ana menüye dönüş
            Assert.IsFalse(_controller.IsChain);
            Assert.AreEqual(lavender, BauhausPalette.Background, "Globle 1'in rengi");
        }

        [Test]
        public void EachLevel_HasItsOwnPlanetAndBackgroundColor_InOrder()
        {
            // Ege, 2026-12-08: mor, turuncu, yeşil, mavi, kırmızı.
            for (int theme = 0; theme < PlanetChain.ThemeCount; theme++)
            {
                for (int other = theme + 1; other < PlanetChain.ThemeCount; other++)
                {
                    Assert.AreNotEqual(ChainTheme.PlanetOf(theme), ChainTheme.PlanetOf(other));
                    Assert.AreNotEqual(ChainTheme.BackgroundOf(theme), ChainTheme.BackgroundOf(other));
                }
            }
            float Hue(Color c)
            {
                Color.RGBToHSV(c, out float h, out _, out _);
                return h * 360f;
            }
            Assert.That(Hue(ChainTheme.PlanetOf(0)), Is.InRange(240f, 290f), "mor");
            Assert.That(Hue(ChainTheme.PlanetOf(1)), Is.InRange(15f, 45f), "turuncu");
            Assert.That(Hue(ChainTheme.PlanetOf(2)), Is.InRange(90f, 160f), "yeşil");
            Assert.That(Hue(ChainTheme.PlanetOf(3)), Is.InRange(200f, 235f), "mavi");
            Assert.That(Hue(ChainTheme.PlanetOf(4)), Is.InRange(340f, 360f).Or.InRange(0f, 10f), "kırmızı");

            for (int level = 1; level <= 4; level++)
            {
                LevelProgress.Current.Complete(level - 1 < 1 ? 1 : level - 1);
                LevelProgress.Current.Select(level);
                _controller.Begin(false);
                Assert.AreEqual(level - 1, ChainTheme.Current, "Globle " + level);
                Assert.AreEqual(ChainTheme.PlanetOf(level - 1), BauhausPalette.Planet);
            }
        }

        [Test]
        public void CoveringAPlanet_CarriesTilesToTheNextOne_AndTheEndRecordsTheTotal()
        {
            int chainSeed = CoveringChainSeed();
            typeof(PlacementController).GetField("seed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(_controller, chainSeed);
            _controller.BeginChain();
            GameConfig first = LevelProgress.ConfigFor(GameConfig.Default, 1);
            Core.Sim.BotSimulation.Play(Core.Sim.BotKind.Matcher, PlanetChain.SeedFor(chainSeed, 1), first, _controller.Session);
            Assert.IsTrue(_controller.Session.Map.IsFull, "İlk gezegen kaplandı");
            Assert.IsTrue(_controller.ChainCleared);
            Assert.IsFalse(_controller.HasHighScoreResult, "Normal rekora girmez");
            Assert.AreEqual(0, _controller.LastUnlockedLevel, "Kilit açmaz");
            StringAssert.StartsWith("Planet 1 covered!", _hud.ShownText);
            StringAssert.Contains("Next: Globle 2", _hud.ShownText);
            Assert.IsTrue(_hud.TryGetButton(HudButton.ChainNext, out HudButtonSlot next));
            Assert.AreEqual("Next planet", next.Label);

            int carried = _controller.Session.TilesLeft;
            int banked = _controller.Session.Score;
            Assert.IsTrue(_hud.Press(HudButton.ChainNext));
            Assert.AreEqual(2, _controller.ChainStage);
            Assert.AreEqual(96, _controller.Session.Map.Planet.CellCount);
            Assert.AreEqual(LevelProgress.ConfigFor(GameConfig.Default, 2).StartingDeckSize + carried, _controller.Session.TilesLeft,
                "Kendi destesi ve taşınan karolar");
            Assert.AreEqual(banked, _controller.ChainTotal, "Skor birikir");
            Assert.AreEqual(1, ChainTheme.Current, "İkinci gezegen başka tema");

            _controller.Session.EndGame();
            Assert.IsFalse(_controller.ChainCleared);
            Assert.IsTrue(_controller.HasChainResult);
            Assert.AreEqual(banked + _controller.Session.Score, _chainScores.Load().Score, "Toplam zincir rekoruna");
            StringAssert.StartsWith("Chain over", _hud.ShownText);
            StringAssert.Contains("Planets covered 1", _hud.ShownText);
            Assert.IsTrue(_hud.TryGetButton(HudButton.NewGame, out HudButtonSlot again));
            Assert.AreEqual("New chain", again.Label);
            Assert.IsTrue(_hud.Press(HudButton.NewGame));
            Assert.AreEqual(1, _controller.ChainStage, "Yeni zincir baştan");
        }

        private static int CoveringChainSeed()
        {
            GameConfig config = LevelProgress.ConfigFor(GameConfig.Default, 1);
            for (int seed = 1; seed < 400; seed++)
            {
                if (Core.Sim.BotSimulation.Play(Core.Sim.BotKind.Matcher, PlanetChain.SeedFor(seed, 1), config).PlanetFull)
                {
                    return seed;
                }
            }
            Assert.Fail("Uygun tohum bulunamadı");
            return 0;
        }
    }
}

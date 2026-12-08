using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Günlük gezegen (Ege, 2026-12-03): aynı gün aynı deste, ayrı kayıt ve seri, kilit açmaz, rekora girmez.</summary>
    public class DailyPlanetTests
    {
        private const int Day = 20261203;
        private readonly List<Object> _created = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            GameSettings.Current.TutorialDone = true;
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            DailyRecord.Current = new DailyRecord(new MemorySettingsStore());
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object item in _created)
            {
                Object.DestroyImmediate(item);
            }
            _created.Clear();
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            DailyRecord.Current = new DailyRecord(new MemorySettingsStore());
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
        }

        [Test]
        public void Seed_DependsOnlyOnTheDay()
        {
            Assert.AreEqual(DailyPlanet.SeedFor(Day), DailyPlanet.SeedFor(Day), "Herkes aynı deste");
            var seeds = new HashSet<int>();
            for (int key = 20261201; key <= 20261231; key++)
            {
                Assert.AreNotEqual(0, DailyPlanet.SeedFor(key));
                seeds.Add(DailyPlanet.SeedFor(key));
            }
            Assert.AreEqual(31, seeds.Count, "Her gün başka deste");
            Assert.AreEqual(20261203, DailyPlanet.KeyOf(new System.DateTime(2026, 12, 3)));
            Assert.AreEqual(20261130, DailyPlanet.PreviousDay(20261201), "Ay başı");
            Assert.AreEqual(20251231, DailyPlanet.PreviousDay(20260101), "Yıl başı");
            Assert.AreEqual("Dec 3", DailyPlanet.Label(Day));
        }

        [Test]
        public void Record_KeepsTheBestOfTheDay_AndCountsTheStreak()
        {
            var record = new DailyRecord(new MemorySettingsStore());
            Assert.IsFalse(record.TryGetBest(Day, out _));
            Assert.AreEqual(0, record.StreakOn(Day));

            DailyResult first = record.Submit(20261201, 1000);
            Assert.IsTrue(first.IsNewBest);
            Assert.AreEqual(1, first.Streak);
            Assert.AreEqual(2, record.Submit(20261202, 800).Streak, "Ertesi gün seri sürer");
            DailyResult again = record.Submit(20261202, 700);
            Assert.IsFalse(again.IsNewBest);
            Assert.AreEqual(800, again.Best, "Günün en iyisi kalır");
            Assert.AreEqual(2, again.Streak, "Aynı gün seri artmaz");
            Assert.IsTrue(record.Submit(20261202, 900).IsNewBest);
            Assert.AreEqual(2, record.StreakOn(Day), "Dün oynandı: seri bugün de sayılır");
            Assert.AreEqual(0, record.StreakOn(20261205), "Bir gün atlandı: seri koptu");
            Assert.AreEqual(1, record.Submit(20261205, 500).Streak, "Yeniden başlar");
        }

        [Test]
        public void SavedGame_KeepsTheDay()
        {
            var saved = new SavedGame(GameConfig.RulesVersion, 2, 99, 5, 96, new[] { 1, 2, 3 }, Day);
            Assert.IsTrue(SavedGame.TryParse(saved.Serialize(), out SavedGame back));
            Assert.AreEqual(Day, back.Daily);
            Assert.AreEqual(new[] { 1, 2, 3 }, back.Actions);
            var normal = new SavedGame(GameConfig.RulesVersion, 1, 99, 5, 24, new[] { 4 });
            Assert.IsTrue(SavedGame.TryParse(normal.Serialize(), out SavedGame plain));
            Assert.AreEqual(0, plain.Daily);
            Assert.AreEqual(normal.Serialize().Split(';').Length, 7, "Normal kayıt eski biçimde");
            Assert.AreEqual("Continue · Daily Dec 3 5/96", HudView.ContinueLabel(saved));
        }

        [Test]
        public void MenuButton_IsLockedUntilGlobleTwo_ThenShowsTheDayAndBest()
        {
            var progress = new LevelProgress(new MemorySettingsStore());
            var record = new DailyRecord(new MemorySettingsStore());
            HudButtonSlot locked = HudView.DailyButton(progress, record, Day, false);
            Assert.IsFalse(locked.Enabled, "Globle 1 bitmeden kapalı");
            StringAssert.Contains("Globle 1", locked.Label);
            progress.Complete(1);
            Assert.AreEqual("Daily planet · Dec 3", HudView.DailyButton(progress, record, Day, false).Label);
            record.Submit(Day - 1, 10);
            record.Submit(Day, 4210);
            var evening = new System.DateTime(2026, 12, 3, 18, 48, 0, System.DateTimeKind.Utc);
            HudButtonSlot played = HudView.DailyButton(progress, record, Day, false, evening);
            Assert.IsTrue(played.Enabled);
            Assert.AreEqual("Daily planet · best 4210 · 2 days · new in 5h", played.Label, "Yenisine kalan süre (2026-12-08)");
            Assert.AreEqual("Next daily planet in 5h 12m", HudView.DailyCountdownLine(evening));
            Assert.AreEqual("42m", HudView.DailyNextShort(new System.DateTime(2026, 12, 3, 23, 18, 0, System.DateTimeKind.Utc)));
            Assert.AreEqual("1m", DailyPlanet.Countdown(System.TimeSpan.FromSeconds(5)));
            Assert.AreEqual("24h 0m", DailyPlanet.Countdown(DailyPlanet.UntilNext(new System.DateTime(2026, 12, 3, 0, 0, 0, System.DateTimeKind.Utc))));
        }

        [Test]
        public void DailyGame_UsesTheDaysDeck_AndWritesOnlyTheDailyRecord()
        {
            LevelProgress.Current.Complete(1);
            LevelProgress.Current.Select(1);
            var scores = new MemoryHighScoreStore();
            var saves = new MemorySavedGameStore();
            PlacementController controller = NewController(scores, saves, out HudView hud);
            controller.DailyDayOverride = Day;
            hud.ShowMainMenu();
            Assert.IsTrue(hud.TryGetButton(HudButton.Daily, out HudButtonSlot button) && button.Enabled);
            Assert.IsTrue(hud.Press(HudButton.Daily));
            Assert.AreEqual(MenuScreen.None, hud.Screen, "Oyuna geçildi");
            Assert.IsTrue(controller.IsDaily);
            Assert.AreEqual(DailyPlanet.SeedFor(Day), controller.Seed);
            Assert.AreEqual(96, controller.Session.Map.Planet.CellCount, "Globle 2");
            Assert.AreEqual(1, LevelProgress.Current.Selected, "Seçili seviye değişmedi");

            // Aynı günün iki oyunu aynı desteyle başlar.
            var expected = new TileDeck(DailyPlanet.SeedFor(Day), LevelProgress.ConfigFor(GameConfig.Default, DailyPlanet.Level));
            Assert.AreEqual(expected.Peek(0), controller.Session.Hand);

            PlaceAnywhere(controller.Session);
            Assert.IsTrue(SavedGame.TryParse(saves.Load(), out SavedGame saved));
            Assert.AreEqual(Day, saved.Daily, "Kayıt günlük oyunu bilir");

            controller.Session.EndGame();
            Assert.IsTrue(controller.HasDailyResult);
            Assert.IsFalse(controller.HasHighScoreResult, "Rekor tablosuna girmez");
            Assert.AreEqual(0, scores.LoadTable().Count);
            Assert.IsTrue(DailyRecord.Current.TryGetBest(Day, out int best));
            Assert.AreEqual(controller.Session.Score, best);
            Assert.AreEqual(0, controller.LastUnlockedLevel, "Kilit açmaz");
            StringAssert.StartsWith("Daily planet · Dec 3", hud.ShownText);
            StringAssert.Contains("New daily best!", hud.ShownText);
            Assert.IsTrue(hud.TryGetButton(HudButton.NewGame, out HudButtonSlot again));
            Assert.AreEqual("Daily again", again.Label);

            Assert.IsTrue(hud.Press(HudButton.NewGame));
            Assert.IsTrue(controller.IsDaily, "Yeniden başlat aynı günün gezegeni");
            Assert.AreEqual(DailyPlanet.SeedFor(Day), controller.Seed);
            controller.Begin(false); // ana menüye dönüş
            Assert.IsFalse(controller.IsDaily);
        }

        [Test]
        public void DailyContinue_KeepsTheDailyMode()
        {
            LevelProgress.Current.Complete(1);
            var saves = new MemorySavedGameStore();
            PlacementController first = NewController(new MemoryHighScoreStore(), saves, out _);
            first.DailyDayOverride = Day;
            first.BeginDaily();
            PlaceAnywhere(first.Session);
            PlaceAnywhere(first.Session);

            PlacementController second = NewController(new MemoryHighScoreStore(), saves, out HudView hud);
            hud.ShowMainMenu();
            Assert.IsTrue(hud.TryGetButton(HudButton.Continue, out HudButtonSlot cont));
            StringAssert.StartsWith("Continue · Daily Dec 3", cont.Label);
            Assert.IsTrue(hud.Press(HudButton.Continue));
            Assert.IsTrue(second.IsDaily);
            Assert.AreEqual(first.Session.Map.Count, second.Session.Map.Count);
        }

        private PlacementController NewController(IHighScoreStore scores, ISavedGameStore saves, out HudView hud)
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("Günlük test");
            _created.Add(host);
            var mapView = host.AddComponent<MapView>();
            mapView.Configure(palette, null, 1f);
            var controller = host.AddComponent<PlacementController>();
            controller.HighScores = scores;
            controller.SavedGames = saves;
            hud = host.AddComponent<HudView>();
            hud.Configure(controller, null, null);
            controller.Begin(new ListSource(new[] { Tile.Uniform(EdgeType.Neutral), Tile.Uniform(EdgeType.Neutral) }));
            hud.Bind();
            return controller;
        }

        private static void PlaceAnywhere(PlacementSession session)
        {
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                {
                    return;
                }
            }
            Assert.IsTrue(session.TrySendHandToBottom(), "Konamadı, alta gönderildi");
        }
    }
}

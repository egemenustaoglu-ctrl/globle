using System.Collections.Generic;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Başarımlar (Ege, 2026-12-07): koşullar, bir kez kazanılma, oyun sonu satırları ve başarımlar ekranı.</summary>
    public class AchievementTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object item in _created)
            {
                Object.DestroyImmediate(item);
            }
            _created.Clear();
            AchievementBook.Current = new AchievementBook(new MemorySettingsStore());
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
        }

        [Test]
        public void Conditions_MatchTheirDescriptions()
        {
            var plain = new GameStats(2, false, 100, 0, 0, 0, 0, 0, 0);
            CollectionAssert.AreEqual(new[] { Achievement.FirstGame }, Achievements.EarnedBy(plain));
            var big = new GameStats(4, true, 6000, 8, 15, 3, 12, 3, 3);
            List<Achievement> all = Achievements.EarnedBy(big);
            Assert.IsTrue(all.Contains(Achievement.CoverGlobleFour));
            Assert.IsFalse(all.Contains(Achievement.CoverGlobleOne), "Yalnızca o gezegen");
            foreach (Achievement a in new[] { Achievement.QuestMaster, Achievement.Perfectionist, Achievement.StarGazer,
                         Achievement.LongLine, Achievement.HighFlyer, Achievement.DailyStreak, Achievement.ChainThree })
            {
                Assert.IsTrue(all.Contains(a), a.ToString());
            }
            Assert.IsFalse(Achievements.Earned(Achievement.QuestMaster, new GameStats(1, false, 0, 7, 0, 0, 0, 0, 0)), "Sınırın altı");
            for (int i = 0; i < Achievements.Count; i++)
            {
                Assert.IsNotEmpty(Achievements.Name((Achievement)i));
                Assert.IsNotEmpty(Achievements.Description((Achievement)i));
            }
        }

        [Test]
        public void Book_UnlocksOnce()
        {
            var book = new AchievementBook(new MemorySettingsStore());
            var stats = new GameStats(1, true, 10, 0, 0, 0, 0, 0, 0);
            CollectionAssert.AreEqual(new[] { Achievement.FirstGame, Achievement.CoverGlobleOne }, book.Unlock(stats));
            Assert.IsEmpty(book.Unlock(stats), "İkinci kez yeni değil");
            Assert.AreEqual(2, book.UnlockedCount);
            Assert.AreEqual("+ Little world: Cover all of Globle 1", HudView.AchievementLine(Achievement.CoverGlobleOne, true));
            Assert.AreEqual("- Giant: Cover all of Globle 4", HudView.AchievementLine(Achievement.CoverGlobleFour, false));
        }

        [Test]
        public void GameOver_ShowsNewAchievements_AndTheScreenListsThemAll()
        {
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            GameSettings.Current.TutorialDone = true;
            AchievementBook.Current = new AchievementBook(new MemorySettingsStore());
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("Başarım testi");
            _created.Add(host);
            host.AddComponent<MapView>().Configure(palette, null, 1f);
            var controller = host.AddComponent<PlacementController>();
            controller.HighScores = new MemoryHighScoreStore();
            var hud = host.AddComponent<HudView>();
            hud.Configure(controller, null, null);
            controller.Begin(new ListSource(new[] { Tile.Uniform(EdgeType.Neutral) }));
            hud.Bind();
            controller.Begin();
            controller.Session.EndGame();
            CollectionAssert.Contains(controller.LastAchievements, Achievement.FirstGame);
            StringAssert.Contains("Achievement: First steps", hud.ShownText);

            controller.Begin();
            controller.Session.EndGame();
            Assert.IsEmpty(controller.LastAchievements, "Aynı başarım bir daha gelmez");

            hud.ShowMainMenu();
            Assert.IsTrue(hud.Press(HudButton.HighScores));
            Assert.IsTrue(hud.TryGetButton(HudButton.Achievements, out HudButtonSlot button));
            Assert.AreEqual("Achievements 1/" + Achievements.Count, button.Label);
            Assert.IsTrue(hud.Press(HudButton.Achievements));
            Assert.AreEqual(MenuScreen.Achievements, hud.Screen);
            StringAssert.Contains("+ First steps", hud.ShownText);
            StringAssert.Contains("- Giant", hud.ShownText);
            hud.Back();
            Assert.AreEqual(MenuScreen.HighScores, hud.Screen, "Rekorlara döner");
            hud.Unbind();
            hud.ReleaseResources();
            controller.ReleaseResources();
        }
    }
}

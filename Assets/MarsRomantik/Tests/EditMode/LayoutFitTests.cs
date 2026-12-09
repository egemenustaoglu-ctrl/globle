using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Play;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// QA (2026-12-07): yeni satırlar (renk kareleri, özet, günlük, zincir, başarım) ve düğmeler (Share, Daily, Chain)
    /// eklendi; en kalabalık kutular da 640×360 mantıksal ekrana sığmalı.
    /// </summary>
    public class LayoutFitTests
    {
        private static void AssertFits(List<string> lines, List<HudButtonSlot> buttons, int secondLineScale, string what)
        {
            var buffer = new MeshBuffer();
            // Oyun sonu kutuları (ikinci satır büyük) yeni düzende: asıl düğme tam genişlik, öbürleri yan yana (2026-12-08).
            UnityEngine.RectInt panel = HudView.AddMenu(buffer, secondLineScale == 2 ? HudView.MuteDetails(lines) : lines, buttons,
                HudButton.None, null, secondLineScale, -1, secondLineScale == 2);
            int half = PixelDisplay.DefaultHeight / 2;
            Assert.LessOrEqual(panel.yMax + 2, half, what + ": üstten taşmaz (kutu " + panel.height + " piksel)");
            Assert.GreaterOrEqual(panel.yMin - 2, -half, what + ": alttan taşmaz");
            Assert.LessOrEqual(panel.width, PixelDisplay.DefaultWidth - 8, what + ": yandan taşmaz");
        }

        private static HudButtonSlot B(HudButton id, string label) => new HudButtonSlot(id, label, true, default);

        private static readonly string Swatch = HudView.SwatchMark + "CCCCTTTSSSPPWWWEEEEE";
        private const string Summary = "Biggest patch 124 sides · Longest line 18 · Perfect 27";

        [Test]
        public void BusiestGameOverBoxes_FitTheScreen()
        {
            var normalButtons = new List<HudButtonSlot>
            {
                B(HudButton.NewGame, "New game"), B(HudButton.Share, HudView.SharedLabel), B(HudButton.ViewPlanet, HudView.ViewPlanetLabel),
                B(HudButton.HighScores, "High scores"),
                B(HudButton.Settings, "Settings"), B(HudButton.MainMenu, "Main menu"),
            };
            // Kaplanamadı: açma hedefi, rekor ve sıra, başarımlar.
            AssertFits(new List<string>
            {
                "Game over", "Score 23456", Swatch, Summary, "Cover all 384 cells to unlock Globle 5", "Planet 311/384",
                "Tiles placed 310   Quests 21", "High score 25000", "Rank 3 in high scores", "Achievements: Quest master, Perfectionist, Long line",
            }, normalButtons, 2, "kaplanamayan oyun");

            // Yeni gezegen açıldı: iki yönlendirme düğmesi.
            var unlockButtons = new List<HudButtonSlot>(normalButtons);
            HudView.UnlockButtons(unlockButtons, 3);
            AssertFits(new List<string>
            {
                HudView.UnlockTitle, "Score 12345", Swatch, Summary, "Globle 3 unlocked: 216 cells", "Planet complete! Score x1.5",
                "Tiles placed 95   Quests 9", "New high score!", "Achievements: Home planet, First steps",
            }, unlockButtons, 2, "yeni gezegen");

            // Zincirde gezegen kaplandı.
            var chainButtons = new List<HudButtonSlot>(normalButtons) { [0] = B(HudButton.ChainNext, "Next planet") };
            var chain = new List<string> { "Game over", "Score 23456", "Planet complete! Score x1.5", "Tiles placed 310   Quests 21" };
            HudView.ChainClearedLines(chain, 4, 98765, 37);
            chain.Insert(2, Swatch);
            chain.Insert(3, Summary);
            chain.Add("Achievements: Giant, Chain reaction");
            AssertFits(chain, chainButtons, 2, "zincir");

            // Günlük gezegen.
            AssertFits(new List<string>
            {
                HudView.DailyTitle(20261231), "Score 23456", Swatch, Summary, "Today's best 25000   Streak 12 days", "Next daily planet in 23h 59m", "Planet 95/96",
                "Tiles placed 94   Quests 12", "Achievements: Regular, High flyer",
            }, normalButtons, 2, "günlük");
        }

        [Test]
        public void GameOverBox_PrimaryButtonOnTop_OthersSideBySide()
        {
            var buttons = new List<HudButtonSlot>
            {
                B(HudButton.NewGame, "New game"), B(HudButton.Share, HudView.SharedLabel), B(HudButton.HighScores, "High scores"),
                B(HudButton.Settings, "Settings"), B(HudButton.MainMenu, "Main menu"),
            };
            var slots = new List<HudButtonSlot>();
            UnityEngine.RectInt panel = HudView.AddMenu(new MeshBuffer(), new List<string> { "Game over", "Score 42" }, buttons,
                HudButton.None, slots, 2, -1, true);
            Assert.AreEqual(5, slots.Count, "her düğmenin tıklama alanı var");
            UnityEngine.RectInt main = slots[0].Rect;
            Assert.AreEqual(HudButton.NewGame, slots[0].Id);
            for (int i = 1; i < slots.Count; i++)
            {
                Assert.Less(slots[i].Rect.yMax, main.yMin, "küçük düğmeler asıl düğmenin altında");
                Assert.Less(slots[i].Rect.width, main.width, "küçük düğmeler asıl düğmeden dar");
                Assert.IsTrue(panel.Contains(new UnityEngine.Vector2Int(slots[i].Rect.xMin, slots[i].Rect.yMin)), "kutunun içinde");
                for (int j = 1; j < i; j++)
                {
                    Assert.IsFalse(slots[i].Rect.Overlaps(slots[j].Rect), "düğmeler üst üste binmez");
                }
            }
            Assert.Less(slots.Count(s => s.Rect.y == slots[1].Rect.y), 5, "en çok iki sıra");
            Assert.Greater(slots.Count(s => s.Rect.y == slots[1].Rect.y), 1, "yan yana");
        }

        [Test]
        public void GameOverDetails_AreMuted_ResultLinesAreNot()
        {
            List<string> muted = HudView.MuteDetails(new List<string>
            {
                "Game over", "Score 42", Swatch, Summary, "Planet 40/96", "Globle 2 · 40/96", "Tiles placed 39   Quests 2",
                "New high score!", "Rank 3 in high scores", "Next daily planet in 5h 12m", "Cover all of Globle 2 to unlock Globle 3",
            });
            Assert.AreEqual("Game over", muted[0]);
            Assert.AreEqual("Score 42", muted[1]);
            Assert.AreEqual(Swatch, muted[2]);
            foreach (int detail in new[] { 3, 4, 5, 6, 8, 9 })
            {
                Assert.AreEqual(HudView.MutedMark, muted[detail].Substring(0, 1), muted[detail]);
            }
            Assert.AreEqual("New high score!", muted[7]);
            Assert.AreEqual("Cover all of Globle 2 to unlock Globle 3", muted[10]);
        }

        [Test]
        public void TopBanner_NeverRunsOverTheCornerPanels()
        {
            // QA (2026-12-09): "Well done! +5 tiles. Cover the planet!" skor kutusunun üstüne biniyordu.
            int width = PixelDisplay.DefaultHeight * 16 / 9;
            Assert.AreEqual(2, HudView.BannerScale(HudView.GuideDoneText, width), "Kısa kutlama büyük yazılır");
            foreach (string text in new[] { HudView.GuideDoneText, HudView.GuideDoneFillText, "Well done! +5 tiles. Cover the planet!", RewardTracker.NewBestText })
            {
                int scale = HudView.BannerScale(text, width);
                int half = (PixelFont.Measure(text) * scale + 14) / 2;
                Assert.LessOrEqual(half, width / 2 - HudView.BannerCornerReserve, text);
            }
        }

        [Test]
        public void FullHighScoresScreen_WithStatsButton_FitsTheScreen()
        {
            var lines = new List<string> { "High scores", HudView.Muted(LevelProgress.Label(4)), HudView.Muted(HudView.HighScoreHeader) };
            for (int i = 1; i <= 10; i++)
            {
                lines.Add(HudView.HighScoreRow(i, new HighScoreEntry(234567, 0, 384, "2026-12-31")));
            }
            var buttons = new List<HudButtonSlot>
            {
                B(HudButton.ClearScores, "Clear all? Press again"), B(HudButton.Achievements, "Achievements 12/12"),
                B(HudButton.Stats, "Stats"), B(HudButton.Back, "Back"),
            };
            AssertFits(lines, buttons, 1, "dolu rekor tablosu");
            AssertFits(new List<string>(new[] { "Stats" }.Concat(new PlayerStats(new MemorySettingsStore()).Lines())),
                new List<HudButtonSlot> { B(HudButton.Back, "Back") }, 1, "istatistik");
        }
        [Test]
        public void FullMainMenu_FitsTheScreen()
        {
            var buttons = new List<HudButtonSlot>
            {
                B(HudButton.Continue, "Continue · Daily Dec 31 311/384"), B(HudButton.Play, HudView.NewGameOverSaveText),
                B(HudButton.Daily, "Daily planet · best 25000 · 12 days"), B(HudButton.Chain, "Planet chain · best 123456"),
                B(HudButton.CycleLevel, HudView.LevelButtonLabel(4)), B(HudButton.HighScores, "High scores"),
                B(HudButton.Settings, "Settings"), B(HudButton.Quit, "Quit"),
            };
            AssertFits(new List<string> { HudView.GameTitle, "Globle 4 high score 25000" }, buttons, 1, "ana menü");
        }
    }
}

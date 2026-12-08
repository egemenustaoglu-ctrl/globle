using System.Collections.Generic;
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
            UnityEngine.RectInt panel = HudView.AddMenu(buffer, lines, buttons, HudButton.None, null, secondLineScale);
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
                B(HudButton.NewGame, "New game"), B(HudButton.Share, HudView.SharedLabel), B(HudButton.HighScores, "High scores"),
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

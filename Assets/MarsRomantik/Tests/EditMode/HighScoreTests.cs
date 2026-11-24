using System.Linq;
using MarsRomantik.Core.Play;
using MarsRomantik.Game.Play;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M4-3 en yüksek skor kaydı.</summary>
    public class HighScoreTests
    {
        [Test]
        public void Submit_FirstGame_IsNewBest_WithSeed()
        {
            var store = new MemoryHighScoreStore();
            HighScoreResult result = HighScoreResult.Submit(store, 30, 1234);
            Assert.IsTrue(result.IsNewBest);
            Assert.IsFalse(result.Previous.HasScore);
            Assert.AreEqual(30, store.Load().Score);
            Assert.AreEqual(1234, store.Load().Seed);
        }

        [Test]
        public void Submit_LowerOrEqualScore_KeepsRecord()
        {
            var store = new MemoryHighScoreStore();
            HighScoreResult.Submit(store, 30, 1);
            HighScoreResult equal = HighScoreResult.Submit(store, 30, 2);
            HighScoreResult lower = HighScoreResult.Submit(store, 12, 3);
            Assert.IsFalse(equal.IsNewBest, "Eşitlik rekor kırmaz");
            Assert.IsFalse(lower.IsNewBest);
            Assert.AreEqual(1, store.Load().Seed, "İlk ulaşan kalır");
            HighScoreResult higher = HighScoreResult.Submit(store, 31, 4);
            Assert.IsTrue(higher.IsNewBest);
            Assert.AreEqual(30, higher.Previous.Score);
            Assert.AreEqual(4, store.Load().Seed);
        }

        [Test]
        public void Hints_ShowForTheFirstFiveMoves_ThenStop()
        {
            var session = new PlacementSession(new FixedTileSource(MarsRomantik.Core.Tiles.Tile.Uniform(MarsRomantik.Core.Tiles.EdgeType.Circle)));
            StringAssert.Contains("rotate", HudText.Hint(session));
            foreach (MarsRomantik.Core.Grid.CellCoord cell in MarsRomantik.Core.Grid.CellCoord.Origin.Neighbors().Take(5))
            {
                Assert.IsNotEmpty(HudText.Hint(session));
                Assert.AreEqual(MarsRomantik.Core.Map.PlacementResult.Ok, session.TryPlaceHand(cell));
            }
            Assert.IsEmpty(HudText.Hint(session), "Beş hamleden sonra ipucu yok (UX turu: döndürme ve kamera ipuçları eklendi).");
            foreach (string hint in new[] { "Right click: rotate · Left click: place", "Score = your lowest need", "Esc: menu · Z: undo", HudText.Hint(null),
                         "Q / E or Shift+wheel: rotate", "Home: whole map · Wheel: zoom" })
            {
                foreach (char c in hint)
                {
                    Assert.IsTrue(c == ' ' || MarsRomantik.Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: '" + c + "'");
                }
            }
        }

        [Test]
        public void GameOverLines_ShowBottleneckAndEarnedTiles()
        {
            var session = new PlacementSession(new FixedTileSource(MarsRomantik.Core.Tiles.Tile.Uniform(MarsRomantik.Core.Tiles.EdgeType.Circle)));
            session.TryPlaceHand(MarsRomantik.Core.Grid.CellCoord.Origin.Neighbor(MarsRomantik.Core.Grid.CellEdge.LowerRight));
            session.EndGame();
            // En sade görünüm (2026-11-24): ihtiyaç dökümü, en uzun hat ve kazanılan karo yazmaz.
            string plain = string.Join("\n", HudView.Lines(session, false, 0));
            StringAssert.DoesNotContain("Longest line", plain);
            StringAssert.DoesNotContain("Tiles earned", plain);
            StringAssert.Contains("Tiles placed", plain);
            string text;
            try
            {
                MarsRomantik.Game.View.StylePrototype.UseClassic();
                text = string.Join("\n", HudView.Lines(session, false, 0));
            }
            finally
            {
                MarsRomantik.Game.View.StylePrototype.Reset();
            }
            StringAssert.DoesNotContain("Bottleneck", text, "Kural sürümü 11: skor ihtiyaçlardan gelmez");
            StringAssert.Contains("Longest line 0", text);
            StringAssert.DoesNotContain("Power", text, "Enerji kalktı (2026-11-20)");
            StringAssert.Contains("Tiles earned +0 (perfect)", text, "Görevsiz oyunda görev yazmaz.");
            foreach (char c in text)
            {
                Assert.IsTrue(c == ' ' || c == '\n' || MarsRomantik.Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: '" + c + "'");
            }
        }

        [Test]        public void NewSeed_IsNonZero_AndVaries()
        {
            // Gözden geçirme A1: oyuncunun başlattığı her oyun yeni tohumla (aynı desteyi ezberlemek olmasın).
            var seeds = new System.Collections.Generic.HashSet<int>();
            for (int i = 0; i < 20; i++)
            {
                int seed = PlacementController.NewSeed();
                Assert.AreNotEqual(0, seed);
                seeds.Add(seed);
            }
            Assert.Greater(seeds.Count, 15);
        }

        [Test]
        public void GameOverLines_ShowHighScore()
        {
            var session = new PlacementSession(new FixedTileSource(MarsRomantik.Core.Tiles.Tile.Uniform(MarsRomantik.Core.Tiles.EdgeType.Circle)));
            session.EndGame();
            var store = new MemoryHighScoreStore();
            HighScoreResult first = HighScoreResult.Submit(store, session.Score, 1);
            StringAssert.Contains("First score saved", string.Join("\n", HudView.Lines(session, false, 0, 0, true, first)));
            HighScoreResult second = HighScoreResult.Submit(store, session.Score, 2);
            StringAssert.Contains("High score " + session.Score,
                string.Join("\n", HudView.Lines(session, false, 0, 0, true, second)));
            HighScoreResult third = HighScoreResult.Submit(store, session.Score + 1, 3);
            StringAssert.Contains("New high score!", string.Join("\n", HudView.Lines(session, false, 0, 0, true, third)));
            StringAssert.DoesNotContain("rekor", string.Join("\n", HudView.Lines(session, false, 0)));
        }
    }
}
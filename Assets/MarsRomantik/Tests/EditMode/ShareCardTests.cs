using System.Collections.Generic;
using System.Linq;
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
    /// <summary>Paylaşılabilir sonuç (Ege, 2026-12-07): 20 renk karesi, kopyalanan metin ve oyun sonu düğmesi.</summary>
    public class ShareCardTests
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
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
        }

        [Test]
        public void Swatch_HasTwentySquares_InTheMapsProportions()
        {
            var empty = new CellMap(Planet.Get(1));
            Assert.AreEqual(new string('E', ShareCard.Squares), ShareCard.Swatch(empty), "Tek başlangıç karosu 48 hücrede yarım kareden az: hepsi boş");

            var session = new PlacementSession(new FixedTileSource(Tile.Uniform(EdgeType.Circle)), planet: Planet.Get(1));
            for (int move = 0; move < 100 && session.HasHand; move++)
            {
                CellCoord cell = session.Map.GetFrontierSorted().First();
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
            }
            Assert.IsTrue(session.Map.IsFull);
            Assert.AreEqual(new string('C', ShareCard.Squares), ShareCard.Swatch(session.Map), "Başlangıç karosu dışında hepsi daire (tek beyaz karo 48 hücrede yarım kareden az)");
            // Oyun sonu özeti (2026-12-07): bütün daireler tek alan.
            Assert.Greater(HudView.BiggestPatch(session.Map), 50);
            StringAssert.StartsWith("Biggest patch " + HudView.BiggestPatch(session.Map) + " sides · Longest line 0 · Perfect ",
                HudView.SummaryLine(session));

            var deck = new PlacementSession(new TileDeck(7, GameConfig.Default));
            for (int move = 0; move < 15 && deck.HasHand; move++)
            {
                foreach (CellCoord cell in deck.Map.GetFrontierSorted())
                {
                    if (deck.TryPlaceHand(cell) == PlacementResult.Ok)
                    {
                        break;
                    }
                }
            }
            string swatch = ShareCard.Swatch(deck.Map);
            Assert.AreEqual(ShareCard.Squares, swatch.Length);
            Assert.IsTrue(swatch.All(c => ShareCard.Order.IndexOf(c) >= 0));
            Assert.AreEqual(swatch, string.Concat(swatch.OrderBy(c => ShareCard.Order.IndexOf(c))), "Renk sırasıyla");
            Assert.Greater(swatch.Count(c => c == 'E'), 10, "16/96 kaplı: karelerin çoğu boş");
        }

        [Test]
        public void Text_HasTitleScoreSquaresAndPlanet()
        {
            var session = new PlacementSession(new FixedTileSource(Tile.Uniform(EdgeType.Circle)), planet: Planet.Get(1));
            CellCoord cell = session.Map.GetFrontierSorted().First();
            session.TryPlaceHand(cell);
            string text = ShareCard.Text("Globle 1", session, "Streak 3 days");
            string[] rows = text.Split('\n');
            Assert.AreEqual("Globle 1 · " + session.Score, rows[0]);
            Assert.AreEqual(2, rows.Count(r => r.Contains("⬛")), "İki kare sırası");
            StringAssert.StartsWith("Planet 2/48", rows[3]);
            Assert.AreEqual("Streak 3 days", rows[4]);
        }

        [Test]
        public void GameOver_ShareButton_CopiesTheResult()
        {
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            GameSettings.Current.TutorialDone = true;
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("Paylaşım testi");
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
            Assert.IsTrue(hud.TryGetButton(HudButton.Share, out HudButtonSlot share));
            Assert.AreEqual(HudView.ShareLabel, share.Label);
            StringAssert.Contains(HudView.SwatchMark, hud.ShownText, "Oyun sonu kutusunda renk kareleri");
            StringAssert.Contains("Biggest patch ", hud.ShownText, "Oyun sonu özeti");
            Assert.IsTrue(hud.Press(HudButton.Share));
            StringAssert.StartsWith("Globle 1 · " + controller.Session.Score, Clipboard.Last);
            Assert.IsTrue(hud.TryGetButton(HudButton.Share, out share));
            Assert.AreEqual(HudView.SharedLabel, share.Label, "Kopyalandı der");
            hud.Unbind();
            hud.ReleaseResources();
            controller.ReleaseResources();
        }
    }
}

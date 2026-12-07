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
    /// <summary>Kolaylıklar (Ege, 2026-12-07): üç adım geri alma, hep görünen el, kısayollar ve kontroller kartı.</summary>
    public class QualityOfLifeTests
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
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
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
            Assert.IsTrue(session.TrySendHandToBottom());
        }

        [Test]
        public void Undo_GoesBackThreeMoves_ToTheSameStateAsTheShorterGame()
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var session = PlacementSession.ForGame(GameConfig.Default, seed);
                for (int move = 0; move < 10 && !session.IsOver; move++)
                {
                    PlaceAnywhere(session);
                }
                var keep = session.Actions.Take(session.Actions.Count - PlacementSession.UndoDepth).ToList();
                for (int i = 0; i < PlacementSession.UndoDepth; i++)
                {
                    Assert.IsTrue(session.TryUndo(), "seed " + seed + ": geri alma " + (i + 1));
                }
                Assert.IsFalse(session.CanUndo, "Üçten fazla geri alınmaz");
                var replayed = PlacementSession.ForGame(GameConfig.Default, seed);
                Assert.IsTrue(replayed.Replay(keep));
                string where = "seed " + seed;
                Assert.AreEqual(replayed.Map.Count, session.Map.Count, where);
                Assert.AreEqual(replayed.Score, session.Score, where);
                Assert.AreEqual(replayed.TilesLeft, session.TilesLeft, where);
                Assert.AreEqual(replayed.Hand, session.Hand, where);
                Assert.AreEqual(replayed.PerfectCount, session.PerfectCount, where);
                Assert.AreEqual(replayed.Quests.CompletedCount, session.Quests.CompletedCount, where);
                CollectionAssert.AreEqual(keep, session.Actions, where);
                foreach (CellCoord cell in replayed.Map.OccupiedCells)
                {
                    Assert.IsTrue(session.Map.TryGetTile(cell, out Tile tile) && replayed.Map.TryGetTile(cell, out Tile other)
                        && tile.Equals(other), where + ": hücre " + cell.Index);
                }
                // Geri alınan hamleler yeniden oynanınca aynı oyun sürer.
                PlaceAnywhere(session);
                Assert.IsTrue(session.CanUndo);
            }
        }

        [Test]
        public void Hand_StaysParked_WhenThePointerLeavesThePlanet()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("El testi");
            _created.Add(host);
            host.AddComponent<MapView>().Configure(palette, null, 1f);
            var controller = host.AddComponent<PlacementController>();
            controller.Begin(new ListSource(new[] { Tile.Uniform(EdgeType.Neutral), Tile.Uniform(EdgeType.Neutral) }));
            CellCoord cell = controller.Session.Map.GetFrontierSorted().First();
            controller.HoverCellDirect(cell);
            Assert.IsTrue(controller.HasHover);
            controller.ClearHover();
            Assert.IsFalse(controller.HasHover, "Tıklama ve önizleme kapalı");
            Assert.IsTrue(controller.IsHandParked, "El son hücrede görünür kalır");
            controller.InputEnabled = false; // menü açıldı
            Assert.IsFalse(controller.IsHandParked, "Menüde gizlenir");
            controller.InputEnabled = true;
            Assert.IsTrue(controller.IsHandParked);
            controller.ReleaseResources();
        }

        [Test]
        public void PauseMenu_HasAControlsCard_AndMuteRestoresTheVolumes()
        {
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            GameSettings.Current.TutorialDone = true;
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("Kontroller testi");
            _created.Add(host);
            host.AddComponent<MapView>().Configure(palette, null, 1f);
            var controller = host.AddComponent<PlacementController>();
            var hud = host.AddComponent<HudView>();
            hud.Configure(controller, null, null);
            controller.Begin(new ListSource(new[] { Tile.Uniform(EdgeType.Neutral), Tile.Uniform(EdgeType.Neutral) }));
            hud.Bind();
            hud.TogglePause();
            Assert.IsTrue(hud.Press(HudButton.Controls));
            Assert.AreEqual(MenuScreen.Controls, hud.Screen);
            StringAssert.Contains("X: skip tile", hud.ShownText);
            StringAssert.Contains("Z: undo (up to 3 moves)", hud.ShownText);
            hud.Back();
            Assert.AreEqual(MenuScreen.None, hud.Screen, "Duraklatma menüsüne döner");

            GameSettings.Current.SetSoundVolume(70);
            GameSettings.Current.SetMusicVolume(40);
            hud.ToggleMute();
            Assert.AreEqual(0, GameSettings.Current.SoundVolume);
            Assert.AreEqual(0, GameSettings.Current.MusicVolume);
            hud.ToggleMute();
            Assert.AreEqual(70, GameSettings.Current.SoundVolume, "Eski düzey geri gelir");
            Assert.AreEqual(40, GameSettings.Current.MusicVolume);
            hud.Unbind();
            hud.ReleaseResources();
            controller.ReleaseResources();
        }
    }
}

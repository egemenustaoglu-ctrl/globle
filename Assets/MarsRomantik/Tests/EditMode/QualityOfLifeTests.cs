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
        public void RandomPlacesSkipsAndUndos_WithStarTiles_MatchAReplayOfTheRemainingActions()
        {
            // QA (2026-12-07): yıldız karo sık (her 4 karoda bir), alta gönderme (ücretli de) ve en çok üç adım geri alma
            // rastgele karışık; her durakta oturum, kalan eylemlerin baştan oynanmasıyla aynı olmalı.
            GameConfig config = GameConfig.Default.WithAdaptiveEvery(4);
            for (int seed = 1; seed <= 20; seed++)
            {
                var random = new System.Random(seed * 7919);
                var session = PlacementSession.ForGame(config, seed);
                for (int step = 0; step < 60 && !session.IsOver; step++)
                {
                    int roll = random.Next(10);
                    if (roll < 2 && session.CanUndo)
                    {
                        int undos = 1 + random.Next(PlacementSession.UndoDepth);
                        for (int u = 0; u < undos && session.CanUndo; u++)
                        {
                            Assert.IsTrue(session.TryUndo());
                        }
                    }
                    else if (roll < 3 && session.CanSendToBottom)
                    {
                        Assert.IsTrue(session.TrySendHandToBottom());
                    }
                    else
                    {
                        var cells = session.Map.GetFrontierSorted().Where(c => session.CheckHand(c) == PlacementResult.Ok).ToList();
                        if (cells.Count == 0)
                        {
                            if (!session.TrySendHandToBottom())
                            {
                                break;
                            }
                            continue;
                        }
                        session.RotateHandClockwise();
                        CellCoord pick = cells[random.Next(cells.Count)];
                        if (session.CheckHand(pick) != PlacementResult.Ok)
                        {
                            session.RotateHandCounterClockwise();
                        }
                        Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(pick), "seed " + seed + " adım " + step);
                    }
                    if (step % 6 == 5 && !session.IsOver)
                    {
                        AssertSameAsReplay(config, seed, session, "seed " + seed + " adım " + step);
                    }
                }
            }
        }

        private static void AssertSameAsReplay(GameConfig config, int seed, PlacementSession session, string where)
        {
            var replayed = PlacementSession.ForGame(config, seed);
            Assert.IsTrue(replayed.Replay(session.Actions), where + ": yeniden oynanır");
            Assert.AreEqual(replayed.Map.Count, session.Map.Count, where);
            Assert.AreEqual(replayed.Score, session.Score, where + ": skor");
            Assert.AreEqual(replayed.TilesLeft, session.TilesLeft, where + ": deste");
            Assert.AreEqual(replayed.FreeSendsLeft, session.FreeSendsLeft, where + ": haklar");
            // Geri alınan karo dönmüş haliyle ele döner (tasarım); baştan oynanan oyunda dönmemiştir: aynı karo, dönüş farkı serbest.
            bool sameHand = false;
            for (int turn = 0; turn < CellEdges.Count && !sameHand; turn++)
            {
                sameHand = replayed.Hand.Equals(session.Hand);
                replayed.RotateHandClockwise();
            }
            Assert.IsTrue(sameHand, where + ": el (" + session.Hand + " / " + replayed.Hand + ")");
            Assert.AreEqual(replayed.PerfectCount, session.PerfectCount, where);
            Assert.AreEqual(replayed.Quests.CompletedCount, session.Quests.CompletedCount, where + ": görev");
            Assert.AreEqual(replayed.Quests.OpenQuests.Count, session.Quests.OpenQuests.Count, where + ": açık görev");
            foreach (CellCoord cell in replayed.Map.OccupiedCells)
            {
                Assert.IsTrue(session.Map.TryGetTile(cell, out Tile tile) && replayed.Map.TryGetTile(cell, out Tile other)
                    && tile.Equals(other), where + ": hücre " + cell.Index);
            }
        }

        [Test]
        public void PressedButtons_SinkAPixel_AndMenusSlideIn()
        {
            // UX turu (2026-12-08): dokunuş hissi; çizim yeri kayar, tıklama alanı aynı kalır.
            var rect = new RectInt(10, 20, 40, 12);
            Assert.AreEqual(rect, HudView.PressShift(rect, HudButton.Play), "Basılmamış düğme yerinde");
            Assert.AreEqual(HudView.ScreenSlidePixels, HudView.ScreenSlide(0f), "Kutu kayarak başlar");
            Assert.AreEqual(0, HudView.ScreenSlide(HudView.ScreenSlideSeconds), "Sonra yerinde");
            Assert.Greater(HudView.ScreenSlide(HudView.ScreenSlideSeconds * 0.3f), HudView.ScreenSlide(HudView.ScreenSlideSeconds * 0.7f));
            Assert.AreEqual(0, HudView.ScreenSlide(-1f));
        }

        [Test]
        public void LastTiles_AreAnnounced_At3AndAtTheLastOne()
        {
            // UX turu (2026-12-08): oyun bir anda bitmiş gibi olmasın.
            var tiles = new Tile[6];
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i] = Tile.Uniform(EdgeType.Neutral);
            }
            var session = new PlacementSession(new ListSource(tiles), planet: Planet.Get(1));
            var warnings = new List<string>();
            session.MoveCompleted += report => warnings.Add(HudView.TilesWarning(session, report));
            while (session.HasHand)
            {
                PlaceAnywhere(session);
            }
            CollectionAssert.AreEqual(new[] { "", "", "3 tiles left", "", HudView.LastTileText, "" }, warnings,
                "6 → 5, 4, 3 (uyarı), 2, 1 (son karo), 0 (oyun bitti, uyarı yok)");
            Assert.AreEqual(string.Empty, HudView.TilesWarning(null, null));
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
            // UX turu (2026-12-08): "?" oyunun içinden kontroller kartını açar, Geri oyuna döner.
            hud.TickHover();
            Assert.IsTrue(hud.TryGetButton(HudButton.Help, out HudButtonSlot help));
            Assert.AreEqual(HudView.HelpLabel, help.Label);
            Assert.IsTrue(hud.Press(HudButton.Help));
            Assert.AreEqual(MenuScreen.Controls, hud.Screen);
            Assert.IsFalse(controller.InputEnabled, "Kart açıkken karo konmaz");
            hud.Back();
            Assert.AreEqual(MenuScreen.None, hud.Screen);
            Assert.IsFalse(hud.IsPaused, "Doğrudan oyuna döner");
            Assert.IsTrue(controller.InputEnabled);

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

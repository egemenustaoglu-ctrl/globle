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
    /// <summary>
    /// Kaydet ve devam et (Ege, 2026-11-29): yarım kalan oyun tohum ve eylemlerle saklanır; ana menüde "Continue" aynı
    /// oyunu yeniden kurar.
    /// </summary>
    public sealed class SavedGameTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object item in _created)
            {
                if (item is GameObject host)
                {
                    host.GetComponent<HudView>()?.Unbind();
                    host.GetComponent<HudView>()?.ReleaseResources();
                    host.GetComponent<PlacementController>()?.ReleaseResources();
                    host.GetComponent<MapView>()?.ReleaseResources();
                }
                Object.DestroyImmediate(item);
            }
            _created.Clear();
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
        }

        // Karışık bir oyun: döndürerek koyma, alta gönderme ve geri alma.
        private static void PlayMixed(PlacementSession session, int steps, int seed)
        {
            var random = new System.Random(seed);
            for (int step = 0; step < steps && session.HasHand && !session.IsOver; step++)
            {
                int roll = random.Next(100);
                if (roll < 12 && session.TrySendHandToBottom())
                {
                    continue;
                }
                if (roll >= 12 && roll < 20 && session.TryUndo())
                {
                    continue;
                }
                int turns = random.Next(CellEdges.Count);
                for (int t = 0; t < turns; t++)
                {
                    session.RotateHandClockwise();
                }
                bool placed = false;
                for (int r = 0; r < CellEdges.Count && !placed; r++)
                {
                    foreach (CellCoord cell in session.Map.GetFrontierSorted())
                    {
                        if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                        {
                            placed = true;
                            break;
                        }
                    }
                    if (!placed)
                    {
                        session.RotateHandClockwise();
                    }
                }
                if (!placed && !session.TrySendHandToBottom())
                {
                    break;
                }
            }
        }

        private static Tile Unrotated(PlacementSession session) =>
            session.Hand.RotatedClockwise((CellEdges.Count - session.HandRotation) % CellEdges.Count);

        private static void AssertSame(PlacementSession expected, PlacementSession actual)
        {
            Assert.AreEqual(expected.Score, actual.Score, "Skor");
            Assert.AreEqual(expected.Map.Count, actual.Map.Count, "Kaplanan hücre");
            Assert.AreEqual(expected.TilesLeft, actual.TilesLeft, "Kalan karo");
            Assert.AreEqual(expected.FreeSendsLeft, actual.FreeSendsLeft, "Alta gönderme hakkı");
            Assert.AreEqual(expected.PlacedCount, actual.PlacedCount);
            Assert.AreEqual(expected.HasHand, actual.HasHand);
            if (expected.HasHand)
            {
                // Eldeki karonun dönüşü saklanmaz (geri almadan sonra dönmüş kalabilir); karo aynı olmalı.
                Assert.AreEqual(Unrotated(expected), Unrotated(actual), "Eldeki karo");
            }
            for (int i = 0; i < expected.Map.Planet.CellCount; i++)
            {
                var cell = new CellCoord(expected.Map.Planet.Size, i);
                bool has = expected.Map.TryGetTile(cell, out Tile tile);
                Assert.AreEqual(has, actual.Map.TryGetTile(cell, out Tile other), "Hücre " + i);
                if (has)
                {
                    Assert.AreEqual(tile, other, "Hücre " + i + " karosu");
                }
            }
            if (expected.Quests != null)
            {
                Assert.AreEqual(expected.Quests.OpenQuests.Count, actual.Quests.OpenQuests.Count, "Açık görevler");
                Assert.AreEqual(expected.Quests.CompletedCount, actual.Quests.CompletedCount, "Biten görevler");
            }
        }

        [Test]
        public void Replay_RebuildsTheSameGame_WithSendsAndUndos()
        {
            foreach (int level in new[] { 1, 2, 3 })
            {
                GameConfig config = LevelProgress.ConfigFor(GameConfig.Default, level);
                PlacementSession played = PlacementSession.ForGame(config, 4242 + level);
                PlayMixed(played, 30, level);
                Assert.IsTrue(played.IsReplayable);

                PlacementSession rebuilt = PlacementSession.ForGame(config, 4242 + level);
                Assert.IsTrue(rebuilt.Replay(played.Actions), "Globle " + level + " yeniden oynandı");
                AssertSame(played, rebuilt);
                CollectionAssert.AreEqual(played.Actions, rebuilt.Actions);
            }
        }

        [Test]
        public void Undo_RemovesTheLastAction_AndTutorialChangesAreNotSaved()
        {
            PlacementSession session = PlacementSession.ForGame(GameConfig.Default, 7);
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                {
                    break;
                }
            }
            Assert.AreEqual(1, session.Actions.Count);
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(PlacementSession.SendAction, session.Actions[1]);
            Assert.IsTrue(session.TryUndo());
            Assert.AreEqual(1, session.Actions.Count, "Geri alınan eylem kayıttan çıkar");

            session.ReplaceHand(Tile.Uniform(EdgeType.Circle));
            Assert.IsFalse(session.IsReplayable, "Tutorial eli değiştirdi: kaydedilmez");
        }

        [Test]
        public void Replay_StopsOnAnImpossibleAction()
        {
            PlacementSession session = PlacementSession.ForGame(GameConfig.Default, 7);
            Assert.IsFalse(session.Replay(new[] { PlacementSession.PlaceAction(session.Map.StartCell, 0) }), "Dolu hücre");
            Assert.IsFalse(session.Replay(new[] { -5 }), "Bilinmeyen kod");
            Assert.IsFalse(session.Replay(new[] { 999999 }), "Gezegen dışı");
            Assert.AreEqual(0, session.Actions.Count);
        }

        [Test]
        public void Text_RoundTrips_AndBadTextIsRejected()
        {
            var saved = new SavedGame(GameConfig.RulesVersion, 2, -123456, 31, 96, new[] { 7, PlacementSession.SendAction, 42 });
            Assert.IsTrue(SavedGame.TryParse(saved.Serialize(), out SavedGame back));
            Assert.AreEqual(saved.RulesVersion, back.RulesVersion);
            Assert.AreEqual(2, back.Level);
            Assert.AreEqual(-123456, back.Seed);
            Assert.AreEqual(31, back.Covered);
            Assert.AreEqual(96, back.CellCount);
            CollectionAssert.AreEqual(saved.Actions, back.Actions);

            var empty = new SavedGame(1, 1, 1, 1, 24, null);
            Assert.IsTrue(SavedGame.TryParse(empty.Serialize(), out SavedGame none));
            Assert.AreEqual(0, none.Actions.Count);

            foreach (string bad in new[] { null, "", "G1;1;2", "X1;13;1;1;1;24;", "G1;13;a;1;1;24;", "G1;13;1;1;1;24;1,x" })
            {
                Assert.IsFalse(SavedGame.TryParse(bad, out _), "Bozuk: " + bad);
            }
        }

        private PlacementController NewController(ISavedGameStore saves, out HudView hud)
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("Kayıt testi");
            _created.Add(host);
            var mapView = host.AddComponent<MapView>();
            mapView.Configure(palette, null, 1f);
            var controller = host.AddComponent<PlacementController>();
            controller.HighScores = new MemoryHighScoreStore();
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

        [Test]
        public void Continue_FromTheMainMenu_RestoresTheGame_AfterAReload()
        {
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            GameSettings.Current.TutorialDone = true;
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            var saves = new MemorySavedGameStore();
            PlacementController first = NewController(saves, out HudView firstHud);
            Assert.IsFalse(first.HasSavedGame, "Kayıt yok");
            firstHud.ShowMainMenu();
            Assert.IsFalse(firstHud.TryGetButton(HudButton.Continue, out _), "Kayıt yokken Continue yok");

            first.Begin(); // gerçek oyun (Globle 1)
            PlacementSession played = first.Session;
            PlaceAnywhere(played);
            PlaceAnywhere(played);
            Assert.IsTrue(played.TrySendHandToBottom());
            PlaceAnywhere(played);
            Assert.IsNotEmpty(saves.Load(), "Her eylemden sonra kaydedildi");

            // Sayfa yenilendi: yeni denetleyici, aynı kayıt.
            PlacementController second = NewController(saves, out HudView hud);
            Assert.IsTrue(second.HasSavedGame);
            hud.ShowMainMenu();
            Assert.IsTrue(hud.TryGetButton(HudButton.Continue, out HudButtonSlot button), "Ana menüde Continue");
            Assert.AreEqual("Continue · Globle 1 " + played.Map.Count + "/48", button.Label);
            Assert.IsTrue(hud.TryGetButton(HudButton.Play, out HudButtonSlot play));
            Assert.AreEqual("New game", play.Label, "Play yeni oyun olduğunu söyler");

            Assert.IsTrue(hud.Press(HudButton.Continue));
            Assert.AreEqual(MenuScreen.None, hud.Screen, "Oyuna geçildi");
            Assert.IsTrue(second.IsContinued);
            Assert.IsTrue(second.IsRealGame, "Devam eden oyun rekora girer");
            AssertSame(played, second.Session);
            Assert.IsTrue(second.Session.CanUndo, "Son hamle devamdan sonra da geri alınabilir");

            // Oyun bitince kayıt silinir.
            second.Session.EndGame();
            Assert.IsEmpty(saves.Load());
            Assert.IsFalse(second.HasSavedGame);
        }

        [Test]
        public void NewGame_OverASave_AsksOnce_ThenDropsTheSave()
        {
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            GameSettings.Current.TutorialDone = true;
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            var saves = new MemorySavedGameStore();
            PlacementController first = NewController(saves, out _);
            first.Begin();
            PlaceAnywhere(first.Session);
            PlaceAnywhere(first.Session);

            PlacementController second = NewController(saves, out HudView hud);
            hud.ShowMainMenu();
            Assert.IsTrue(hud.Press(HudButton.Play));
            Assert.AreEqual(MenuScreen.Main, hud.Screen, "İlk basış yalnızca sorar");
            Assert.IsTrue(hud.TryGetButton(HudButton.Play, out HudButtonSlot play));
            Assert.AreEqual(HudView.NewGameOverSaveText, play.Label);
            Assert.IsTrue(second.HasSavedGame, "Kayıt henüz duruyor");

            Assert.IsTrue(hud.Press(HudButton.Play));
            Assert.AreEqual(MenuScreen.None, hud.Screen, "Yeni oyun başladı");
            Assert.IsFalse(second.HasSavedGame, "Kayıt silindi");
            Assert.IsEmpty(saves.Load());
            Assert.AreEqual(0, second.Session.PlacedCount);
            Assert.IsFalse(second.IsContinued);
        }

        [Test]
        public void OldRulesOrBrokenSave_IsDroppedQuietly()
        {
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            var saves = new MemorySavedGameStore();
            saves.Save(new SavedGame(GameConfig.RulesVersion - 1, 1, 5, 2, 24, new[] { 0 }).Serialize());
            PlacementController controller = NewController(saves, out _);
            Assert.IsFalse(controller.HasSavedGame, "Eski kural sürümü");
            Assert.IsEmpty(saves.Load(), "Silindi");

            saves.Save(new SavedGame(GameConfig.RulesVersion, 1, 5, 2, 24, new[] { 999999 }).Serialize());
            controller = NewController(saves, out _);
            Assert.IsFalse(controller.HasSavedGame, "Oynanamayan eylem");

            saves.Save(new SavedGame(GameConfig.RulesVersion, 3, 5, 2, 216, new int[0]).Serialize());
            controller = NewController(saves, out _);
            Assert.IsFalse(controller.HasSavedGame, "Kilitli seviye");
        }
    }
}

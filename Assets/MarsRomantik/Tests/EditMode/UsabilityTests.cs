using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.View;
using UnityEngine;
using MarsRomantik.Game.Play;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>İkinci kolaylık turu (Ege, 2026-12-08): undo sayacı, odak duraklatma, kamera, bakma modu, ipucu, istatistik.</summary>
    public class UsabilityTests
    {
        private readonly List<Object> _created = new List<Object>();
        private PlacementController _controller;
        private HudView _hud;
        private MapView _mapView;

        [SetUp]
        public void SetUp()
        {
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            PlayerStats.Current = new PlayerStats(new MemorySettingsStore());
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("Kolaylık testi");
            _created.Add(host);
            _mapView = host.AddComponent<MapView>();
            _mapView.Configure(palette, null, 1f);
            _controller = host.AddComponent<PlacementController>();
            _controller.HighScores = new MemoryHighScoreStore();
            _controller.Begin(new FixedTileSource(Tile.Uniform(EdgeType.Circle)));
            _hud = host.AddComponent<HudView>();
            _hud.Configure(_controller, null, null);
            _hud.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            AudioListener.pause = false;
            _hud.Unbind();
            _hud.ReleaseResources();
            _controller.ReleaseResources();
            _mapView.ReleaseResources();
            foreach (Object item in _created)
            {
                Object.DestroyImmediate(item);
            }
            _created.Clear();
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
        }

        [Test]
        public void LosingFocus_PausesTheGame_AndSilencesAudio_UntilFocusReturns()
        {
            Assert.IsFalse(_hud.IsPaused);
            Assert.IsTrue(_hud.CanAutoPause);
            _hud.HandleFocus(false);
            Assert.IsTrue(_hud.IsPaused, "oyun duraklar");
            Assert.IsTrue(AudioListener.pause, "ses susar");
            _hud.HandleFocus(true);
            Assert.IsFalse(AudioListener.pause, "ses geri gelir");
            Assert.IsTrue(_hud.IsPaused, "oyuncu Resume diyene kadar duraklatma kutusu bekler");
            _hud.HandleFocus(false);
            _hud.HandleFocus(true);
            Assert.IsTrue(_hud.IsPaused, "zaten duraklamışken ikinci kez kapanmaz");
        }

        [Test]
        public void ButtonTip_AppearsAfterTheMouseRestsOnAGameButton()
        {
            _hud.SimulateHover(HudButton.Undo);
            _hud.UpdateButtonTip(0f);
            _hud.UpdateButtonTip(HudView.TipDwellSeconds * 0.5f);
            Assert.AreEqual(string.Empty, _hud.ShownButtonTip, "hemen değil");
            _hud.UpdateButtonTip(HudView.TipDwellSeconds + 0.01f);
            Assert.AreEqual("Take back a move (Z)", _hud.ShownButtonTip);
            _hud.SimulateHover(HudButton.None);
            _hud.UpdateButtonTip(1f);
            Assert.AreEqual(string.Empty, _hud.ShownButtonTip, "düğmeden çıkınca kalkar");
        }

        [Test]
        public void ButtonTip_NotOnTouch_NorInMenus()
        {
            _hud.SimulateHover(HudButton.Undo, touch: true);
            _hud.UpdateButtonTip(0f);
            _hud.UpdateButtonTip(2f);
            Assert.AreEqual(string.Empty, _hud.ShownButtonTip, "parmakla dokunmada yok");
            Assert.AreEqual(string.Empty, HudView.ButtonTip(HudButton.Settings), "menü düğmesinde ipucu yok");
            foreach (HudButton id in new[] { HudButton.Menu, HudButton.Undo, HudButton.SendToBottom, HudButton.RotateTile, HudButton.Help })
            {
                Assert.IsNotEmpty(HudView.ButtonTip(id), id.ToString());
            }
        }

        [Test]
        public void LosingFocus_OnTheGameOverBox_DoesNotPause()
        {
            _controller.Session.EndGame();
            _hud.HandleFocus(false);
            Assert.IsFalse(_hud.IsPaused);
            _hud.HandleFocus(true);
        }

        [Test]
        public void CenterOnLastTile_TurnsTheCameraToTheLastPlacedTile_AtHomeZoom()
        {
            var cameraObject = new GameObject("Ortalama kamerası");
            _created.Add(cameraObject);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            CameraController orbit = cameraObject.AddComponent<CameraController>();
            camera.orthographicSize = 3f;
            orbit.RememberHome();
            _controller.Configure(camera, null, 7);
            _controller.Begin(new FixedTileSource(Tile.Uniform(EdgeType.Circle)));
            PlacementSession session = _controller.Session;
            for (int i = 0; i < 4; i++)
            {
                PlaceAnywhere(session);
            }
            orbit.SetOrbit(170f, -40f);
            camera.orthographicSize = 4.2f;
            Assert.IsTrue(_controller.CenterOnLastTile());
            Vector2 expected = CameraMath.FacePoint(_controller.transform.TransformDirection(_mapView.CellNormal(session.LastPlacedCell)));
            Assert.AreEqual(0f, Mathf.DeltaAngle(expected.x, orbit.Yaw), 0.01f, "yön");
            Assert.AreEqual(expected.y, orbit.Pitch, 0.01f);
            Assert.AreEqual(3f, camera.orthographicSize, 0.001f, "başlangıç yakınlığı");
        }

        [Test]
        public void ControlsCard_ListsTheCenterKey()
        {
            Assert.IsTrue(HudView.ControlLines(false).Any(line => line == "Last tile:  C"));
        }
        [Test]
        public void ViewPlanet_HidesTheGameOverBox_AndBackReturnsToIt()
        {
            Assert.IsFalse(_hud.Press(HudButton.ViewPlanet), "oyun sürerken yok");
            _controller.Session.EndGame();
            Assert.IsTrue(_hud.Press(HudButton.ViewPlanet), "oyun sonu kutusunda düğme var");
            Assert.IsTrue(_hud.ViewingPlanet);
            Assert.IsFalse(_hud.Press(HudButton.NewGame), "kutu gizli: başka düğme yok");
            Assert.IsTrue(_hud.Press(HudButton.ViewPlanet), "sonuçlara dön");
            Assert.IsFalse(_hud.ViewingPlanet);
            Assert.IsTrue(_hud.Press(HudButton.ViewPlanet));
            _controller.Begin(new FixedTileSource(Tile.Uniform(EdgeType.Circle)));
            Assert.IsFalse(_hud.ViewingPlanet, "yeni oyun bakma modunu kapatır");
            _hud.SetViewingPlanet(true);
            Assert.IsFalse(_hud.ViewingPlanet, "oyun sürerken açılmaz");
        }
        [Test]
        public void IdleHint_PicksTheVisibleSpotWithTheMostMatchingSides()
        {
            var session = PlacementSession.ForGame(GameConfig.Default, 5);
            for (int i = 0; i < 8; i++)
            {
                PlaceAnywhere(session);
            }
            Assert.IsTrue(IdleHint.TryBestSpot(session, null, out CellCoord best, out int matches));
            int bruteBest = 0;
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                for (int r = 0; r < CellEdges.Count; r++)
                {
                    Tile turned = session.Hand.RotatedClockwise(r);
                    if (session.Map.CheckPlacement(cell, turned) == PlacementResult.Ok)
                    {
                        bruteBest = Mathf.Max(bruteBest, session.Map.GetEdgeFits(cell, turned).Count(f => f == EdgeFit.Match));
                    }
                }
            }
            Assert.AreEqual(bruteBest, matches);
            Assert.IsTrue(session.Map.GetFrontierSorted().Contains(best));
            Assert.IsFalse(IdleHint.TryBestSpot(session, cell => false, out _, out _), "görünen yer yoksa ipucu yok");
        }

        [Test]
        public void IdleHint_IsDue_OnlyAfterTheWait_OncePerHand_AndWithHintsOn()
        {
            Assert.IsFalse(IdleHint.IsDue(true, false, 10f, 10f + IdleHint.IdleSeconds - 0.1f));
            Assert.IsTrue(IdleHint.IsDue(true, false, 10f, 10f + IdleHint.IdleSeconds));
            Assert.IsFalse(IdleHint.IsDue(true, true, 10f, 100f), "bu elde gösterildi");
            Assert.IsFalse(IdleHint.IsDue(false, false, 10f, 100f), "Hints kapalı");
        }

        [Test]
        public void IdleHint_ShowsAnArrowAfterWaiting_AndAMoveClearsIt()
        {
            GameSettings.Current.TutorialDone = true;
            PlaceAnywhere(_controller.Session); // başlangıç karosu beyaz: önce bir daire karosu, yanına uyan yer olsun
            _hud.UpdateIdleHint(0f);
            _hud.UpdateIdleHint(IdleHint.IdleSeconds - 1f);
            Assert.IsFalse(_hud.TryGetIdleHint(out _), "henüz erken");
            _hud.UpdateIdleHint(IdleHint.IdleSeconds + 0.5f);
            Assert.IsTrue(_hud.TryGetIdleHint(out CellCoord cell), "uygun yer gösterilir");
            Assert.IsTrue(_controller.Session.Map.GetFrontierSorted().Contains(cell));
            _hud.UpdateIdleHint(IdleHint.IdleSeconds + IdleHint.ShowSeconds + 1f);
            Assert.IsFalse(_hud.TryGetIdleHint(out _), "kısa süre sonra kalkar");
            _hud.UpdateIdleHint(IdleHint.IdleSeconds * 3f);
            Assert.IsFalse(_hud.TryGetIdleHint(out _), "aynı elde ikinci kez yok");

            PlaceAnywhere(_controller.Session);
            _hud.UpdateIdleHint(100f);
            _hud.UpdateIdleHint(100f + IdleHint.IdleSeconds);
            Assert.IsTrue(_hud.TryGetIdleHint(out _), "yeni elde yine gelir");
            _controller.RotateHand();
            _hud.UpdateIdleHint(100f + IdleHint.IdleSeconds + 0.1f);
            Assert.IsFalse(_hud.TryGetIdleHint(out _), "döndürünce ok kalkar");

            GameSettings.Current.Toggle(GameSetting.Hints);
            PlaceAnywhere(_controller.Session);
            _hud.UpdateIdleHint(200f);
            _hud.UpdateIdleHint(200f + IdleHint.IdleSeconds * 2f);
            Assert.IsFalse(_hud.TryGetIdleHint(out _), "Hints kapalıyken yok");
        }
        [Test]
        public void PatchInfo_DescribesTheBiggestPatchOfTheTile()
        {
            PlacementSession session = _controller.Session;
            PlaceAnywhere(session);
            PlaceAnywhere(session);
            CellCoord cell = session.LastPlacedCell;
            Assert.IsTrue(session.Map.Groups.TryGetGroup(cell, CellEdge.Base, out ElementGroup group));
            string expected = "Circle patch · " + group.Size + " sides · "
                + (group.IsSealed ? "closed" : (group.OpenEdges + group.AdaptiveOpen) + " open");
            Assert.AreEqual(expected, HudView.PatchInfo(session.Map, cell));
            Assert.AreEqual(string.Empty, HudView.PatchInfo(session.Map, session.Map.GetFrontierSorted()[0]), "boş hücre");
        }

        [Test]
        public void PatchInfo_AppearsAfterTheMouseRestsOnATile_AndGoesAwayOffIt()
        {
            PlacementSession session = _controller.Session;
            PlaceAnywhere(session);
            CellCoord cell = session.LastPlacedCell;
            _controller.HoverAt(_mapView.Layout.CellToWorld(cell));
            Assert.IsTrue(_controller.HasPointerTile);
            Assert.AreEqual(cell, _controller.PointerTile);
            _hud.UpdatePatchInfo(0f);
            _hud.UpdatePatchInfo(HudView.PatchDwellSeconds * 0.5f);
            Assert.AreEqual(string.Empty, _hud.ShownPatchInfo, "hemen değil");
            _hud.UpdatePatchInfo(HudView.PatchDwellSeconds + 0.01f);
            Assert.AreEqual(HudView.PatchInfo(session.Map, cell), _hud.ShownPatchInfo);
            _controller.HoverAt(_mapView.Layout.CellToWorld(session.Map.GetFrontierSorted()[0]));
            Assert.IsFalse(_controller.HasPointerTile, "boş hücre");
            _hud.UpdatePatchInfo(5f);
            Assert.AreEqual(string.Empty, _hud.ShownPatchInfo);
        }
        [Test]
        public void PlayerStats_AddsUpTotals_AndKeepsTheBests()
        {
            var stats = new PlayerStats(new MemorySettingsStore());
            Assert.AreEqual(1, stats.Lines().Count, "henüz oyun yok");
            stats.Record(new GameStats(1, true, 300, 2, 3, 0, 4, 0, 0), 20, 9);
            stats.Record(new GameStats(2, false, 500, 5, 1, 1, 2, 3, 0), 40, 6);
            Assert.AreEqual(2, stats.GamesPlayed);
            Assert.AreEqual(1, stats.PlanetsCovered);
            Assert.AreEqual(60, stats.TilesPlaced);
            Assert.AreEqual(7, stats.QuestsDone);
            Assert.AreEqual(4, stats.PerfectFits);
            Assert.AreEqual(9, stats.BiggestPatch, "en büyük kalır");
            Assert.AreEqual(4, stats.LongestLine);
            Assert.AreEqual(3, stats.BestDailyStreak);
            CollectionAssert.Contains(stats.Lines(), "Tiles placed 60");
        }

        [Test]
        public void FinishedGame_IsCounted_AndTheStatsScreenOpensFromHighScores()
        {
            GameSettings.Current.TutorialDone = true;
            _controller.Begin(); // gerçek oyun (yalnızca bunlar sayılır)
            PlaceAnywhere(_controller.Session);
            _controller.Session.EndGame();
            Assert.AreEqual(1, PlayerStats.Current.GamesPlayed, "biten oyun sayıldı");
            Assert.AreEqual(1, PlayerStats.Current.TilesPlaced);
            _hud.ShowMainMenu();
            Assert.IsTrue(_hud.Press(HudButton.HighScores));
            Assert.IsTrue(_hud.Press(HudButton.Stats));
            Assert.AreEqual(MenuScreen.Stats, _hud.Screen);
            StringAssert.Contains("Games played 1", _hud.ShownText);
            _hud.Back();
            Assert.AreEqual(MenuScreen.HighScores, _hud.Screen, "geri rekorlara");
        }
        [Test]
        public void LargeUi_ScalesTheGameHud_ButNotTheMenus()
        {
            Assert.IsFalse(GameSettings.Current.Get(GameSetting.LargeUi), "varsayılan Normal");
            Assert.AreEqual("Game UI size: Normal", GameSettings.Current.Label(GameSetting.LargeUi));
            // 2026-12-09: düğme ayarlardan kalktı; büyük arayüz yalnızca koddan açılır (oyunda hep Normal).
            _hud.TogglePause();
            Assert.IsTrue(_hud.Press(HudButton.Settings));
            Assert.IsFalse(_hud.TryGetButton(HudButton.ToggleUiSize, out _), "Ayarlarda yok");
            GameSettings.Current.Set(GameSetting.LargeUi, true);
            Assert.AreEqual(1f, _hud.AppliedUiScale, "ayarlar ekranı büyümez");
            _hud.Back();
            _hud.TogglePause();
            Assert.AreEqual(HudView.LargeUiScale, _hud.AppliedUiScale, "oyunda büyük");
            Assert.AreEqual(Mathf.RoundToInt(PixelDisplay.DefaultWidth / HudView.LargeUiScale), _hud.UiWidth);
            Assert.AreEqual(Mathf.RoundToInt(PixelDisplay.DefaultHeight / HudView.LargeUiScale), _hud.UiHeight);
        }
        [Test]
        public void KeyboardAim_StepsThroughFreeSpotsNearTheLastTile_AndPlaces()
        {
            PlacementSession session = _controller.Session;
            PlaceAnywhere(session);
            List<CellCoord> order = _controller.KeyboardOrder();
            CollectionAssert.AreEquivalent(session.Map.GetFrontierSorted(), order, "bütün boş yerler");
            Vec3 last = _mapView.Layout.CellToWorld(session.LastPlacedCell);
            for (int i = 1; i < order.Count; i++)
            {
                Vec3 a = _mapView.Layout.CellToWorld(order[i - 1]) - last, b = _mapView.Layout.CellToWorld(order[i]) - last;
                Assert.LessOrEqual(Vec3.Dot(a, a), Vec3.Dot(b, b) + 1e-9, "yakından uzağa");
            }
            Assert.IsTrue(_controller.AimWithKeyboard(1));
            Assert.IsTrue(_controller.IsKeyboardAiming);
            Assert.AreEqual(order[0], _controller.HoverCell, "ilk Tab en yakın yer");
            _controller.AimWithKeyboard(1);
            Assert.AreEqual(order[1], _controller.HoverCell);
            _controller.AimWithKeyboard(-1);
            Assert.AreEqual(order[0], _controller.HoverCell, "Shift+Tab geri");
            _controller.AimWithKeyboard(-1);
            Assert.AreEqual(order[order.Count - 1], _controller.HoverCell, "baştan sona döner");
            CellCoord target = _controller.HoverCell;
            int placed = session.PlacedCount;
            if (_controller.PlaceAtHover())
            {
                Assert.AreEqual(placed + 1, session.PlacedCount);
                Assert.AreEqual(target, session.LastPlacedCell, "Enter seçilen yere koyar");
            }
        }

        [Test]
        public void ControlsCard_ListsKeyboardPlay()
        {
            Assert.IsTrue(HudView.ControlLines(false).Any(line => line.StartsWith("Next free spot") && line.Contains("Tab")));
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
        public void UndoButton_ShowsHowManyStepsAreLeft()
        {
            var session = PlacementSession.ForGame(GameConfig.Default, 3);
            Assert.AreEqual("Undo", HudView.UndoLabel(session), "henüz hamle yok");
            for (int move = 1; move <= PlacementSession.UndoDepth + 2; move++)
            {
                PlaceAnywhere(session);
                Assert.AreEqual("Undo " + System.Math.Min(move, PlacementSession.UndoDepth), HudView.UndoLabel(session));
            }
            session.TryUndo();
            Assert.AreEqual("Undo " + (PlacementSession.UndoDepth - 1), HudView.UndoLabel(session));
            HudButtonSlot undo = HudView.Buttons(session, false).First(b => b.Id == HudButton.Undo);
            Assert.AreEqual(HudView.UndoLabel(session), undo.Label);
            session.EndGame();
            Assert.AreEqual(0, session.UndoCount, "bitmiş oyunda geri alma yok");
        }

        // ---------- 2026-12-09 (Ege): kontroller, ayarlar, mod açıklamaları, yumuşak eğim ----------

        [Test]
        public void ControlsCard_IsGrouped_ActionFirst()
        {
            List<string> lines = HudView.ControlLines(false);
            foreach (string header in new[] { "Tile", "Planet", "Game" })
            {
                Assert.IsTrue(lines.Any(l => l == HudView.MutedMark + header), "Soluk başlık " + header);
            }
            Assert.IsTrue(lines.Any(l => l.StartsWith("Rotate") && l.Contains("Q E")));
            Assert.IsTrue(HudView.ControlLines(true).Any(l => l.StartsWith("Zoom") && l.Contains("Shift")), "Tekerlek ayarına göre");
            foreach (string line in lines)
            {
                Assert.LessOrEqual(line.Length, 44, line);
            }
        }

        [Test]
        public void RetiredSettings_AreGoneFromTheScreen_AndIgnoreOldSavedValues()
        {
            var store = new MemorySettingsStore();
            store.Set("MarsRomantik.Settings." + GameSetting.ReduceMotion, 1);
            store.Set("MarsRomantik.Settings." + GameSetting.TopDownCamera, 1);
            store.Set("MarsRomantik.Settings." + GameSetting.Hints, 0);
            var settings = new GameSettings(store);
            Assert.IsFalse(settings.ReduceMotion, "Eski 'Reduced' kaydı yok sayılır");
            Assert.IsFalse(settings.Get(GameSetting.TopDownCamera));
            Assert.IsFalse(settings.Hints, "Kalan ayarlar kayıtlı değeri okur");
            var lines = new List<string>();
            var buttons = new List<HudButtonSlot>();
            HudView.ScreenContent(MenuScreen.Settings, settings, null, false, lines, buttons);
            CollectionAssert.IsSubsetOf(new[] { HudButton.ToggleFullscreen, HudButton.ToggleWheel, HudButton.ToggleHints },
                buttons.Select(b => b.Id).ToList());
            foreach (HudButton gone in new[] { HudButton.ToggleMotion, HudButton.ToggleFitLine, HudButton.ToggleUiSize, HudButton.ToggleCamera })
            {
                Assert.IsFalse(buttons.Any(b => b.Id == gone), gone.ToString());
            }
        }

        [Test]
        public void GameModes_ExplainThemselves_OnHover()
        {
            foreach (HudButton mode in new[] { HudButton.Play, HudButton.Daily, HudButton.Chain, HudButton.CycleLevel })
            {
                string tip = HudView.ModeTip(mode);
                Assert.IsNotEmpty(tip, mode.ToString());
                foreach (char c in tip)
                {
                    Assert.IsTrue(c == ' ' || MarsRomantik.Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: " + c);
                }
                var menu = new RectInt(-120, -100, 240, 260);
                RectInt popup = HudView.ModeTipRect(tip, menu, 360);
                Assert.LessOrEqual(popup.yMax, menu.yMin, "Menü kutusunun altında: düğmeleri örtmez");
                Assert.GreaterOrEqual(popup.x, -320, "Ekrandan taşmaz");
                Assert.LessOrEqual(popup.xMax, 320, "Ekrandan taşmaz");
            }
            Assert.IsEmpty(HudView.ModeTip(HudButton.Settings));
        }

        [Test]
        public void ZoomTilt_EasesInAndOut_AtBothEnds()
        {
            float frame = CameraMath.PlanetFrameSize(5f, 16f / 9f);
            float close = 2f;
            Assert.AreEqual(0f, CameraMath.Nearness(frame, 5f, 16f / 9f, close), 1e-4f, "Bütün gezegen: tepeden");
            Assert.AreEqual(1f, CameraMath.Nearness(close, 5f, 16f / 9f, close), 1e-4f, "Yakın: tam eğik");
            float a = CameraMath.Nearness(Mathf.Lerp(frame, close, 0.02f), 5f, 16f / 9f, close);
            Assert.Less(a, 0.002f, "Başta ivmesiz: eğim yavaş başlar");
            float b = CameraMath.Nearness(Mathf.Lerp(frame, close, 0.98f), 5f, 16f / 9f, close);
            Assert.Greater(b, 0.998f, "Sonda yavaşça oturur");
            Assert.Greater(CameraController.TiltSmoothSeconds, 0f);
        }
    }
}

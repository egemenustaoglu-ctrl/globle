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
            Assert.IsTrue(HudView.ControlLines(false).Any(line => line.StartsWith("C:")));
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
    }
}

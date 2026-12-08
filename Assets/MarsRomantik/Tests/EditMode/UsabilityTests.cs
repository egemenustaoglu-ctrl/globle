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

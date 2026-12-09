using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Sesler (Ege'nin isteği, 2026-11-19): ana menüde ve oyunda hangi olay hangi sesi ve müziği istiyor; ses düzeyi
    /// kaydırma çubukları ayarların açıldığı her yerde (ana menü, duraklatma, oyun sonu). Editör testlerinde ses çalınmaz;
    /// istekler <see cref="GameAudio.Requested"/> ile izlenir.
    /// </summary>
    public class AudioTests
    {
        private readonly List<Object> _created = new List<Object>();
        private readonly List<Sound> _sounds = new List<Sound>();
        private readonly List<Music> _music = new List<Music>();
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
            var host = new GameObject("Ses testi");
            _created.Add(host);
            _mapView = host.AddComponent<MapView>();
            _mapView.Configure(palette, null, 1f);
            _controller = host.AddComponent<PlacementController>();
            _controller.HighScores = new MemoryHighScoreStore();
            _controller.Begin(new FixedTileSource(Tile.Uniform(EdgeType.Circle)));
            _hud = host.AddComponent<HudView>();
            _hud.Configure(_controller, null, null);
            _hud.Bind();
            GameAudio.Requested += OnSound;
            GameAudio.MusicRequested += OnMusic;
        }

        [TearDown]
        public void TearDown()
        {
            GameAudio.Requested -= OnSound;
            GameAudio.MusicRequested -= OnMusic;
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

        private void OnSound(Sound sound) => _sounds.Add(sound);
        private void OnMusic(Music music) => _music.Add(music);

        private static bool HasSliders(List<HudButtonSlot> buttons)
        {
            return buttons.Exists(b => b.Id == HudButton.SoundVolume && b.IsSlider)
                && buttons.Exists(b => b.Id == HudButton.MusicVolume && b.IsSlider);
        }

        // ---------- Ana menü ----------

        [Test]
        public void MainMenu_PlaysMenuMusic_ClicksAndOpensSettingsWithSliders()
        {
            _hud.ShowMainMenu();
            Assert.Contains(Music.Menu, _music, "Ana menüde menü müziği");

            Assert.IsTrue(_hud.Press(HudButton.Settings));
            Assert.Contains(Sound.Click, _sounds);
            Assert.AreEqual(MenuScreen.Settings, _hud.Screen);
            var lines = new List<string>();
            var buttons = new List<HudButtonSlot>();
            HudView.ScreenContent(MenuScreen.Settings, GameSettings.Current, null, false, lines, buttons);
            Assert.IsTrue(HasSliders(buttons), "Ayarlar'da efekt ve müzik çubuğu");

            _sounds.Clear();
            _hud.SetSlider(HudButton.SoundVolume, 30, true);
            Assert.AreEqual(30, GameSettings.Current.SoundVolume);
            Assert.Contains(Sound.Place, _sounds, "Çubuk değişince yeni düzeyde örnek ses");
            _hud.SetSlider(HudButton.MusicVolume, 0, true);
            Assert.AreEqual(0, GameSettings.Current.MusicVolume);
            StringAssert.Contains("Music off", _hud.ShownText + string.Join("|", Labels()), "Sıfırda kapalı yazar");

            _hud.Back();
            _music.Clear();
            Assert.IsTrue(_hud.Press(HudButton.Play));
            Assert.Contains(Music.Game, _music, "Oyuna geçince oyun müziği");
        }

        private IEnumerable<string> Labels()
        {
            var lines = new List<string>();
            var buttons = new List<HudButtonSlot>();
            HudView.ScreenContent(MenuScreen.Settings, GameSettings.Current, null, false, lines, buttons);
            foreach (HudButtonSlot button in buttons)
            {
                yield return button.Label;
            }
        }

        // ---------- Oyun içi ----------

        [Test]
        public void InGame_EveryActionRequestsItsSound()
        {
            PlacementSession session = _controller.Session;
            _controller.RotateHand();
            Assert.Contains(Sound.Rotate, _sounds);

            CellCoord target = session.Map.GetFrontierSorted()[0];
            _controller.HoverAt(_mapView.Layout.CellToWorld(target));
            Assert.IsTrue(_controller.PlaceAtHover());
            Assert.Contains(Sound.Place, _sounds);

            Assert.IsTrue(_controller.Undo());
            Assert.Contains(Sound.Undo, _sounds);

            _hud.TogglePause();
            Assert.Contains(Sound.PauseOpen, _sounds);
            var paused = HudView.Buttons(session, true);
            Assert.IsTrue(paused.Exists(b => b.Id == HudButton.Settings), "Duraklatma menüsünden ayarlara");
            Assert.IsTrue(_hud.Press(HudButton.Settings));
            Assert.AreEqual(MenuScreen.Settings, _hud.Screen);
            _hud.SetSlider(HudButton.SoundVolume, 55, false);
            Assert.AreEqual(55, GameSettings.Current.SoundVolume, "Oyun içinden de ayarlanır");
            _hud.Back();
            _hud.TogglePause();
            Assert.Contains(Sound.PauseClose, _sounds);

            session.EndGame();
            Assert.Contains(Sound.GameOver, _sounds);
            var over = HudView.Buttons(session, false);
            Assert.IsTrue(over.Exists(b => b.Id == HudButton.Settings), "Oyun sonundan ayarlara");
        }

        [Test]
        public void PerfectQuestAndSkip_RequestTheirSounds()
        {
            // Hep aynı tek tipli karo: başlangıca ve kendine uyar, kusursuz kolay gelir.
            PlacementSession session = _controller.Session;
            CellCoord start = session.Map.StartCell;
            bool perfect = false;
            for (int i = 0; i < 40 && !perfect && session.HasHand; i++)
            {
                CellCoord cell = session.Map.GetFrontierSorted()[0];
                _controller.HoverAt(_mapView.Layout.CellToWorld(cell));
                _controller.PlaceAtHover();
                perfect = _sounds.Contains(Sound.Perfect);
            }
            Assert.IsTrue(perfect, "Kusursuz sesi");
        }

        [Test]
        public void Settings_WheelHint_FollowsTheWheelSetting()
        {
            var settings = new GameSettings(new MemorySettingsStore());
            var lines = new List<string>();
            var buttons = new List<HudButtonSlot>();
            // UX turu (2026-12-08): açıklama satırı yerine düğme kendi işini söyler.
            HudView.ScreenContent(MenuScreen.Settings, settings, null, false, lines, buttons);
            Assert.AreEqual(1, lines.Count, "Yalnızca başlık");
            Assert.AreEqual("Mouse wheel: Zoom", buttons.Find(b => b.Id == HudButton.ToggleWheel).Label);
            settings.Toggle(GameSetting.WheelRotates);
            HudView.ScreenContent(MenuScreen.Settings, settings, null, false, lines, buttons);
            Assert.AreEqual("Mouse wheel: Rotate", buttons.Find(b => b.Id == HudButton.ToggleWheel).Label);
            Assert.AreEqual("Wheel: rotate tile · Shift + wheel: zoom", HudView.WheelHint(true), "Kontroller kartında hâlâ");
        }

        [Test]
        public void Settings_MotionIsOneSetting_FullReducedOff()
        {
            var settings = new GameSettings(new MemorySettingsStore());
            var lines = new List<string>();
            var buttons = new List<HudButtonSlot>();
            HudView.ScreenContent(MenuScreen.Settings, settings, null, false, lines, buttons);
            Assert.IsFalse(buttons.Exists(b => b.Id == HudButton.ToggleAnimations || b.Id == HudButton.ToggleReduceMotion),
                "İki ayrı hareket düğmesi yok");
            Assert.IsFalse(buttons.Exists(b => b.Id == HudButton.ToggleMotion), "Hareket ayarı ekrandan kalktı (2026-12-09)");
            Assert.AreEqual("Motion: Full", settings.MotionLabel);
            Assert.IsTrue(settings.Animations && !settings.ReduceMotion);
            settings.CycleMotion();
            Assert.AreEqual("Motion: Reduced", settings.MotionLabel);
            Assert.IsTrue(settings.Animations && settings.ReduceMotion && !settings.AmbientMotion);
            settings.CycleMotion();
            Assert.AreEqual("Motion: Off", settings.MotionLabel);
            Assert.IsFalse(settings.Animations);
            settings.CycleMotion();
            Assert.AreEqual("Motion: Full", settings.MotionLabel);
            Assert.IsTrue(settings.AmbientMotion);
            Assert.AreEqual("Match count: On", settings.Label(GameSetting.FitLine));
        }

        // ---------- Ses düzeyi ----------

        [Test]
        public void Volume_IsClamped_Persisted_AndLabelled()
        {
            var store = new MemorySettingsStore();
            var settings = new GameSettings(store);
            Assert.AreEqual(GameSettings.DefaultSoundVolume, settings.SoundVolume);
            Assert.AreEqual(GameSettings.DefaultMusicVolume, settings.MusicVolume);
            int changed = 0;
            settings.VolumeChanged += () => changed++;
            settings.SetSoundVolume(140);
            settings.SetMusicVolume(-5);
            Assert.AreEqual(100, settings.SoundVolume);
            Assert.AreEqual(0, settings.MusicVolume);
            Assert.AreEqual(2, changed);
            settings.SetSoundVolume(100);
            Assert.AreEqual(2, changed, "Değişmeyen değer bildirilmez");
            var reloaded = new GameSettings(store);
            Assert.AreEqual(100, reloaded.SoundVolume, "Saklanır");
            Assert.AreEqual(0, reloaded.MusicVolume);
            Assert.AreEqual("Sound 100", GameSettings.VolumeLabel("Sound", 100));
            Assert.AreEqual("Music off", GameSettings.VolumeLabel("Music", 0));
        }

        [Test]
        public void Slider_MapsThePointerToAValue_AndDraws()
        {
            var rect = new RectInt(-80, 0, 160, PixelUi.ButtonHeight(1));
            RectInt track = HudView.SliderTrack(rect);
            Assert.IsTrue(rect.Contains(new Vector2Int(track.x, track.y)) && track.xMax <= rect.xMax, "İz kutunun içinde");
            Assert.AreEqual(0, HudView.SliderValueAt(rect, track.x - 30), "Solda 0");
            Assert.AreEqual(100, HudView.SliderValueAt(rect, track.xMax + 30), "Sağda 100");
            int middle = HudView.SliderValueAt(rect, track.x + track.width / 2);
            Assert.AreEqual(50, middle, GameSettings.VolumeStep);
            Assert.AreEqual(0, middle % GameSettings.VolumeStep, "Adıma oturur");

            foreach (ButtonState state in new[] { ButtonState.Normal, ButtonState.Hover })
            {
                var buffer = new MeshBuffer();
                HudView.AddSlider(buffer, rect, "Sound 50", 50, state);
                Mesh mesh = buffer.ToMesh("Çubuk");
                try
                {
                    Assert.Greater(mesh.vertexCount, 0);
                    foreach (Vector3 v in mesh.vertices)
                    {
                        Assert.IsTrue(v.x >= rect.xMin && v.x <= rect.xMax, "Çubuk kutudan taşmaz (x)");
                    }
                }
                finally
                {
                    Object.DestroyImmediate(mesh);
                }
            }
        }
    }
}

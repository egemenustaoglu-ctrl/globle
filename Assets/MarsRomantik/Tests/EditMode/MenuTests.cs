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
    /// <summary>Ana menü, ayarlar ve rekorlar: rekor tablosu, ayar modeli, ekranlar arası akış ve ayarların etkisi.</summary>
    public class MenuTests
    {
        private readonly List<Object> _created = new List<Object>();
        private PlacementController _controller;
        private HudView _hud;
        private MapView _mapView;
        private MemoryHighScoreStore _scores;

        [SetUp]
        public void SetUp()
        {
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("Menü testi");
            _created.Add(host);
            _mapView = host.AddComponent<MapView>();
            _mapView.Configure(palette, null, 1f);
            _controller = host.AddComponent<PlacementController>();
            _scores = new MemoryHighScoreStore();
            _controller.HighScores = _scores;
            _controller.Begin(new ListSource(Blanks(3)));
            _hud = host.AddComponent<HudView>();
            _hud.Configure(_controller, null, null);
            _hud.Bind();
        }

        [TearDown]
        public void TearDown()
        {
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
        }

        private static Tile[] Blanks(int count)
        {
            var tiles = new Tile[count];
            for (int i = 0; i < count; i++) tiles[i] = Tile.Uniform(EdgeType.Neutral);
            return tiles;
        }

        // ---------- Tutorial (Ege, 2026-11-24) ----------

        [Test]
        public void FirstPlay_AsksForTheTutorial_AndSkipNeverAsksAgain()
        {
            HudView.ForceTutorialOffer = true;
            try
            {
                _hud.ShowMainMenu();
                Assert.IsTrue(_hud.Press(HudButton.Play));
                Assert.AreEqual(MenuScreen.TutorialAsk, _hud.Screen, "İlk Play sorar");
                Assert.IsTrue(_hud.TryGetButton(HudButton.StartTutorial, out HudButtonSlot tutorial));
                Assert.AreEqual("Tutorial", tutorial.Label);
                Assert.IsTrue(_hud.TryGetButton(HudButton.SkipTutorial, out _));
                Assert.IsTrue(_hud.Press(HudButton.SkipTutorial));
                Assert.IsTrue(GameSettings.Current.TutorialDone);
                Assert.AreEqual(MenuScreen.None, _hud.Screen, "Skip oyunu başlatır");
                Assert.IsFalse(_hud.InTutorial);

                _hud.ShowMainMenu();
                Assert.IsTrue(_hud.Press(HudButton.Play));
                Assert.AreEqual(MenuScreen.None, _hud.Screen, "Bir daha sormaz");
            }
            finally
            {
                HudView.ForceTutorialOffer = false;
            }
        }

        [Test]
        public void Tutorial_ShowsACard_HidesPanelsUntilTheirStep_AndCanBeSkipped()
        {
            HudView.ForceTutorialOffer = true;
            try
            {
                _hud.ShowMainMenu();
                _hud.Press(HudButton.Play);
                Assert.IsTrue(_hud.Press(HudButton.StartTutorial));
                Assert.IsTrue(_hud.InTutorial);
                Assert.AreEqual(MenuScreen.None, _hud.Screen);
                Assert.AreEqual(TutorialStep.Intro, _hud.Tutorial.Step);
                Assert.IsTrue(_hud.TryGetTutorialCard(out RectInt card), "Kart çizildi");
                Assert.Less(card.yMin, -PixelDisplay.DefaultHeight / 2 + 20, "Alt ortada");
                Assert.LessOrEqual(Mathf.Abs(card.center.x), 1f);
                Assert.IsTrue(_hud.TryGetButton(HudButton.TutorialNext, out HudButtonSlot start));
                Assert.AreEqual("Start", start.Label);
                // Ege (2026-11-25): Start ekranın ortasında kocaman; basılmadan oyun oynanamaz.
                Assert.LessOrEqual(Mathf.Abs(start.Rect.center.x), 1f, "Ortada");
                Assert.LessOrEqual(Mathf.Abs(start.Rect.center.y), 1f);
                Assert.GreaterOrEqual(start.Rect.height, PixelUi.ButtonHeight(HudView.BigButtonScale), "Büyük");
                Assert.IsFalse(_controller.InputEnabled, "Start'a basılmadan karo konmaz");
                Assert.IsTrue(_hud.TutorialWaitsForButton);
                StringAssert.Contains("Cover the little planet", _hud.ShownText);
                StringAssert.DoesNotContain("\nScore", _hud.ShownText, "Skor kutusu 2. adıma kadar gizli");
                Assert.IsFalse(_hud.TryGetDeckRect(out _), "Deste kutusu 5. adıma kadar gizli");
                Assert.IsFalse(_hud.TryGetButton(HudButton.SendToBottom, out _));

                Assert.IsTrue(_hud.Press(HudButton.TutorialNext));
                Assert.AreEqual(TutorialStep.Place, _hud.Tutorial.Step);
                Assert.IsTrue(_controller.InputEnabled, "Start'tan sonra oyun açılır");
                Assert.IsFalse(_hud.TryGetButton(HudButton.TutorialNext, out _), "Eylem adımında düğme yok");
                IReadOnlyList<RectInt> avoid = _hud.TagAvoidRects();
                Assert.IsTrue(_hud.TryGetTutorialCard(out RectInt cardNow));
                Assert.IsTrue(new List<RectInt>(avoid).Contains(cardNow), "Görev rozetleri kartın üstüne binmez");

                Assert.IsTrue(_hud.Press(HudButton.SkipTutorial));
                Assert.IsFalse(_hud.InTutorial);
                Assert.IsTrue(GameSettings.Current.TutorialDone, "Atlanan tutorial bitmiş sayılır");
                Assert.IsFalse(_hud.TryGetTutorialCard(out _));
            }
            finally
            {
                HudView.ForceTutorialOffer = false;
            }
        }

        // ---------- Küçük ilk gezegen (Ege, 2026-11-25) ----------

        [Test]
        public void AfterTheTutorial_TheFirstGameIsTheSmallPlanet()
        {
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            HudView.ForceTutorialOffer = true;
            try
            {
                // Atla: oyun küçük gezegende başlar.
                _hud.ShowMainMenu();
                _hud.Press(HudButton.Play);
                Assert.IsTrue(_hud.Press(HudButton.SkipTutorial));
                Assert.AreEqual(24, _controller.Session.Map.Planet.CellCount, "Tutorial'ı atlayan küçük gezegende başlar");
                Assert.AreEqual(LevelProgress.FirstPlanetDeck, _controller.Session.TilesLeft);
                StringAssert.Contains("Globle 1", HudView.PlanetCounter(_controller.Session));

                // Tutorial 96 hücrelik gezegende oynanır; ortasında atlansa da bitse de sonraki oyun küçük gezegende.
                GameSettings.Current.TutorialDone = false;
                _hud.ShowMainMenu();
                _hud.Press(HudButton.Play);
                Assert.IsTrue(_hud.Press(HudButton.StartTutorial));
                Assert.AreEqual(96, _controller.Session.Map.Planet.CellCount, "Tutorial'ın sahneleri için geniş gezegen");
                StringAssert.DoesNotContain("Globle", HudView.PlanetCounter(_controller.Session, true),
                    "Tutorial'da seviye adı yok: yeni oyuncu Globle 1'den önce Globle 2 görmez");
                StringAssert.StartsWith("Planet ", HudView.PlanetCounter(_controller.Session, true));
                _hud.Press(HudButton.TutorialNext);
                Assert.IsTrue(_hud.Press(HudButton.SkipTutorial));
                Assert.IsFalse(_hud.InTutorial);
                Assert.AreEqual(24, _controller.Session.Map.Planet.CellCount, "Tutorial'dan sonra küçük gezegen");
                Assert.AreEqual(0, _controller.Session.PlacedCount);
            }
            finally
            {
                HudView.ForceTutorialOffer = false;
                LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            }
        }

        [Test]
        public void FirstPlanet_HasNoLines_ButTheNextPlanetDoes()
        {
            int TrackEdges(GameConfig config, int seed)
            {
                var deck = new TileDeck(seed, config);
                int count = 0;
                while (deck.TryDraw(out Tile tile))
                {
                    count += tile.CountOf(EdgeType.Track);
                }
                return count;
            }
            int small = 0, next = 0;
            for (int seed = 1; seed <= 40; seed++)
            {
                small += TrackEdges(LevelProgress.ConfigFor(GameConfig.Default, 1), seed);
                next += TrackEdges(LevelProgress.ConfigFor(GameConfig.Default, 2), seed);
                Assert.AreEqual(0, Core.Sim.BotSimulation.Play(Core.Sim.BotKind.Matcher, seed,
                    LevelProgress.ConfigFor(GameConfig.Default, 1)).TrackQuestsCompleted, "Line görevi de yok");
            }
            Assert.AreEqual(0, small, "İlk gezegende Line kenarlı karo yok (Ege, 2026-11-25)");
            Assert.Greater(next, 0, "Globle 2'de Line var");
            Assert.IsFalse(LevelProgress.HasLines(1));
            Assert.IsTrue(LevelProgress.HasLines(2));
            Assert.AreEqual(LevelProgress.FirstPlanetDeck, LevelProgress.ConfigFor(GameConfig.Default, 1).StartingDeckSize);
            Assert.AreEqual(GameConfig.DefaultDeck96, LevelProgress.ConfigFor(GameConfig.Default, 2).StartingDeckSize);
        }

        // Küçük gezegende Uyumcu botun gezegeni kapladığı (ya da kaplayamadığı) ilk tohum.
        private static int SmallPlanetSeed(bool covers)
        {
            GameConfig config = LevelProgress.ConfigFor(GameConfig.Default, 1);
            for (int seed = 1; seed < 400; seed++)
            {
                if (Core.Sim.BotSimulation.Play(Core.Sim.BotKind.Matcher, seed, config).PlanetFull == covers)
                {
                    return seed;
                }
            }
            Assert.Fail("Uygun tohum bulunamadı");
            return 0;
        }

        private void PlaySmallPlanetWithBot(int seed)
        {
            typeof(PlacementController).GetField("seed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(_controller, seed);
            _controller.Begin();
            Assert.AreEqual(24, _controller.Session.Map.Planet.CellCount);
            GameConfig config = LevelProgress.ConfigFor(GameConfig.Default, 1);
            Core.Sim.BotSimulation.Play(Core.Sim.BotKind.Matcher, seed, config, _controller.Session);
            Assert.IsTrue(_controller.Session.IsOver, "Oyun bitti");
        }

        [Test]
        public void CoveringTheSmallPlanet_UnlocksAndSelectsThe96CellPlanet()
        {
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            try
            {
                PlaySmallPlanetWithBot(SmallPlanetSeed(true));
                Assert.AreEqual(24, _controller.Session.Map.Count, "Gezegen tamamen kaplandı");
                Assert.AreEqual(2, _controller.LastUnlockedLevel);
                Assert.IsFalse(_controller.CompletedDemo, "Demo henüz bitmedi");
                Assert.AreEqual(2, LevelProgress.Current.Unlocked);
                Assert.AreEqual(2, LevelProgress.Current.Selected);
                // Tebrik ve yönlendirme (Ege, 2026-11-25): başlık, açılan gezegen, ona götüren ilk düğme; konfeti.
                StringAssert.StartsWith(HudView.UnlockTitle, _hud.ShownText);
                StringAssert.Contains("Globle 2 unlocked: 96 cells", _hud.ShownText);
                StringAssert.DoesNotContain("End of demo", _hud.ShownText);
                Assert.IsTrue(_controller.HasHighScoreResult, "Skor küçük gezegenin tablosuna yazıldı");
                Assert.IsTrue(_hud.TryGetButton(HudButton.PlayNextLevel, out HudButtonSlot next));
                Assert.AreEqual("Play Globle 2", next.Label);
                Assert.IsTrue(_hud.TryGetButton(HudButton.ReplayLevel, out HudButtonSlot replay));
                Assert.AreEqual("Replay Globle 1", replay.Label);
                Assert.IsFalse(_hud.TryGetButton(HudButton.NewGame, out _), "New game yerine açık yönlendirme");
                Assert.IsTrue(_hud.ConfettiActive, "Konfeti");

                // Sıradaki gezegene geçiş: 96 hücrelik gezegen, kendi destesiyle; karşılama şeridi.
                Assert.IsTrue(_hud.Press(HudButton.PlayNextLevel));
                Assert.AreEqual(HudView.WelcomeText(2), _hud.BannerText);
                Assert.AreEqual("Welcome to Globle 2!", _hud.BannerText);
                Assert.AreEqual(96, _controller.Session.Map.Planet.CellCount);
                Assert.AreEqual(GameConfig.DefaultDeck96, _controller.Session.TilesLeft);
                StringAssert.Contains("Globle 2", HudView.PlanetCounter(_controller.Session));
            }
            finally
            {
                LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            }
        }

        [Test]
        public void AfterUnlocking_ReplayGoesBackToTheSmallPlanet()
        {
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            try
            {
                PlaySmallPlanetWithBot(SmallPlanetSeed(true));
                Assert.IsTrue(_hud.Press(HudButton.ReplayLevel));
                Assert.AreEqual(24, _controller.Session.Map.Planet.CellCount, "Küçük gezegen yeniden");
                Assert.AreEqual(1, LevelProgress.Current.Selected);
                Assert.AreEqual(2, LevelProgress.Current.Unlocked, "Açılan gezegen açık kalır");
                Assert.AreEqual(string.Empty, _hud.BannerText, "Tekrar oynamada karşılama yok");

                // Açık seviyeyi yeniden kaplamak yeni bir şey açmaz: başlık "Planet complete!", düğmeler olağan.
                PlaySmallPlanetWithBot(SmallPlanetSeed(true));
                Assert.AreEqual(0, _controller.LastUnlockedLevel);
                StringAssert.StartsWith(HudView.CompleteTitle, _hud.ShownText);
                Assert.IsTrue(_hud.TryGetButton(HudButton.NewGame, out _));
                Assert.IsFalse(_hud.TryGetButton(HudButton.PlayNextLevel, out _));
            }
            finally
            {
                LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            }
        }

        [Test]
        public void NotCoveringTheSmallPlanet_KeepsGlobe2Locked()
        {
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            try
            {
                PlaySmallPlanetWithBot(SmallPlanetSeed(false));
                Assert.Less(_controller.Session.Map.Count, 24);
                Assert.AreEqual(0, _controller.LastUnlockedLevel);
                Assert.AreEqual(1, LevelProgress.Current.Unlocked);
                StringAssert.DoesNotContain("unlocked", _hud.ShownText);
                StringAssert.Contains("Cover all 24 cells to unlock Globle 2", _hud.ShownText, "Ne yapacağını bilsin");
                _controller.Begin();
                Assert.AreEqual(24, _controller.Session.Map.Planet.CellCount, "Yeniden küçük gezegen");
            }
            finally
            {
                LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            }
        }

        [Test]
        public void Settings_CanReplayTheTutorial()
        {
            GameSettings.Current.TutorialDone = true;
            _hud.ShowMainMenu();
            Assert.IsTrue(_hud.Press(HudButton.Settings));
            Assert.IsTrue(_hud.TryGetButton(HudButton.ReplayTutorial, out HudButtonSlot replay));
            Assert.AreEqual("Replay tutorial", replay.Label);
            Assert.IsTrue(_hud.Press(HudButton.ReplayTutorial));
            Assert.IsTrue(_hud.InTutorial);
            Assert.AreEqual(MenuScreen.None, _hud.Screen);
            _hud.ShowMainMenu();
            Assert.IsFalse(_hud.InTutorial, "Ana menüye dönmek tutorial'ı bırakır");
        }

        // ---------- Rekor tablosu ----------

        [Test]
        public void HighScoreTable_KeepsTheBestTen_InOrder()
        {
            var table = new List<HighScoreEntry>();
            Assert.AreEqual(1, HighScoreTable.Insert(table, new HighScoreEntry(10, 1, 5, "a")));
            Assert.AreEqual(1, HighScoreTable.Insert(table, new HighScoreEntry(20, 2, 5, "b")));
            Assert.AreEqual(3, HighScoreTable.Insert(table, new HighScoreEntry(10, 3, 5, "c")), "Eşitlikte önce kaydedilen önde");
            for (int i = 0; i < 10; i++)
            {
                HighScoreTable.Insert(table, new HighScoreEntry(30 + i, 10 + i, 5, ""));
            }
            Assert.AreEqual(HighScoreTable.Capacity, table.Count);
            Assert.AreEqual(39, table[0].Score);
            Assert.AreEqual(0, HighScoreTable.Insert(table, new HighScoreEntry(1, 0, 0, "")), "Tabloya girmeyen 0");
            for (int i = 1; i < table.Count; i++)
            {
                Assert.GreaterOrEqual(table[i - 1].Score, table[i].Score);
            }
        }

        [Test]
        public void HighScoreTable_RoundTrips_AndSkipsBrokenRows()
        {
            var table = new List<HighScoreEntry> { new HighScoreEntry(50, -7, 60, "2026-11-17"), new HighScoreEntry(40, 3, 0, "") };
            List<HighScoreEntry> back = HighScoreTable.Parse(HighScoreTable.Serialize(table));
            Assert.AreEqual(2, back.Count);
            Assert.AreEqual(-7, back[0].Seed);
            Assert.AreEqual("2026-11-17", back[0].Date);
            Assert.AreEqual(0, back[1].Placed);
            List<HighScoreEntry> broken = HighScoreTable.Parse("12|1|3|x;bozuk;-5|1|1|y;7|a|1|z;30|2|4|w");
            Assert.AreEqual(2, broken.Count, "Bozuk ve negatif satırlar atlanır");
            Assert.AreEqual(30, broken[0].Score, "Okurken sıralanır");
            Assert.AreEqual(0, HighScoreTable.Parse(null).Count);
        }

        [Test]
        public void GameEnd_RecordsTheRank_AndTheScreenShowsTheTable()
        {
            _scores.SaveTable(new[] { new HighScoreEntry(999, 1, 10, "2026-11-01") });
            _scores.Save(new HighScore(999, 1)); // tablo ve en yüksek skor oyunda hep birlikte tutulur
            _controller.HoverAt(_mapView.Layout.CellToWorld(CellCoord.Origin.Neighbor(CellEdge.LowerRight)));
            Assert.IsTrue(_controller.PlaceAtHover());
            _controller.Session.EndGame();
            Assert.AreEqual(2, _controller.LastRank, "999'un arkasına girer");
            Assert.AreEqual(2, _scores.LoadTable().Count);
            StringAssert.Contains("Rank 2 in high scores", _hud.ShownText);
            Assert.IsTrue(_hud.TryGetButton(HudButton.HighScores, out _), "Oyun sonunda Rekorlar");
            Assert.IsTrue(_hud.Press(HudButton.HighScores));
            Assert.AreEqual(MenuScreen.HighScores, _hud.Screen);
            StringAssert.Contains("1.  999", _hud.ShownText);
            StringAssert.Contains("2.  ", _hud.ShownText);
            Assert.IsTrue(_hud.Press(HudButton.ClearScores));
            Assert.AreEqual(2, _scores.LoadTable().Count, "İlk basış yalnızca onay ister");
            Assert.IsTrue(_hud.Press(HudButton.ClearScores));
            Assert.AreEqual(0, _scores.LoadTable().Count);
            StringAssert.Contains("No scores yet", _hud.ShownText);
            Assert.IsTrue(_hud.Press(HudButton.Back));
            Assert.AreEqual(MenuScreen.None, _hud.Screen, "Oyun sonu ekranına döner");
        }

        // Oyundaki PlayerPrefs deposu gibi: tablo boşken eski tek rekoru tabloya taşır.
        private sealed class MigratingStore : IHighScoreStore, IHighScoreTableStore
        {
            private HighScore _best;
            private List<HighScoreEntry> _table = new List<HighScoreEntry>();
            public MigratingStore(HighScore best) { _best = best; }
            public HighScore Load() => _best;
            public void Save(HighScore record) => _best = record;
            public List<HighScoreEntry> LoadTable()
            {
                var table = new List<HighScoreEntry>(_table);
                if (table.Count == 0 && _best.HasScore) table.Add(new HighScoreEntry(_best.Score, _best.Seed, 0, ""));
                return table;
            }
            public void SaveTable(IReadOnlyList<HighScoreEntry> table) => _table = new List<HighScoreEntry>(table);
            public void Clear() { _best = default; _table.Clear(); }
        }

        [Test]
        public void FirstGame_IsWrittenToTheTableOnce_AndAnOldBestIsMigrated()
        {
            // Konsey (menü turu): en yüksek skor tablodan önce yazılınca taşıma onu ikinci kez ekliyordu.
            var fresh = new MigratingStore(default);
            _controller.HighScores = fresh;
            _controller.Session.EndGame();
            Assert.AreEqual(1, fresh.LoadTable().Count, "İlk oyun tabloda bir kez");
            Assert.AreEqual(1, _controller.LastRank);

            var legacy = new MigratingStore(new HighScore(100, 9));
            _controller.HighScores = legacy;
            _controller.Begin(new ListSource(Blanks(3)));
            _controller.Session.EndGame();
            List<HighScoreEntry> table = legacy.LoadTable();
            Assert.AreEqual(2, table.Count, "Eski rekor taşınır, yeni skor eklenir");
            Assert.AreEqual(100, table[0].Score);
            Assert.AreEqual(2, _controller.LastRank);
        }

        [Test]
        public void ConfirmLabels_DoNotLinger()
        {
            _controller.HoverAt(_mapView.Layout.CellToWorld(CellCoord.Origin.Neighbor(CellEdge.LowerRight)));
            Assert.IsTrue(_controller.PlaceAtHover());
            _hud.TogglePause();
            Assert.IsTrue(_hud.Press(HudButton.MainMenu)); // onay ister
            _hud.TogglePause();
            _hud.TogglePause();
            Assert.IsTrue(_hud.TryGetButton(HudButton.MainMenu, out HudButtonSlot main));
            Assert.AreEqual("Main menu", main.Label, "Menü kapanıp açılınca onay düşer");
            Assert.IsTrue(_hud.Press(HudButton.MainMenu));
            Assert.IsTrue(_hud.Press(HudButton.NewGame));
            Assert.IsTrue(_hud.TryGetButton(HudButton.MainMenu, out main));
            Assert.AreEqual("Main menu", main.Label, "Bir onay ötekini iptal eder");
        }

        // ---------- Menü cilası ----------

        [Test]
        public void KeyboardSelection_WrapsAndSkipsDisabledButtons()
        {
            var slots = new List<HudButtonSlot>
            {
                new HudButtonSlot(HudButton.Resume, "a", true, default),
                new HudButtonSlot(HudButton.Undo, "b", false, default),
                new HudButtonSlot(HudButton.NewGame, "c", true, default),
            };
            Assert.AreEqual(HudButton.Resume, HudView.NextSelection(slots, HudButton.None, 1), "Seçim yoksa aşağı ilk");
            Assert.AreEqual(HudButton.NewGame, HudView.NextSelection(slots, HudButton.None, -1), "Seçim yoksa yukarı son");
            Assert.AreEqual(HudButton.NewGame, HudView.NextSelection(slots, HudButton.Resume, 1), "Kapalı düğme atlanır");
            Assert.AreEqual(HudButton.Resume, HudView.NextSelection(slots, HudButton.NewGame, 1), "Başa sarar");
            Assert.AreEqual(HudButton.None, HudView.NextSelection(new List<HudButtonSlot>(), HudButton.None, 1));
        }

        [Test]
        public void MainMenu_PreselectsPlay_AndBackReturnsToTheButtonItCameFrom()
        {
            _hud.ShowMainMenu();
            Assert.AreEqual(HudButton.Play, _hud.KeySelected, "Enter hemen oynatır");
            Assert.IsTrue(_hud.IsMenuVisible);
            _hud.Press(HudButton.Settings);
            _hud.Back();
            Assert.AreEqual(HudButton.Settings, _hud.KeySelected);
        }

        [Test]
        public void NewRecordRow_IsTheRankedLine()
        {
            var table = new List<HighScoreEntry> { new HighScoreEntry(9, 0, 0, ""), new HighScoreEntry(5, 0, 0, "") };
            var lines = new List<string>();
            HudView.ScreenContent(MenuScreen.HighScores, GameSettings.Current, table, false, lines, new List<HudButtonSlot>());
            int line = HudView.HighScoreLine(table, 2);
            StringAssert.StartsWith("2.  5", lines[line]);
            Assert.AreEqual(-1, HudView.HighScoreLine(table, 0), "Tabloya girmeyen vurgulanmaz");
            Assert.AreEqual(-1, HudView.HighScoreLine(table, 3), "Tablo silinmişse vurgu yok");
        }

        [Test]
        public void StartInMenu_BeginsQuietly_AndThePlanetSpins()
        {
            // Ege (2026-11-19): ilk açılışta menü gezegeni dönmüyordu; denetleyicinin Start'ı oyunu sonradan başlatıp
            // dönmeyi sıfırlıyordu. Artık oturum menüden önce kurulur, dönme kalır.
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var cameraObject = new GameObject("Menü kamerası");
            _created.Add(cameraObject);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            CameraController orbit = cameraObject.AddComponent<CameraController>();
            var host = new GameObject("Açılış testi");
            _created.Add(host);
            var map = host.AddComponent<MapView>();
            map.Configure(palette, null, 1f);
            var controller = host.AddComponent<PlacementController>();
            controller.HighScores = new MemoryHighScoreStore();
            controller.Configure(camera, null, 7);
            var hud = host.AddComponent<HudView>();
            hud.Configure(controller, null, null);
            hud.Bind();
            try
            {
                hud.SetMenuDemo(true);
                hud.StartInMenu();
                Assert.IsNotNull(controller.Session, "Oturum menüden önce kuruldu (Start yeniden başlatmaz)");
                Assert.IsTrue(controller.IsShowingDemo, "Arkada örnek gezegen");
                Assert.AreEqual(MenuScreen.Main, hud.Screen);
                Assert.AreEqual(PlacementController.MenuSpinDegreesPerSecond, orbit.IdleSpinDegreesPerSecond, "Gezegen döner");

                Assert.IsTrue(hud.Press(HudButton.Play));
                Assert.AreEqual(0f, orbit.IdleSpinDegreesPerSecond, "Oyunda durur");
            }
            finally
            {
                hud.Unbind();
                hud.ReleaseResources();
                controller.ReleaseResources();
                map.ReleaseResources();
            }
        }

        [Test]
        public void MenuDemo_DrawsASampleColony_AndPlayStartsARealGame()
        {
            CellMap demo = PlacementController.BuildDemoMap(GameConfig.Default, PlacementController.DemoSeed, 30);
            Assert.Greater(demo.Count, 25, "Örnek koloni");
            Assert.AreEqual(demo.Count, PlacementController.BuildDemoMap(GameConfig.Default, PlacementController.DemoSeed, 30).Count,
                "Her açılışta aynı");
            var progress = new LevelProgress(new MemorySettingsStore());
            progress.Complete(1); // 96 hücrelik gezegen seçili: arkadaki koloni onun boyunda
            LevelProgress.Current = progress;
            _hud.SetMenuDemo(true);
            _hud.ShowMainMenu();
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            Assert.IsTrue(_controller.IsShowingDemo);
            Assert.Greater(_mapView.TileViewCount, 25, "Arkada çizildi");
            PlacementSession before = _controller.Session;
            Assert.AreEqual(0, before.PlacedCount, "Oyun oturumu değişmez");
            Assert.IsTrue(_hud.Press(HudButton.Play));
            Assert.IsFalse(_controller.IsShowingDemo);
            Assert.AreNotSame(before, _controller.Session, "Örnek haritanın yerine gerçek oyun");
            Assert.AreEqual(1, _mapView.TileViewCount, "Yalnızca başlangıç karosu");
            Assert.AreEqual(24, _controller.Session.Map.Planet.CellCount, "Yeni oyuncu küçük gezegende başlar (Ege, 2026-11-25)");
            Assert.AreEqual(LevelProgress.FirstPlanetDeck, _controller.Session.TilesLeft, "Küçük gezegenin cömert destesi");
        }

        // ---------- Ayarlar ----------

        [Test]
        public void Settings_HaveDefaults_PersistAndNotify()
        {
            var store = new MemorySettingsStore();
            var settings = new GameSettings(store);
            Assert.IsTrue(settings.Fullscreen);
            Assert.IsFalse(settings.WheelRotates);
            Assert.IsTrue(settings.Animations && settings.Hints && settings.FitLine);
            GameSetting? changed = null;
            settings.Changed += s => changed = s;
            settings.Toggle(GameSetting.Animations);
            Assert.AreEqual(GameSetting.Animations, changed);
            Assert.IsFalse(new GameSettings(store).Animations, "Saklanır ve yeniden okunur");
            StringAssert.Contains("Off", settings.Label(GameSetting.Animations));
            for (int i = 0; i < GameSettings.Count; i++)
            {
                foreach (char c in settings.Label((GameSetting)i))
                {
                    Assert.IsTrue(c == ' ' || PixelFont.Supports(c), "Çizimi olmayan harf: '" + c + "'");
                }
            }
        }

        [Test]
        public void WheelSetting_SwapsZoomAndRotate()
        {
            Assert.IsTrue(RotationInput.WheelZooms(false, false));
            Assert.IsFalse(RotationInput.WheelZooms(true, false));
            Assert.IsFalse(RotationInput.WheelZooms(false, true), "Tekerlek döndürür");
            Assert.IsTrue(RotationInput.WheelZooms(true, true), "Shift ile yakınlaşır");
        }

        [Test]
        public void HintSettings_HideTutorialAndFitLine_ButNeverThePerfectPreview()
        {
            var session = new PlacementSession(new FixedTileSource(Tile.Uniform(EdgeType.Circle)));
            var plain = new PlacementPreview(1, 2, 0);
            var perfect = new PlacementPreview(5, 5, 1);
            Assert.AreEqual(string.Empty, HudText.Hint(session, null, false, true), "İpuçları kapalı");
            Assert.AreEqual("Match 1/2", HudText.Hint(session, plain, false, true));
            Assert.AreEqual(string.Empty, HudText.Hint(session, plain, false, false), "Uyum satırı kapalı");
            Assert.AreEqual("Perfect! +1 tile", HudText.Hint(session, perfect, false, false), "Kusursuz her zaman");
        }

        // ---------- Akış ----------

        [Test]
        public void MainMenu_BlocksInput_PlayClosesIt_AndKeepsTheFreshGame()
        {
            _controller.Begin(); // açılıştaki gibi: seçili seviyenin boş oyunu
            PlacementSession before = _controller.Session;
            _hud.ShowMainMenu();
            Assert.AreEqual(MenuScreen.Main, _hud.Screen);
            Assert.IsFalse(_controller.InputEnabled, "Menü açıkken karo konmaz");
            Assert.IsTrue(_hud.TryGetButton(HudButton.Play, out _));
            Assert.IsTrue(_hud.TryGetButton(HudButton.Quit, out _));
            StringAssert.Contains("GLOBLE", _hud.ShownText);
            StringAssert.DoesNotContain("MARSROMANTIK", _hud.ShownText.ToUpperInvariant(), "Görünen ad Globle (Ege, 2026-11-19)");
            StringAssert.DoesNotContain("unlock", _hud.ShownText, "Kilit ipucu menüde sürekli yazmaz; açılır kutuda");
            Assert.IsTrue(_hud.Press(HudButton.Play));
            Assert.AreEqual(MenuScreen.None, _hud.Screen);
            Assert.IsTrue(_controller.InputEnabled);
            Assert.AreSame(before, _controller.Session, "Boş açılış oyunu aynen oynanır");
        }

        [Test]
        public void Demo_LevelButtonShowsNotAvailable_AndInGameHasRestartAndExit()
        {
            // Ege (2026-11-20): demoda Globle 2'ye geçilemez, tıklayana uyarı; oyun içinde Restart ve Exit.
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
            _hud.ShowMainMenu();
            Assert.IsTrue(_hud.Press(HudButton.CycleLevel));
            Assert.IsTrue(_hud.ShowsDemoNotice);
            Assert.AreEqual(1, LevelProgress.Current.Selected, "Seviye değişmez");

            // En sade görünüm (2026-11-24): oyun içinde yalnızca Menü ve Geri al; Restart ve Exit Menü'nün içinde.
            List<HudButtonSlot> inGame = HudView.Buttons(_controller.Session, false);
            Assert.IsFalse(inGame.Exists(b => b.Id == HudButton.NewGame || b.Id == HudButton.MainMenu));
            Assert.IsTrue(inGame.Exists(b => b.Id == HudButton.Menu) && inGame.Exists(b => b.Id == HudButton.Undo));
            try
            {
                StylePrototype.UseClassic();
                inGame = HudView.Buttons(_controller.Session, false);
                Assert.IsTrue(inGame.Exists(b => b.Id == HudButton.NewGame && b.Label == "Restart"));
                Assert.IsTrue(inGame.Exists(b => b.Id == HudButton.MainMenu && b.Label == "Exit"));
            }
            finally
            {
                StylePrototype.Reset();
            }
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
        }

        [Test]
        public void LevelPopup_ShowsTheUnlockHint_NextToTheLevelButton()
        {
            var slots = new List<HudButtonSlot>
            {
                new HudButtonSlot(HudButton.Play, "Play", true, default).WithRect(new RectInt(-60, 0, 120, 16)),
                new HudButtonSlot(HudButton.CycleLevel, "Level 1: 96 cells", false, default).WithRect(new RectInt(-60, -20, 120, 16)),
            };
            const string hint = "Cover all of level 1 to unlock level 2";
            Assert.IsTrue(HudView.TryLevelPopupRect(hint, slots, 640, out RectInt popup));
            Assert.Greater(popup.x, 60, "Düğmenin sağında");
            Assert.LessOrEqual(popup.xMax, 320, "Ekrana sığar");
            Assert.IsTrue(popup.y < -20 + 16 && popup.yMax > -20, "Düğmeyle aynı hizada");
            Assert.IsTrue(HudView.TryLevelPopupRect(hint, slots, 300, out RectInt below), "Dar ekranda");
            Assert.Less(below.yMax, -20, "Sağa sığmazsa düğmenin altına iner");
            Assert.IsFalse(HudView.TryLevelPopupRect(string.Empty, slots, 640, out _), "Hepsi açıksa kutu yok");
        }

        [Test]
        public void Settings_FromMainMenu_AndFromPause_ReturnWhereTheyCameFrom()
        {
            _hud.ShowMainMenu();
            Assert.IsTrue(_hud.Press(HudButton.Settings));
            Assert.AreEqual(MenuScreen.Settings, _hud.Screen);
            Assert.IsTrue(_hud.Press(HudButton.ToggleHints));
            Assert.IsFalse(GameSettings.Current.Hints, "Düğme ayarı değiştirir");
            Assert.IsTrue(_hud.TryGetButton(HudButton.ToggleHints, out HudButtonSlot hints));
            StringAssert.Contains("Off", hints.Label, "Etiket hemen yenilenir");
            Assert.IsTrue(_hud.Press(HudButton.Back));
            Assert.AreEqual(MenuScreen.Main, _hud.Screen);

            Assert.IsTrue(_hud.Press(HudButton.Play));
            _hud.TogglePause();
            Assert.IsTrue(_hud.TryGetButton(HudButton.Settings, out _), "Duraklatma menüsünde Ayarlar");
            Assert.IsTrue(_hud.Press(HudButton.Settings));
            Assert.IsFalse(_controller.InputEnabled);
            _hud.Back();
            Assert.AreEqual(MenuScreen.None, _hud.Screen);
            Assert.IsTrue(_hud.IsPaused, "Duraklatma menüsüne döner");
        }

        [Test]
        public void MainMenu_FromAGameInProgress_AsksFirst_AndStartsAFreshGame()
        {
            _controller.HoverAt(_mapView.Layout.CellToWorld(CellCoord.Origin.Neighbor(CellEdge.LowerRight)));
            Assert.IsTrue(_controller.PlaceAtHover());
            _hud.TogglePause();
            Assert.IsTrue(_hud.Press(HudButton.MainMenu));
            Assert.AreEqual(MenuScreen.None, _hud.Screen, "İlk basış onay ister");
            Assert.IsTrue(_hud.TryGetButton(HudButton.MainMenu, out HudButtonSlot main));
            Assert.AreEqual(HudView.NewGameConfirmLabel, main.Label);
            Assert.IsTrue(_hud.Press(HudButton.MainMenu));
            Assert.AreEqual(MenuScreen.Main, _hud.Screen);
            Assert.AreEqual(0, _controller.Session.PlacedCount, "Arkada yeni, boş oyun");
            Assert.IsFalse(_scores.Load().HasScore, "Yarım oyun rekora girmez");
        }
    }
}
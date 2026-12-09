using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Oyun içi ipuçları (Ege, 2026-11-25): tutorial'da öğretilenleri arada hatırlatır, kapatılabilir.</summary>
    public sealed class HintCoachTests
    {
        private static PlacementSession Session(int tiles, QuestRules quests = null)
        {
            var list = new Tile[tiles];
            for (int i = 0; i < tiles; i++)
            {
                list[i] = Tile.Uniform(EdgeType.Neutral); // hep eşleşir: "hiç uymadı" (Undo) ipucu araya girmez
            }
            return new PlacementSession(new ListSource(list), quests: quests);
        }

        private static MoveReport PlaceFirst(PlacementSession session)
        {
            MoveReport last = null;
            void Capture(MoveReport r) => last = r;
            session.MoveCompleted += Capture;
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                {
                    break;
                }
            }
            session.MoveCompleted -= Capture;
            return last;
        }

        [Test]
        public void StaysQuiet_InTheFirstMoves_ThenRemindsToRotate_WithCooldownAndLimit()
        {
            PlacementSession session = Session(40);
            var coach = new HintCoach();
            float now = 0f;
            for (int i = 0; i < HintCoach.QuietMoves - 1; i++)
            {
                coach.OnPlaced(session, PlaceFirst(session));
            }
            Assert.IsFalse(coach.Update(now, session), "İlk hamlelerde sessiz");
            while (session.PlacedCount < HintCoach.RotateAfterPlacements + 1)
            {
                coach.OnPlaced(session, PlaceFirst(session));
            }
            Assert.IsTrue(coach.Update(now += 100f, session));
            Assert.AreEqual(HintCoach.Tip.Rotate, coach.Current(now), "Hiç döndürmeyen oyuncuya döndürme hatırlatılır");
            Assert.AreEqual(HintCoach.Tip.None, coach.Current(now + HintCoach.ShowSeconds + 0.1f), "Bir süre sonra kalkar");
            coach.OnPlaced(session, PlaceFirst(session));
            Assert.IsFalse(coach.Update(now + 10f, session), "Bekleme süresi");

            coach.OnRotated();
            Assert.AreEqual(1, coach.ShownCount(HintCoach.Tip.Rotate));
            for (int round = 0; round < 6; round++)
            {
                for (int i = 0; i < HintCoach.RotateAfterPlacements && session.HasHand; i++)
                {
                    coach.OnPlaced(session, PlaceFirst(session));
                }
                coach.Update(now += HintCoach.CooldownSeconds + 1f, session);
            }
            Assert.LessOrEqual(coach.ShownCount(HintCoach.Tip.Rotate), HintCoach.MaxPerGame, "Oyunda en çok iki kez");
        }

        [Test]
        public void RotatingHidesTheRotateTip_AndResetStartsOver()
        {
            PlacementSession session = Session(40);
            var coach = new HintCoach();
            while (session.PlacedCount < HintCoach.RotateAfterPlacements + 1)
            {
                coach.OnPlaced(session, PlaceFirst(session));
            }
            coach.Update(100f, session);
            Assert.AreEqual(HintCoach.Tip.Rotate, coach.Current(100f));
            coach.OnRotated();
            Assert.AreEqual(HintCoach.Tip.None, coach.Current(100.5f), "Öğrendi: ipucu kalkar");
            coach.Reset();
            Assert.AreEqual(0, coach.ShownCount(HintCoach.Tip.Rotate));
        }

        [Test]
        public void PerfectHoleDetection_FindsAHoleTheHandFits()
        {
            // Küçük gezegen Nötr karolarla neredeyse dolu: son hücre beş komşusu dolu bir delik, elde ona uyan Nötr karo.
            var list = new Tile[40];
            for (int i = 0; i < list.Length; i++)
            {
                list[i] = Tile.Uniform(EdgeType.Neutral);
            }
            var session = new PlacementSession(new ListSource(list), planet: Planet.Get(1));
            Assert.IsFalse(HintCoach.HandFitsAHole(session), "Delik yokken yok");
            while (session.Map.Count < session.Map.Planet.CellCount - 1 && session.HasHand)
            {
                foreach (CellCoord cell in session.Map.GetFrontierSorted())
                {
                    if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                    {
                        break;
                    }
                }
            }
            Assert.IsTrue(HintCoach.HandFitsAHole(session), "Eldeki karo deliğe tam uyar");
            Assert.IsTrue(HintCoach.HandMatchesAnywhere(session));
        }
        [Test]
        public void FirstLineTile_ExplainsLinesAtOnce_OncePerGame()
        {
            // Tutorial Line öğretmiyor (2026-11-25): Globle 2'de ilk Line karosu gelince hemen, bir kez.
            var lineTile = new Tile(EdgeType.Track, EdgeType.Track, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral);
            var session = new PlacementSession(new ListSource(new[] { lineTile, lineTile, lineTile }));
            var coach = new HintCoach();
            Assert.IsTrue(coach.Update(0f, session), "İlk hamleden önce bile");
            Assert.AreEqual(HintCoach.Tip.Lines, coach.Current(0f));
            Assert.IsFalse(coach.Update(HintCoach.ShowSeconds + 100f, session), "Oyunda bir kez");
        }

        [Test]
        public void LinesLesson_ShowsWithoutHints_UntilALineTileIsPlaced()
        {
            // QA (2026-12-09): Line kuralı yalnızca ipuçları açıksa öğretiliyordu; artık kural olarak, öğrenilene dek.
            var lineTile = new Tile(EdgeType.Track, EdgeType.Track, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral);
            var plain = Tile.Uniform(EdgeType.Circle);
            var settings = new GameSettings(new MemorySettingsStore());
            if (settings.Hints)
            {
                settings.Toggle(GameSetting.Hints); // ipuçları kapalıyken de
            }
            Assert.IsFalse(settings.LinesLearned);
            var session = new PlacementSession(new ListSource(new[] { lineTile, plain }));
            Assert.IsTrue(HudView.ShowsLinesLesson(true, session, settings, false));
            Assert.IsFalse(HudView.ShowsLinesLesson(true, session, settings, true), "İlk oyunun dersleri sürerken değil");
            Assert.IsFalse(HudView.ShowsLinesLesson(false, session, settings, false), "Menüde değil");
            Assert.IsFalse(HudView.ShowsLinesLesson(true, new PlacementSession(new ListSource(new[] { plain, lineTile })), settings, false),
                "Elde Line yokken değil");
            settings.LinesLearned = true;
            Assert.IsFalse(HudView.ShowsLinesLesson(true, session, settings, false), "Öğrenildikten sonra bir daha yok");

            Assert.LessOrEqual(HudView.LinesLessonText.Length, 42);
            foreach (char c in HudView.LinesLessonText + HudView.WelcomeText(2))
            {
                Assert.IsTrue(c == ' ' || MarsRomantik.Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: " + c);
            }
            StringAssert.Contains("Lines", HudView.WelcomeText(2), "Line'ın ilk çıktığı gezegen yeni kuralı söyler");
            StringAssert.DoesNotContain("Lines", HudView.WelcomeText(3));
        }

        [Test]
        public void Texts_AreShortEnoughForTheStrip()
        {
            foreach (HintCoach.Tip tip in System.Enum.GetValues(typeof(HintCoach.Tip)))
            {
                Assert.LessOrEqual(HintCoach.Text(tip).Length, 42, tip.ToString());
                foreach (char c in HintCoach.Text(tip))
                {
                    Assert.IsTrue(c == ' ' || MarsRomantik.Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: " + c);
                }
            }
        }

        [Test]
        public void HintsSetting_TurnsTheCoachAndReminderOff()
        {
            var settings = new GameSettings(new MemorySettingsStore());
            Assert.IsTrue(settings.Hints, "Varsayılan açık");
            StringAssert.Contains("(H)", settings.Label(GameSetting.Hints), "Ayar H tuşunu söyler");
            settings.Toggle(GameSetting.Hints);
            Assert.IsFalse(settings.Hints);
        }
    }
}

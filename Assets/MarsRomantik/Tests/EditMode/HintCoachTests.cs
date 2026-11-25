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
            // Beş komşusu dolu, hepsi Daire'ye bakan bir delik ve elde Daire karosu.
            // Tutorial'ın delik kurulumu: beş komşusu dolu bir delik ve ele ona her kenarıyla uyan karo.
            var source = new ScriptedTileSource(Tutorial.DeckSize);
            var session = new PlacementSession(source, quests: Tutorial.Rules());
            Assert.IsFalse(HintCoach.HandFitsAHole(session), "Delik yokken yok");
            var tutorial = new Tutorial(session, source);
            tutorial.PressButton();          // Place
            tutorial.OnTurned(5f);           // çevirme öğrenildi
            tutorial.OnRotated();            // döndürme öğrenildi
            while (tutorial.Step < TutorialStep.Perfect)
            {
                MoveReport last = null;
                void Capture(MoveReport r) => last = r;
                session.MoveCompleted += Capture;
                foreach (CellCoord cell in session.Map.GetFrontierSorted())
                {
                    bool placed = false;
                    for (int r = 0; r < CellEdges.Count && !placed; r++)
                    {
                        EdgeFit[] fits = session.GetHandEdgeFits(cell);
                        bool colorMatch = false;
                        for (int e = 0; e < fits.Length; e++)
                        {
                            colorMatch |= fits[e] == EdgeFit.Match && session.Hand[(CellEdge)e] != EdgeType.Neutral;
                        }
                        if (session.CheckHand(cell) == PlacementResult.Ok && (colorMatch || tutorial.Step == TutorialStep.Place))
                        {
                            placed = session.TryPlaceHand(cell) == PlacementResult.Ok;
                        }
                        else
                        {
                            session.RotateHandClockwise();
                        }
                    }
                    if (placed)
                    {
                        break;
                    }
                }
                session.MoveCompleted -= Capture;
                tutorial.OnPlaced(last);
            }
            Assert.AreEqual(TutorialStep.Perfect, tutorial.Step);
            Assert.IsTrue(HintCoach.HandFitsAHole(session), "Eldeki karo deliğe tam uyar");
            Assert.IsTrue(HintCoach.HandMatchesAnywhere(session));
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

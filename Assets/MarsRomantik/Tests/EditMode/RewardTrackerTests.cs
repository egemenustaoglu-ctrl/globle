using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Oyun cilası (Ege, 2026-11-25): puan yazısı, temiz seri, gezegen eşikleri, oyun içi yeni rekor.</summary>
    public sealed class RewardTrackerTests
    {
        private static PlacementSession Session(int tiles)
        {
            var list = new Tile[tiles];
            for (int i = 0; i < tiles; i++)
            {
                list[i] = Tile.Uniform(EdgeType.Neutral); // Nötr–Nötr eşleşir: her hamle uyar
            }
            return new PlacementSession(new ListSource(list));
        }

        // Ön sıradaki ilk hücreye koyar; hamlenin raporunu döndürür.
        private static MoveReport Place(PlacementSession session)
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

        // En çok dolu komşusu olan hücreye koyar (iyi oyuncu gibi: çok kenar eşleşir).
        private static MoveReport PlaceSnug(PlacementSession session)
        {
            CellCoord best = default;
            int most = -1;
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                int n = session.Map.OccupiedNeighborCount(cell);
                if (n > most && session.CheckHand(cell) == PlacementResult.Ok)
                {
                    most = n;
                    best = cell;
                }
            }
            MoveReport last = null;
            void Capture(MoveReport r) => last = r;
            session.MoveCompleted += Capture;
            session.TryPlaceHand(best);
            session.MoveCompleted -= Capture;
            return last;
        }

        private static List<RewardEvent> PlayAll(PlacementSession session, RewardTracker tracker, bool celebrate, int best)
        {
            var events = new List<RewardEvent>();
            while (session.HasHand && !session.IsOver)
            {
                MoveReport report = Place(session);
                if (report == null)
                {
                    break;
                }
                events.Add(tracker.OnPlaced(session, report, celebrate, best));
            }
            return events;
        }

        [Test]
        public void Milestones_FireOnceEach_InOrder_OnlyInRealGames()
        {
            PlacementSession session = Session(400);
            var tracker = new RewardTracker();
            List<RewardEvent> events = PlayAll(session, tracker, true, -1);
            var milestones = events.FindAll(e => e.MilestonePercent > 0).ConvertAll(e => e.MilestonePercent);
            CollectionAssert.AreEqual(RewardTracker.MilestonePercents, milestones, "%25, %50, %75 birer kez");

            PlacementSession tutorialLike = Session(400);
            List<RewardEvent> quiet = PlayAll(tutorialLike, new RewardTracker(), false, -1);
            Assert.IsFalse(quiet.Exists(e => e.MilestonePercent > 0 || e.NewBest), "Tutorial ve test oyununda kutlama yok");
        }

        [Test]
        public void NewBest_FiresOnceWhenTheOldRecordIsPassed_AndNeverWithoutARecord()
        {
            PlacementSession session = Session(40);
            var tracker = new RewardTracker();
            const int best = 60;
            List<RewardEvent> events = PlayAll(session, tracker, true, best);
            List<RewardEvent> bests = events.FindAll(e => e.NewBest);
            Assert.AreEqual(1, bests.Count, "Bir kez");
            int index = events.IndexOf(bests[0]);
            Assert.Greater(session.Score, best);

            PlacementSession first = Session(40);
            Assert.IsFalse(PlayAll(first, new RewardTracker(), true, -1).Exists(e => e.NewBest), "İlk oyunda rekor kutlaması yok");
            Assert.GreaterOrEqual(index, 0);
        }

        [Test]
        public void Streak_CountsConsecutiveCleanPlacements_AndUndoEndsIt()
        {
            PlacementSession session = Session(60);
            var tracker = new RewardTracker();
            int expected = 0;
            for (int i = 0; i < 25 && session.HasHand; i++)
            {
                RewardEvent e = tracker.OnPlaced(session, PlaceSnug(session), true, -1);
                bool clean = e.Matches >= RewardTracker.CleanMatches;
                expected = clean ? expected + 1 : 0;
                Assert.AreEqual(expected, e.Streak, "Hamle " + i);
                Assert.AreEqual(e.Streak, tracker.Streak);
            }
            Assert.GreaterOrEqual(tracker.Streak, RewardTracker.StreakFrom, "Hep uyan Nötr karolar seri yapar");
            tracker.OnUndone();
            Assert.AreEqual(0, tracker.Streak);
        }

        [Test]
        public void Fit_CountsMatchesAndMismatches()
        {
            var list = new[] { Tile.Uniform(EdgeType.Circle), Tile.Uniform(EdgeType.Circle), Tile.Uniform(EdgeType.Square) };
            var session = new PlacementSession(new ListSource(list));
            var tracker = new RewardTracker();
            MoveReport report = Place(session);
            (int matches, int mismatches) = tracker.Fit(session.Map, report.Cell);
            Assert.AreEqual(1, matches + mismatches, "Başlangıç karosunun yanında tek komşu");
            CellCoord empty = default;
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                empty = cell;
                break;
            }
            Assert.AreEqual((0, 0), tracker.Fit(session.Map, empty), "Boş hücre");
        }

        [Test]
        public void Pitches_RiseWithMatchesAndStreak_WithinLimits()
        {
            Assert.Less(RewardTracker.PlacePitch(0), RewardTracker.PlacePitch(5));
            Assert.AreEqual(RewardTracker.PlacePitch(5), RewardTracker.PlacePitch(9), "Beş kenarda durur");
            Assert.AreEqual(1f, RewardTracker.StreakPitch(RewardTracker.StreakFrom), 1e-4f);
            Assert.Less(RewardTracker.StreakPitch(4), RewardTracker.StreakPitch(6));
            Assert.LessOrEqual(RewardTracker.StreakPitch(100), 1.5f);
        }

        [Test]
        public void Texts_AreDrawable()
        {
            var texts = new List<string> { RewardTracker.NewBestText, HudView.PopupText(new RewardEvent(default, 35, 2, 3, false, 0, false)) };
            foreach (int p in RewardTracker.MilestonePercents)
            {
                texts.Add(RewardTracker.MilestoneText(p));
            }
            foreach (string text in texts)
            {
                foreach (char c in text)
                {
                    Assert.IsTrue(c == ' ' || MarsRomantik.Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: " + c + " (" + text + ")");
                }
            }
            Assert.AreEqual("+35", HudView.PopupText(new RewardEvent(default, 35, 2, 1, false, 0, false)));
            Assert.AreEqual("+35  4 in a row", HudView.PopupText(new RewardEvent(default, 35, 2, 4, false, 0, false)), "Seri çarpan sanılmasın");
        }

        [Test]
        public void PopupLift_RisesFastThenSettles()
        {
            Assert.AreEqual(0f, HudView.PopupLift(0f), 1e-4f);
            Assert.AreEqual(HudView.PopupRise, HudView.PopupLift(1f), 1e-4f);
            Assert.Greater(HudView.PopupLift(0.3f), HudView.PopupRise * 0.5f, "Önce hızlı");
        }
    }
}

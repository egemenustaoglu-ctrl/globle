using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Puan sistemi (Ege'nin kararları, 2026-11-19; kural sürümü 11):
    /// <list type="bullet">
    /// <item>karo 10;</item>
    /// <item>uyan element ya da hat kenarı 5, enerjili grupta ×2;</item>
    /// <item>Nötr–Nötr uyumu ve uymayan değen kenar 2;</item>
    /// <item>hat taşıyan karo, hattın uzunluğu × 2;</item>
    /// <item>kusursuz hücre 25;</item>
    /// <item>görev 50 + hedef başına 5.</item>
    /// </list>
    /// Skor biriken puandır; geri almayla geri döner.
    /// </summary>
    public class PointsTests
    {
        private static readonly CellCoord E = CellCoord.Origin.Neighbor(CellEdge.LowerRight);

        // Bağımsız hesap: karo konduktan sonra, konmadan önceki uyumlarla.
        private static int Expected(CellMap map, CellCoord cell, Tile tile, EdgeFit[] fits, out bool energizedMatch, out int rail)
        {
            energizedMatch = false;
            int points = ScoreRules.TilePoints;
            for (int i = 0; i < fits.Length; i++)
            {
                if (fits[i] == EdgeFit.Open)
                {
                    continue;
                }
                if (fits[i] == EdgeFit.Match && tile[(CellEdge)i] != EdgeType.Neutral)
                {
                    points += 5; // enerji çarpanı 2026-11-20'de kalktı
                }
                else
                {
                    points += 2;
                }
            }
            rail = map.Tracks.TryGetLine(cell, out TrackLine line) ? line.Length : 0;
            return points + rail * 2;
        }

        [Test]
        public void NeutralMatches_ScoreLikeATouch()
        {
            var session = new PlacementSession(new ListSource(Tile.Uniform(EdgeType.Neutral), Tile.Uniform(EdgeType.Neutral)));
            EdgeFit[] fits = session.GetHandEdgeFits(E);
            int touching = 0;
            foreach (EdgeFit fit in fits)
            {
                if (fit != EdgeFit.Open) touching++;
            }
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(E));
            Assert.Greater(touching, 0);
            Assert.AreEqual(ScoreRules.TilePoints + touching * ScoreRules.TouchPoints
                + report.PerfectCells.Count * ScoreRules.PerfectPoints, report.PointsGained, "Boş–boş uyumu 2 puan");
        }

        [Test]
        public void QuestPoints_GrowWithTheTarget()
        {
            Assert.AreEqual(50, ScoreRules.QuestPointsBase);
            Assert.Greater(ScoreRules.QuestPointsPerTarget, 0, "Büyük hedef, çok puan");
            Assert.Greater(ScoreRules.MatchPoints, ScoreRules.TouchPoints, "Uyan kenar değen kenardan çok puan");
        }

        [Test]
        public void Move_AddsItsPoints_PreviewAgrees_AndUndoTakesThemBack()
        {
            var session = new PlacementSession(new ListSource(Tile.Uniform(EdgeType.Circle), Tile.Uniform(EdgeType.Circle),
                Tile.Uniform(EdgeType.Circle)));
            Assert.AreEqual(0, session.Score, "Oyun başında skor 0");
            Assert.IsTrue(session.TryPreviewPlacement(E, out PlacementPreview preview));
            MoveReport report = null;
            session.MoveCompleted += r => report = r;

            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(E));
            int expected = report.PointsGained;
            Assert.AreEqual(expected, session.Points);
            Assert.AreEqual(session.Points, session.Score, "Gezegen dolmadan bonus yok");
            Assert.AreEqual(expected, preview.Points, "Önizleme konunca kazanılanla aynı");
            Assert.Greater(expected, ScoreRules.TilePoints, "Başlangıç karosuna değdi: kenar puanı da var");

            Assert.IsTrue(session.TryUndo());
            Assert.AreEqual(0, session.Points, "Geri alma puanı da geri alır");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(E));
            Assert.AreEqual(expected, session.Points, "Yeniden konunca aynı puan");
        }

        [Test]
        public void RealGames_EveryMoveMatchesTheRules_IncludingLines()
        {
            // Gerçek destelerle: her hamlenin puanı kurallara uyar, önizleme aynı puanı söyler; enerjili uyum ve hat puanı
            // gerçekten görülür (test boş geçmesin).
            bool sawRail = false, sawBolt = false;
            for (int seed = 1; seed <= 12; seed++)
            {
                PlacementSession session = PlacementSession.ForGame(GameConfig.Default, seed);
                int sum = 0;
                for (int move = 0; move < 60 && session.HasHand; move++)
                {
                    bool placed = false;
                    foreach (CellCoord cell in session.Map.GetFrontierSorted())
                    {
                        for (int turn = 0; turn < CellEdges.Count && !placed; turn++)
                        {
                            if (session.CheckHand(cell) != PlacementResult.Ok)
                            {
                                session.RotateHandClockwise();
                                continue;
                            }
                            Tile hand = session.Hand;
                            EdgeFit[] fits = session.GetHandEdgeFits(cell);
                            Assert.IsTrue(session.TryPreviewPlacement(cell, out PlacementPreview preview));
                            MoveReport report = null;
                            session.MoveCompleted += Capture;
                            void Capture(MoveReport r) => report = r;
                            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                            session.MoveCompleted -= Capture;
                            int questPoints = 0;
                            foreach (Quest quest in report.CompletedQuests)
                            {
                                questPoints += ScoreRules.QuestPoints(quest);
                            }
                            // Bukalemun karo komşularının tipini alarak puanlanır; öbür karolarda report.Placed eldekidir.
                            Assert.IsTrue(hand.IsAdaptive || report.Placed == hand);
                            int expected = Expected(session.Map, cell, report.Placed, fits, out bool _, out int rail)
                                + report.PerfectCells.Count * ScoreRules.PerfectPoints + questPoints;
                            Assert.AreEqual(expected, report.PointsGained, "tohum " + seed + ", hamle " + move);
                            Assert.AreEqual(report.PointsGained, preview.Points, "önizleme, tohum " + seed + ", hamle " + move);
                            sawBolt |= hand.CountOf(EdgeType.Bolt) > 0;
                            sawRail |= rail > 1;
                            sum += report.PointsGained;
                            placed = true;
                        }
                        if (placed)
                        {
                            break;
                        }
                    }
                    if (!placed)
                    {
                        break;
                    }
                }
                Assert.AreEqual(sum, session.Points);
            }
            Assert.IsFalse(sawBolt, "Enerji kalktı (2026-11-20): destede Şimşek kenarı yok");
            Assert.IsTrue(sawRail, "Uzayan hat görülmedi");
        }
    }
}

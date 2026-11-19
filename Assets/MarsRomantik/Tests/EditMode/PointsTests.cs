using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Puan sistemi (Ege'nin kararı, 2026-11-19; kural sürümü 11): her karo taban puan, uyan kenar 5, uymayan ama değen kenar
    /// 2, kusursuz hücre 25, görev 50 + hedef başına 5. Skor biriken puandır; geri almayla geri döner.
    /// </summary>
    public class PointsTests
    {
        private static readonly CellCoord E = CellCoord.Origin.Neighbor(CellEdge.LowerRight);

        [Test]
        public void PlacementPoints_TileBase_MatchAndTouchEdges()
        {
            Assert.AreEqual(ScoreRules.TilePoints, ScoreRules.PlacementPoints(new EdgeFit[5]), "Komşusuz karo yalnızca taban puan");
            var fits = new[] { EdgeFit.Match, EdgeFit.Mismatch, EdgeFit.Match, EdgeFit.Open, EdgeFit.Open };
            Assert.AreEqual(10 + 5 + 2 + 5, ScoreRules.PlacementPoints(fits));
            Assert.AreEqual(ScoreRules.PlacementPoints(fits), ScoreRules.PlacementPoints(2, 3), "Sayılarla da aynı");
            Assert.Greater(ScoreRules.MatchPoints, ScoreRules.TouchPoints, "Uyan kenar değen kenardan çok puan");
        }

        [Test]
        public void QuestPoints_GrowWithTheTarget()
        {
            Assert.AreEqual(50, ScoreRules.QuestPointsBase);
            Assert.Greater(ScoreRules.QuestPointsPerTarget, 0, "Büyük hedef, çok puan");
        }

        [Test]
        public void Move_AddsItsPoints_PreviewAgrees_AndUndoTakesThemBack()
        {
            var session = new PlacementSession(new ListSource(Tile.Uniform(EdgeType.Neutral), Tile.Uniform(EdgeType.Neutral),
                Tile.Uniform(EdgeType.Neutral)));
            Assert.AreEqual(0, session.Score, "Oyun başında skor 0");
            EdgeFit[] fits = session.GetHandEdgeFits(E);
            Assert.IsTrue(session.TryPreviewPlacement(E, out PlacementPreview preview));
            MoveReport report = null;
            session.MoveCompleted += r => report = r;

            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(E));
            int expected = ScoreRules.PlacementPoints(fits) + report.PerfectCells.Count * ScoreRules.PerfectPoints;
            Assert.AreEqual(expected, report.PointsGained);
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
        public void RealGame_ScoreIsTheSumOfMovePoints()
        {
            PlacementSession session = PlacementSession.ForGame(GameConfig.Default, 12345);
            int sum = 0;
            session.MoveCompleted += r => sum += r.PointsGained;
            for (int move = 0; move < 30 && session.HasHand; move++)
            {
                var frontier = session.Map.GetFrontierSorted();
                bool placed = false;
                foreach (CellCoord cell in frontier)
                {
                    if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                    {
                        placed = true;
                        break;
                    }
                }
                if (!placed)
                {
                    break;
                }
            }
            Assert.Greater(session.PlacedCount, 10);
            Assert.AreEqual(sum, session.Points);
            Assert.GreaterOrEqual(session.Points, session.PlacedCount * ScoreRules.TilePoints);
        }
    }
}

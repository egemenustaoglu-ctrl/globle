using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using NUnit.Framework;
using static MarsRomantik.Tests.EditMode.TestKit;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Kahire beşgen ızgarası: hücre, komşuluk tablosu, düzen (Ege'nin kararı, 2026-11-19).</summary>
    public class CellCoordTests
    {
        private const double Tolerance = 1e-9;
        private static readonly CellLayout Layout = new CellLayout(1.0);

        private static IEnumerable<CellCoord> Sample()
        {
            for (int x = -3; x <= 3; x++)
            {
                for (int y = -3; y <= 3; y++)
                {
                    for (int k = 0; k < CellCoord.Orientations; k++)
                    {
                        yield return new CellCoord(x, y, k);
                    }
                }
            }
        }

        // ---------- Hücre ----------

        [Test]
        public void Cell_Equality_Hash_Order_AndValidation()
        {
            Assert.AreEqual(new CellCoord(1, 2, 3), new CellCoord(1, 2, 3));
            Assert.AreNotEqual(new CellCoord(1, 2, 3), new CellCoord(1, 2, 2));
            Assert.IsTrue(new CellCoord(0, 0, 0) == CellCoord.Origin);
            Assert.AreEqual(Sample().Count(), Sample().Select(c => c.GetHashCode()).Distinct().Count(), "Küçük alanda hash çakışmaz.");
            Assert.Less(new CellCoord(0, 5, 3).CompareTo(new CellCoord(1, 0, 0)), 0, "Önce X.");
            Assert.Less(new CellCoord(1, 0, 3).CompareTo(new CellCoord(1, 1, 0)), 0, "Sonra Y.");
            Assert.Less(new CellCoord(1, 1, 0).CompareTo(new CellCoord(1, 1, 1)), 0, "Sonra K.");
            Assert.Throws<ArgumentOutOfRangeException>(() => new CellCoord(0, 0, 4));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CellCoord(0, 0, -1));
            Assert.AreEqual("(1, -2, 3)", new CellCoord(1, -2, 3).ToString());
        }

        // ---------- Komşuluk ----------

        [Test]
        public void Neighbors_AreFiveDistinctCells_AndSymmetric()
        {
            foreach (CellCoord cell in Sample())
            {
                CellCoord[] neighbors = cell.Neighbors();
                Assert.AreEqual(5, neighbors.Length);
                Assert.AreEqual(5, neighbors.Distinct().Count(), cell + " komşuları farklı olmalı.");
                Assert.IsFalse(neighbors.Contains(cell));
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    var edge = (CellEdge)e;
                    Assert.AreEqual(cell, cell.Neighbor(edge).Neighbor(CellEdges.Opposite(edge)),
                        cell + " kenar " + e + ": komşunun karşı kenarı geri dönmeli.");
                }
            }
        }

        [Test]
        public void Neighbors_ShareTheEdgeGeometrically()
        {
            // Kenar i köşe i'den köşe i+1'e gider; komşunun karşı kenarı aynı doğru parçası, ters yönde.
            foreach (CellCoord cell in Sample())
            {
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    CellCoord neighbor = cell.Neighbor((CellEdge)e);
                    int back = Back(e);
                    AssertSame(Layout.Corner(cell, e), Layout.Corner(neighbor, (back + 1) % 5), cell + " kenar " + e + " başı");
                    AssertSame(Layout.Corner(cell, (e + 1) % 5), Layout.Corner(neighbor, back), cell + " kenar " + e + " sonu");
                }
            }
        }

        [Test]
        public void Opposite_IsTheFixedInvolution()
        {
            CollectionAssert.AreEqual(new[] { 0, 2, 1, 4, 3 }, Enumerable.Range(0, 5).Select(Back).ToArray());
            for (int e = 0; e < 5; e++)
            {
                Assert.AreEqual(e, Back(Back(e)));
            }
        }

        [Test]
        public void Area_GrowsLikeTheCairoCoordinationSequence()
        {
            // Wikipedia (Cairo pentagonal tiling): 1, 5, 11, 16, 21, 27, ...
            int[] cumulative = { 1, 6, 17, 33, 54, 81 };
            for (int r = 0; r < cumulative.Length; r++)
            {
                Assert.AreEqual(cumulative[r], Area(r).Count(), "Yarıçap " + r);
            }
        }

        [Test]
        public void Corners_AreSharedByThreeOrFourCells()
        {
            var counts = new Dictionary<CornerKey, int>();
            foreach (CellCoord cell in Sample())
            {
                for (int i = 0; i < 5; i++)
                {
                    CornerKey key = CornerKey.Of(cell, i);
                    counts[key] = counts.TryGetValue(key, out int n) ? n + 1 : 1;
                    AssertSame(Layout.Corner(cell, i), Layout.Corner(key.Owner, key.Corner), cell + " köşe " + i + " kanonik anahtarla aynı yerde");
                }
            }
            // İç köşeler (örnek alanın kenarında olmayanlar) 3 ya da 4 hücrede.
            var inner = counts.Where(kv => Math.Abs(kv.Key.Owner.X) <= 1 && Math.Abs(kv.Key.Owner.Y) <= 1).Select(kv => kv.Value).ToList();
            Assert.IsTrue(inner.All(n => n == 3 || n == 4), string.Join(",", inner.Distinct()));
            Assert.IsTrue(inner.Contains(3) && inner.Contains(4));
        }

        [Test]
        public void Edges_AdjacencyRotationAndIndex()
        {
            Assert.IsTrue(CellEdges.AreAdjacent(CellEdge.LowerRight, CellEdge.Base), "4 ile 0 bitişik.");
            Assert.IsFalse(CellEdges.AreAdjacent(CellEdge.Base, CellEdge.UpperLeft));
            Assert.AreEqual(CellEdge.Base, CellEdges.RotateClockwise(CellEdge.LowerRight, 1));
            Assert.AreEqual(CellEdge.LowerRight, CellEdges.RotateClockwise(CellEdge.Base, -1));
            Assert.AreEqual(CellEdge.UpperLeft, CellEdges.RotateClockwise(CellEdge.UpperLeft, 5));
            Assert.Throws<ArgumentOutOfRangeException>(() => CellEdges.FromIndex(5));
            Assert.Throws<ArgumentOutOfRangeException>(() => CellEdges.Opposite((CellEdge)7));
        }

        // ---------- Düzen ----------

        [Test]
        public void Layout_Origin_AreaAndAngles()
        {
            WorldPoint origin = Layout.CellToWorld(CellCoord.Origin);
            Assert.AreEqual(0.0, origin.X, Tolerance);
            Assert.AreEqual(0.0, origin.Z, Tolerance);
            var corners = Enumerable.Range(0, 5).Select(i => Layout.Corner(CellCoord.Origin, i)).ToArray();
            double area = 0;
            for (int i = 0; i < 5; i++)
            {
                WorldPoint a = corners[i], b = corners[(i + 1) % 5];
                area += a.X * b.Z - b.X * a.Z;
            }
            Assert.AreEqual(3 * Math.Sqrt(3) / 2, Math.Abs(area) / 2, 1e-9, "Alan, köşe yarıçapı 1 olan altıgeninkine eşit.");
            Assert.Less(area, 0.0, "Köşeler saat yönünde (yukarıdan bakınca).");
            double[] angles = Enumerable.Range(0, 5).Select(i => Angle(corners[(i + 4) % 5], corners[i], corners[(i + 1) % 5])).ToArray();
            CollectionAssert.AreEqual(new[] { 120.0, 120.0, 90.0, 120.0, 90.0 }, angles.Select(a => Math.Round(a, 6)).ToArray());
            double[] lengths = Enumerable.Range(0, 5).Select(i => Length(corners[i], corners[(i + 1) % 5])).ToArray();
            Assert.AreEqual(Math.Sqrt(3) - 1, lengths[0] / lengths[1], 1e-9, "Kısa taban / uzun kenar = √3 − 1.");
            for (int i = 2; i < 5; i++)
            {
                Assert.AreEqual(lengths[1], lengths[i], 1e-9);
            }
        }

        [Test]
        public void Layout_OrientationsAreQuarterTurns()
        {
            for (int k = 1; k < 4; k++)
            {
                for (int i = 0; i < 5; i++)
                {
                    WorldPoint a = CellLayout.LocalCorner(0, i), b = CellLayout.LocalCorner(k, i);
                    double angle = k * Math.PI / 2;
                    Assert.AreEqual(a.X * Math.Cos(angle) - a.Z * Math.Sin(angle), b.X, 1e-9);
                    Assert.AreEqual(a.X * Math.Sin(angle) + a.Z * Math.Cos(angle), b.Z, 1e-9);
                }
            }
        }

        [Test]
        public void Layout_WorldToCell_RoundTripsCentersAndInteriorPoints()
        {
            var layout = new CellLayout(1.7);
            foreach (CellCoord cell in Sample())
            {
                WorldPoint center = layout.CellToWorld(cell);
                Assert.AreEqual(cell, layout.WorldToCell(center), "Merkez");
                for (int i = 0; i < 5; i++)
                {
                    WorldPoint corner = layout.Corner(cell, i);
                    // Merkezle köşe arasında %80: içeride.
                    var inside = new WorldPoint(center.X + (corner.X - center.X) * 0.8, center.Z + (corner.Z - center.Z) * 0.8);
                    Assert.AreEqual(cell, layout.WorldToCell(inside), cell + " köşe " + i + " yönü");
                }
            }
        }

        [Test]
        public void Layout_EdgePointsAreDeterministic_AndBadInputFails()
        {
            WorldPoint a = Layout.Corner(CellCoord.Origin, 1), b = Layout.Corner(CellCoord.Origin, 2);
            var onEdge = new WorldPoint((a.X + b.X) / 2, (a.Z + b.Z) / 2);
            CellCoord first = Layout.WorldToCell(onEdge);
            Assert.IsTrue(first == CellCoord.Origin || first == CellCoord.Origin.Neighbor(CellEdge.LowerLeft));
            Assert.AreEqual(first, Layout.WorldToCell(onEdge), "Aynı noktada aynı sonuç.");
            Assert.IsFalse(Layout.TryWorldToCell(new WorldPoint(double.NaN, 0), out _));
            Assert.IsFalse(Layout.TryWorldToCell(new WorldPoint(1e300, 0), out _));
            Assert.Throws<ArgumentException>(() => Layout.WorldToCell(new WorldPoint(double.PositiveInfinity, 0)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CellLayout(0));
            Assert.Throws<InvalidOperationException>(() => default(CellLayout).CellToWorld(CellCoord.Origin));
        }

        [Test]
        public void StartCell_IsTheOrigin()
        {
            Assert.AreEqual(CellCoord.Origin, CellMap.StartCell);
            Assert.AreEqual(At(4, 1), CellMap.StartCell.Neighbor(CellEdge.LowerRight).Neighbor(CellEdge.LowerLeft));
            Assert.AreEqual(CellMap.StartCell, At(4, 3), "Karşı kenardan geri dönülür (4 ↔ 3).");
        }

        private static void AssertSame(WorldPoint expected, WorldPoint actual, string message)
        {
            Assert.AreEqual(expected.X, actual.X, 1e-9, message);
            Assert.AreEqual(expected.Z, actual.Z, 1e-9, message);
        }

        private static double Angle(WorldPoint previous, WorldPoint at, WorldPoint next)
        {
            double ux = previous.X - at.X, uz = previous.Z - at.Z, vx = next.X - at.X, vz = next.Z - at.Z;
            return Math.Acos((ux * vx + uz * vz) / Math.Sqrt((ux * ux + uz * uz) * (vx * vx + vz * vz))) * 180 / Math.PI;
        }

        private static double Length(WorldPoint a, WorldPoint b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Z - b.Z) * (a.Z - b.Z));
    }
}

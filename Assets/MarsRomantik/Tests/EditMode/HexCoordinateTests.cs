using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M0-1 altıgen koordinat sistemi testleri (QA planı H1–H8).</summary>
    public class HexCoordinateTests
    {
        private const double Epsilon = 1e-9;
        private static readonly double Sqrt3 = Math.Sqrt(3.0);

        private static IEnumerable<HexCoord> SampleCells()
        {
            for (int q = -12; q <= 12; q++)
            {
                for (int r = -12; r <= 12; r++)
                {
                    yield return new HexCoord(q, r);
                }
            }
            yield return new HexCoord(1000, -1000);
            yield return new HexCoord(-1000, 1000);
            yield return new HexCoord(1000, 1000);
            yield return new HexCoord(-1000, -1000);
            yield return new HexCoord(123456, -654321);
        }

        // H1
        [Test]
        public void Origin_Neighbors_FollowContractOrder()
        {
            var expected = new[]
            {
                new HexCoord(1, 0), new HexCoord(0, 1), new HexCoord(-1, 1),
                new HexCoord(-1, 0), new HexCoord(0, -1), new HexCoord(1, -1),
            };
            CollectionAssert.AreEqual(expected, HexCoord.Origin.Neighbors());
        }

        [Test]
        public void Direction_Values_MatchEdgeIndices()
        {
            Assert.AreEqual(0, (int)HexDirection.East);
            Assert.AreEqual(1, (int)HexDirection.SouthEast);
            Assert.AreEqual(2, (int)HexDirection.SouthWest);
            Assert.AreEqual(3, (int)HexDirection.West);
            Assert.AreEqual(4, (int)HexDirection.NorthWest);
            Assert.AreEqual(5, (int)HexDirection.NorthEast);
        }

        // H2
        [Test]
        public void Opposite_IsIndexPlusThree_AndInvolutive()
        {
            for (int i = 0; i < HexDirections.Count; i++)
            {
                var d = (HexDirection)i;
                Assert.AreEqual((i + 3) % 6, (int)HexDirections.Opposite(d), $"kenar {i}");
                Assert.AreEqual(d, HexDirections.Opposite(HexDirections.Opposite(d)), $"kenar {i}");
            }
        }

        // H3
        [Test]
        public void NeighborThenOppositeNeighbor_ReturnsStart()
        {
            var starts = new[] { HexCoord.Origin, new HexCoord(3, -7), new HexCoord(-5, -5), new HexCoord(1000, -1000) };
            foreach (var start in starts)
            {
                for (int i = 0; i < HexDirections.Count; i++)
                {
                    var d = (HexDirection)i;
                    Assert.AreEqual(start, start.Neighbor(d).Neighbor(HexDirections.Opposite(d)), $"{start} kenar {i}");
                }
            }
        }

        [Test]
        public void Neighbors_OfAnyCell_AreSixDistinctCells()
        {
            var cell = new HexCoord(-4, 9);
            var set = new HashSet<HexCoord>(cell.Neighbors());
            Assert.AreEqual(6, set.Count);
            Assert.IsFalse(set.Contains(cell));
        }

        // H4
        [Test]
        public void AreAdjacent_OnlyNeighbouringIndices()
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    bool expected = (i + 1) % 6 == j || (j + 1) % 6 == i;
                    Assert.AreEqual(expected, HexDirections.AreAdjacent((HexDirection)i, (HexDirection)j), $"{i}-{j}");
                }
            }
            Assert.IsTrue(HexDirections.AreAdjacent(HexDirection.NorthEast, HexDirection.East), "5 ile 0 bitişik");
            Assert.IsFalse(HexDirections.AreAdjacent(HexDirection.East, HexDirection.West), "0 ile 3 bitişik değil");
        }

        [Test]
        public void FromIndex_RejectsOutOfRange()
        {
            Assert.AreEqual(HexDirection.NorthEast, HexDirections.FromIndex(5));
            Assert.Throws<ArgumentOutOfRangeException>(() => HexDirections.FromIndex(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => HexDirections.FromIndex(6));
            Assert.Throws<ArgumentOutOfRangeException>(() => HexDirections.Offset((HexDirection)7));
        }

        // H5
        [TestCase(1.0)]
        [TestCase(0.5)]
        [TestCase(2.75)]
        public void CellToWorldToCell_RoundTrips(double size)
        {
            var layout = new HexLayout(size);
            foreach (var cell in SampleCells())
            {
                Assert.AreEqual(cell, layout.WorldToCell(layout.CellToWorld(cell)), $"{cell} boyut {size}");
            }
        }

        // H6
        [Test]
        public void CellToWorld_MatchesContractFormula()
        {
            const double size = 2.0;
            var layout = new HexLayout(size);

            var origin = layout.CellToWorld(HexCoord.Origin);
            Assert.AreEqual(0.0, origin.X, Epsilon);
            Assert.AreEqual(0.0, origin.Z, Epsilon);

            var east = layout.CellToWorld(new HexCoord(1, 0));
            Assert.AreEqual(size * Sqrt3, east.X, Epsilon);
            Assert.AreEqual(0.0, east.Z, Epsilon);

            var southEast = layout.CellToWorld(new HexCoord(0, 1));
            Assert.AreEqual(size * Sqrt3 / 2.0, southEast.X, Epsilon);
            Assert.AreEqual(-size * 1.5, southEast.Z, Epsilon);

            Assert.Less(layout.CellToWorld(new HexCoord(0, 5)).Z, layout.CellToWorld(new HexCoord(0, 4)).Z,
                "r arttıkça z azalmalı (ekranda aşağı).");
        }

        [Test]
        public void Neighbors_AreAtEqualDistance()
        {
            var layout = new HexLayout(1.0);
            var center = new HexCoord(2, -3);
            var c = layout.CellToWorld(center);
            foreach (var n in center.Neighbors())
            {
                var p = layout.CellToWorld(n);
                double dist = Math.Sqrt((p.X - c.X) * (p.X - c.X) + (p.Z - c.Z) * (p.Z - c.Z));
                Assert.AreEqual(Sqrt3, dist, 1e-9, n.ToString());
            }
        }

        // H7
        [Test]
        public void PointsInsideCell_MapToThatCell()
        {
            const double size = 1.0;
            var layout = new HexLayout(size);
            double inner = size * Sqrt3 / 2.0; // merkezden kenar ortasına uzaklık
            var cells = new[] { HexCoord.Origin, new HexCoord(7, -2), new HexCoord(-9, 4) };

            foreach (var cell in cells)
            {
                var c = layout.CellToWorld(cell);
                for (int k = 0; k < 24; k++)
                {
                    double angle = k * Math.PI / 12.0;
                    double radius = inner * 0.98;
                    var p = new WorldPoint(c.X + radius * Math.Cos(angle), c.Z + radius * Math.Sin(angle));
                    Assert.AreEqual(cell, layout.WorldToCell(p), $"{cell} açı {k * 15}°");
                }
            }
        }

        [Test]
        public void PointsNearCorners_MapToThatCell_AlsoFarFromOrigin()
        {
            const double size = 1.0;
            var layout = new HexLayout(size);
            var cells = new[] { HexCoord.Origin, new HexCoord(1000, -1000), new HexCoord(-777, 333) };

            foreach (var cell in cells)
            {
                var c = layout.CellToWorld(cell);
                for (int k = 0; k < 6; k++)
                {
                    // Sivri uçlu altıgende köşeler 30° + 60k yönündedir; köşeye %95 yaklaşan nokta hâlâ içeridedir.
                    double angle = (30.0 + 60.0 * k) * Math.PI / 180.0;
                    var p = new WorldPoint(c.X + 0.95 * size * Math.Cos(angle), c.Z + 0.95 * size * Math.Sin(angle));
                    Assert.AreEqual(cell, layout.WorldToCell(p), $"{cell} köşe {k}");
                }
            }
        }

        [Test]
        public void PointExactlyOnEdgeOrCorner_IsStableAndAdjacent()
        {
            var layout = new HexLayout(1.0);
            var a = new HexCoord(-3, 2);
            var pa = layout.CellToWorld(a);
            for (int i = 0; i < 6; i++)
            {
                var b = a.Neighbor((HexDirection)i);
                var pb = layout.CellToWorld(b);
                var mid = new WorldPoint((pa.X + pb.X) / 2.0, (pa.Z + pb.Z) / 2.0);

                var first = layout.WorldToCell(mid);
                Assert.That(first == a || first == b, $"kenar {i}: {first} iki adaydan biri olmalı");
                Assert.AreEqual(first, layout.WorldToCell(mid), $"kenar {i}: her çağrıda aynı sonuç");

                // Köşe: a, b ve bir sonraki komşunun ortak noktası.
                var c = a.Neighbor((HexDirection)((i + 1) % 6));
                var pc = layout.CellToWorld(c);
                var corner = new WorldPoint((pa.X + pb.X + pc.X) / 3.0, (pa.Z + pb.Z + pc.Z) / 3.0);
                var atCorner = layout.WorldToCell(corner);
                Assert.That(atCorner == a || atCorner == b || atCorner == c, $"köşe {i}: {atCorner} üç adaydan biri olmalı");
            }
        }

        [Test]
        public void NonFiniteOrHugePoint_IsRejected()
        {
            var layout = new HexLayout(1.0);
            var bad = new[]
            {
                new WorldPoint(double.NaN, 0), new WorldPoint(0, double.NaN),
                new WorldPoint(double.PositiveInfinity, 0), new WorldPoint(0, double.NegativeInfinity),
                new WorldPoint(1e15, 0), new WorldPoint(0, -1e15),
            };
            foreach (var p in bad)
            {
                Assert.IsFalse(layout.TryWorldToCell(p, out _), p.ToString());
                Assert.Throws<ArgumentException>(() => layout.WorldToCell(p), p.ToString());
            }
            Assert.IsTrue(layout.TryWorldToCell(new WorldPoint(0.1, -0.1), out var cell));
            Assert.AreEqual(HexCoord.Origin, cell);
        }

        [Test]
        public void DefaultLayout_IsRejected()
        {
            var layout = default(HexLayout);
            Assert.Throws<InvalidOperationException>(() => layout.CellToWorld(HexCoord.Origin));
            Assert.Throws<InvalidOperationException>(() => layout.WorldToCell(new WorldPoint(0, 0)));
            Assert.Throws<InvalidOperationException>(() => layout.TryWorldToCell(new WorldPoint(0, 0), out _));
        }

        [Test]
        public void RotateClockwise_MovesIndexAndWraps()
        {
            for (int i = 0; i < 6; i++)
            {
                var d = (HexDirection)i;
                Assert.AreEqual((HexDirection)((i + 1) % 6), HexDirections.RotateClockwise(d, 1), $"kenar {i}");
                Assert.AreEqual(d, HexDirections.RotateClockwise(d, 6), $"kenar {i} altı adım");
                Assert.AreEqual(d, HexDirections.RotateClockwise(HexDirections.RotateClockwise(d, 2), -2), $"kenar {i} ileri geri");
                Assert.AreEqual(HexDirections.Opposite(d), HexDirections.RotateClockwise(d, 3), $"kenar {i} üç adım");
                Assert.AreEqual(d, HexDirections.RotateClockwise(d, -12), $"kenar {i} eksi on iki");
            }
            Assert.AreEqual(HexDirection.East, HexDirections.RotateClockwise(HexDirection.NorthEast, 1), "5 → 0");
        }

        [Test]
        public void PointJustAcrossEdge_MapsToNeighbor()
        {
            var layout = new HexLayout(1.0);
            var a = HexCoord.Origin;
            for (int i = 0; i < 6; i++)
            {
                var b = a.Neighbor((HexDirection)i);
                var pa = layout.CellToWorld(a);
                var pb = layout.CellToWorld(b);
                // Kenar ortası iki merkezin tam ortasıdır; biraz öte komşuya, biraz beri kendine düşer.
                var nearB = new WorldPoint(pa.X + (pb.X - pa.X) * 0.51, pa.Z + (pb.Z - pa.Z) * 0.51);
                var nearA = new WorldPoint(pa.X + (pb.X - pa.X) * 0.49, pa.Z + (pb.Z - pa.Z) * 0.49);
                Assert.AreEqual(b, layout.WorldToCell(nearB), $"kenar {i} ötesi");
                Assert.AreEqual(a, layout.WorldToCell(nearA), $"kenar {i} berisi");
            }
        }

        [Test]
        public void Layout_RejectsNonPositiveSize()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new HexLayout(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HexLayout(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HexLayout(double.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HexLayout(double.PositiveInfinity));
        }

        // H8
        [Test]
        public void Equality_AndDictionaryKeys()
        {
            var a = new HexCoord(3, -4);
            var b = new HexCoord(3, -4);
            var c = new HexCoord(-4, 3);

            Assert.AreEqual(a, b);
            Assert.IsTrue(a == b);
            Assert.IsTrue(a != c);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());

            var map = new Dictionary<HexCoord, string> { [a] = "a", [c] = "c" };
            Assert.AreEqual("a", map[b]);
            Assert.AreNotEqual(new HexCoord(1, 0).GetHashCode(), new HexCoord(0, 397).GetHashCode(),
                "eski hash'in bilinen çakışması kalmamalı");
            Assert.AreEqual(486187739 * 3 - 4, new HexCoord(3, -4).GetHashCode(),
                "hash deterministik olmalı (süreçten sürece aynı)");
            Assert.AreEqual(2, map.Count);

            var set = new HashSet<HexCoord>();
            for (int q = -30; q <= 30; q++)
            {
                for (int r = -30; r <= 30; r++)
                {
                    Assert.IsTrue(set.Add(new HexCoord(q, r)));
                }
            }
            Assert.AreEqual(61 * 61, set.Count);
        }

        [Test]
        public void CubeCoordinate_SumsToZero()
        {
            foreach (var cell in SampleCells())
            {
                Assert.AreEqual(0, cell.Q + cell.R + cell.S, cell.ToString());
            }
        }
    }
}

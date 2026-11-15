using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M0-3 sonsuz harita testleri (QA planı M1–M6).</summary>
    public class HexMapTests
    {
        private static readonly Tile Triangle3 = new Tile(
            EdgeType.Triangle, EdgeType.Triangle, EdgeType.Triangle, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral);

        private static HashSet<HexCoord> BruteForceFrontier(HexMap map)
        {
            var result = new HashSet<HexCoord>();
            foreach (var cell in map.OccupiedCells)
            {
                foreach (var n in cell.Neighbors())
                {
                    if (!map.IsOccupied(n))
                    {
                        result.Add(n);
                    }
                }
            }
            return result;
        }

        // M1
        [Test]
        public void NewMap_HasOnlyStartTileAtOrigin()
        {
            var map = new HexMap();
            Assert.AreEqual(1, map.Count);
            Assert.IsTrue(map.IsOccupied(HexCoord.Origin));
            Assert.IsTrue(map.TryGetTile(HexCoord.Origin, out var tile));
            Assert.AreEqual(Tile.Uniform(EdgeType.Neutral), tile);
            Assert.AreEqual(HexMap.StartTile, tile);
            Assert.IsTrue(HexMap.IsStartCell(HexCoord.Origin));
        }

        [Test]
        public void NewMap_FrontierIsSixNeighborsOfOrigin()
        {
            var map = new HexMap();
            CollectionAssert.AreEquivalent(HexCoord.Origin.Neighbors(), map.FrontierCells);
        }

        // M2
        [Test]
        public void PlacingOnOccupiedCell_IsRejected_AndMapUnchanged()
        {
            var map = new HexMap();
            var frontierBefore = map.GetFrontierSorted();
            Assert.AreEqual(PlacementResult.Occupied, map.TryPlace(HexCoord.Origin, Triangle3));
            Assert.IsTrue(map.TryGetTile(HexCoord.Origin, out var tile));
            Assert.AreEqual(HexMap.StartTile, tile, "başlangıç karosu değişmemeli");
            Assert.AreEqual(1, map.Count);
            CollectionAssert.AreEqual(frontierBefore, map.GetFrontierSorted(), "sınır değişmemeli");

            var east = new HexCoord(1, 0);
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(east, Triangle3));
            var frontierAfterEast = map.GetFrontierSorted();
            Assert.AreEqual(PlacementResult.Occupied, map.TryPlace(east, Tile.Uniform(EdgeType.Cross)));
            CollectionAssert.AreEqual(frontierAfterEast, map.GetFrontierSorted(), "sınır değişmemeli");
            Assert.IsTrue(map.TryGetTile(east, out var eastTile));
            Assert.AreEqual(Triangle3, eastTile);
            Assert.AreEqual(2, map.Count);
        }

        // M3
        [Test]
        public void PlacingWithoutOccupiedNeighbor_IsRejected_AndMapUnchanged()
        {
            var map = new HexMap();
            var frontierBefore = map.FrontierCells.ToArray();
            foreach (var cell in new[] { new HexCoord(2, 0), new HexCoord(5, 5), new HexCoord(-3, 1), new HexCoord(0, -2) })
            {
                Assert.AreEqual(PlacementResult.NoNeighbor, map.CheckPlacement(cell, Triangle3), cell.ToString());
                Assert.AreEqual(PlacementResult.NoNeighbor, map.TryPlace(cell, Triangle3), cell.ToString());
                Assert.IsFalse(map.IsOccupied(cell));
            }
            Assert.AreEqual(1, map.Count);
            CollectionAssert.AreEquivalent(frontierBefore, map.FrontierCells);
        }

        // M4
        [Test]
        public void AnyTrackFreeTileInAnyRotation_IsAcceptedNextToOccupiedCell()
        {
            // Hat taşımayan karolar için kenar uyumsuzluğu yerleştirmeyi engellemez. Hatlı karolar EdgeRuleTests'te.
            var tiles = new[]
            {
                Triangle3,
                Tile.Uniform(EdgeType.Bolt),
                new Tile(EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt, EdgeType.Neutral),
            };

            foreach (var tile in tiles)
            {
                for (int rotation = 0; rotation < 6; rotation++)
                {
                    for (int side = 0; side < 6; side++)
                    {
                        var map = new HexMap();
                        var cell = HexCoord.Origin.Neighbor((HexDirection)side);
                        var rotated = tile.RotatedClockwise(rotation);
                        Assert.AreEqual(PlacementResult.Ok, map.TryPlace(cell, rotated), $"{tile} dönüş {rotation} kenar {side}");
                        Assert.IsTrue(map.TryGetTile(cell, out var placed));
                        Assert.AreEqual(rotated, placed, "karo dönüşüyle birlikte saklanmalı");
                    }
                }
            }
        }

        // M6
        [Test]
        public void Frontier_UpdatesIncrementally_AndMatchesBruteForce()
        {
            var map = new HexMap();
            var random = new Random(12345);

            for (int step = 0; step < 300; step++)
            {
                var frontier = map.FrontierCells.OrderBy(c => c.Q).ThenBy(c => c.R).ToArray();
                var cell = frontier[random.Next(frontier.Length)];
                Assert.AreEqual(PlacementResult.Ok, map.TryPlace(cell, Triangle3), $"adım {step}");

                Assert.IsFalse(map.FrontierCells.Contains(cell), "yerleşen hücre sınırdan çıkmalı");
                if (step % 25 == 0)
                {
                    CollectionAssert.AreEquivalent(BruteForceFrontier(map), map.FrontierCells, $"adım {step}");
                }
            }

            Assert.AreEqual(301, map.Count);
            CollectionAssert.AreEquivalent(BruteForceFrontier(map), map.FrontierCells);
            foreach (var cell in map.FrontierCells)
            {
                Assert.IsFalse(map.IsOccupied(cell));
                Assert.IsTrue(map.HasOccupiedNeighbor(cell));
                Assert.AreEqual(PlacementResult.Ok, map.CheckPlacement(cell, Triangle3));
            }
        }

        // Konsey kararı (Parça 3): boş hücre varsayılan karo değildir.
        [Test]
        public void EmptyCell_IsNotATile()
        {
            var map = new HexMap();
            var empty = new HexCoord(1, 0);
            Assert.IsFalse(map.IsOccupied(empty));
            Assert.IsFalse(map.TryGetTile(empty, out _));
            Assert.IsFalse(map.OccupiedCells.Contains(empty));
        }

        [Test]
        public void NeutralTileElsewhere_IsNotStartTile()
        {
            var map = new HexMap();
            var cell = new HexCoord(0, 1);
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(cell, Tile.Uniform(EdgeType.Neutral)));
            Assert.IsFalse(HexMap.IsStartCell(cell), "başlangıç karosu koordinatından tanınır, kenarlarından değil");
            Assert.IsTrue(HexMap.IsStartCell(HexCoord.Origin));
        }

        // M5
        [Test]
        public void LongChains_ReachNegativeAndLargeCoordinates()
        {
            var map = new HexMap();
            var directions = new[] { HexDirection.West, HexDirection.NorthEast, HexDirection.SouthEast };
            var ends = new List<HexCoord>();

            foreach (var d in directions)
            {
                var cell = HexCoord.Origin;
                for (int i = 0; i < 1500; i++)
                {
                    cell = cell.Neighbor(d);
                    Assert.AreEqual(PlacementResult.Ok, map.TryPlace(cell, Triangle3), $"{d} adım {i}");
                }
                ends.Add(cell);
            }

            Assert.AreEqual(1 + 3 * 1500, map.Count);
            Assert.AreEqual(new HexCoord(-1500, 0), ends[0]);
            Assert.AreEqual(new HexCoord(1500, -1500), ends[1]);
            Assert.AreEqual(new HexCoord(0, 1500), ends[2]);
            foreach (var end in ends)
            {
                Assert.IsTrue(map.IsOccupied(end));
                Assert.AreEqual(PlacementResult.Occupied, map.CheckPlacement(end, Triangle3));
            }

            Assert.AreEqual(PlacementResult.NoNeighbor, map.CheckPlacement(new HexCoord(-1502, 0), Triangle3));
            Assert.AreEqual(PlacementResult.NoNeighbor, map.CheckPlacement(new HexCoord(1_000_000, -1_000_000), Triangle3));
            Assert.AreEqual(PlacementResult.Ok, map.CheckPlacement(new HexCoord(-1501, 0), Triangle3));
        }

        [Test]
        public void Count_IncreasesOnlyOnSuccessfulPlacement()
        {
            var map = new HexMap();
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(new HexCoord(1, 0), Triangle3));
            Assert.AreEqual(PlacementResult.Occupied, map.TryPlace(new HexCoord(1, 0), Triangle3));
            Assert.AreEqual(PlacementResult.NoNeighbor, map.TryPlace(new HexCoord(10, 10), Triangle3));
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(new HexCoord(2, 0), Triangle3));
            Assert.AreEqual(3, map.Count);
        }

        [Test]
        public void Frontier_IsReadOnly_AndSortedCopyIsStable()
        {
            var map = new HexMap();
            Assert.IsNotInstanceOf<HashSet<HexCoord>>(map.FrontierCells, "sınır kümesi türe dönüştürülüp değiştirilememeli");
            Assert.IsNotInstanceOf<ICollection<HexCoord>>(map.FrontierCells);

            map.TryPlace(new HexCoord(0, 1), Triangle3);
            map.TryPlace(new HexCoord(-1, 1), Triangle3);

            var sorted = map.GetFrontierSorted();
            CollectionAssert.AreEquivalent(map.FrontierCells, sorted);
            for (int i = 1; i < sorted.Length; i++)
            {
                var a = sorted[i - 1];
                var b = sorted[i];
                Assert.IsTrue(a.Q < b.Q || (a.Q == b.Q && a.R < b.R), $"{a} < {b}");
            }

            // Kopya, haritaya yerleştirme yapılırken güvenle dolaşılabilir.
            foreach (var cell in map.GetFrontierSorted())
            {
                if (map.IsFrontier(cell))
                {
                    map.TryPlace(cell, Triangle3);
                }
            }
            CollectionAssert.AreEquivalent(BruteForceFrontier(map), map.FrontierCells);
            foreach (var cell in map.FrontierCells)
            {
                Assert.IsTrue(map.IsFrontier(cell));
            }
            Assert.IsFalse(map.IsFrontier(HexCoord.Origin), "dolu hücre sınır değildir");
        }
    }
}

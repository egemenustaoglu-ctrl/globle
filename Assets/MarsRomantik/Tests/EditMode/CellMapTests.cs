using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;
using static MarsRomantik.Tests.EditMode.TestKit;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M0-3 sonsuz harita testleri (QA planı M1–M6), Kahire ızgarasında.</summary>
    public class CellMapTests
    {
        private static readonly Tile Triangle3 = T("TTTNN");

        private static HashSet<CellCoord> BruteForceFrontier(CellMap map)
        {
            var result = new HashSet<CellCoord>();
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
            var map = new CellMap();
            Assert.AreEqual(1, map.Count);
            Assert.IsTrue(map.IsOccupied(CellCoord.Origin));
            Assert.IsTrue(map.TryGetTile(CellCoord.Origin, out var tile));
            Assert.AreEqual(Tile.Uniform(EdgeType.Neutral), tile);
            Assert.AreEqual(CellMap.StartTile, tile);
            Assert.IsTrue(CellMap.IsStartCell(CellCoord.Origin));
        }

        [Test]
        public void NewMap_FrontierIsFiveNeighborsOfOrigin()
        {
            var map = new CellMap();
            CollectionAssert.AreEquivalent(CellCoord.Origin.Neighbors(), map.FrontierCells);
            Assert.AreEqual(5, map.FrontierCells.Count());
        }

        // M2
        [Test]
        public void PlacingOnOccupiedCell_IsRejected_AndMapUnchanged()
        {
            var map = new CellMap();
            var frontierBefore = map.GetFrontierSorted();
            Assert.AreEqual(PlacementResult.Occupied, map.TryPlace(CellCoord.Origin, Triangle3));
            Assert.IsTrue(map.TryGetTile(CellCoord.Origin, out var tile));
            Assert.AreEqual(CellMap.StartTile, tile, "başlangıç karosu değişmemeli");
            Assert.AreEqual(1, map.Count);
            CollectionAssert.AreEqual(frontierBefore, map.GetFrontierSorted(), "sınır değişmemeli");

            var next = At(4);
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(next, Triangle3));
            var frontierAfter = map.GetFrontierSorted();
            Assert.AreEqual(PlacementResult.Occupied, map.TryPlace(next, Tile.Uniform(EdgeType.Cross)));
            CollectionAssert.AreEqual(frontierAfter, map.GetFrontierSorted(), "sınır değişmemeli");
            Assert.IsTrue(map.TryGetTile(next, out var nextTile));
            Assert.AreEqual(Triangle3, nextTile);
            Assert.AreEqual(2, map.Count);
        }

        // M3
        [Test]
        public void PlacingWithoutOccupiedNeighbor_IsRejected_AndMapUnchanged()
        {
            var map = new CellMap();
            var frontierBefore = map.FrontierCells.ToArray();
            foreach (var cell in new[] { At(4, 1), new CellCoord(5, 5, 1), new CellCoord(-3, 1, 2), At(4, 1, 1) })
            {
                Assert.IsFalse(CellCoord.Origin.Neighbors().Contains(cell), cell + " başlangıca komşu olmamalı");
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
            var tiles = new[] { Triangle3, Tile.Uniform(EdgeType.Bolt), T("CTSXB") };
            foreach (var tile in tiles)
            {
                for (int rotation = 0; rotation < 5; rotation++)
                {
                    for (int side = 0; side < 5; side++)
                    {
                        var map = new CellMap();
                        var cell = CellCoord.Origin.Neighbor((CellEdge)side);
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
            var map = new CellMap();
            var random = new Random(12345);

            for (int step = 0; step < 300; step++)
            {
                var frontier = map.GetFrontierSorted();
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
            var map = new CellMap();
            var empty = At(4);
            Assert.IsFalse(map.IsOccupied(empty));
            Assert.IsFalse(map.TryGetTile(empty, out _));
            Assert.IsFalse(map.OccupiedCells.Contains(empty));
        }

        [Test]
        public void NeutralTileElsewhere_IsNotStartTile()
        {
            var map = new CellMap();
            var cell = At(1);
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(cell, Tile.Uniform(EdgeType.Neutral)));
            Assert.IsFalse(CellMap.IsStartCell(cell), "başlangıç karosu koordinatından tanınır, kenarlarından değil");
            Assert.IsTrue(CellMap.IsStartCell(CellCoord.Origin));
        }

        // M5
        [Test]
        public void LongChains_ReachNegativeAndLargeCoordinates()
        {
            // Kahire'de "düz" yön yok: zincir her adımda dünyada en çok ilerleyen komşuya gider.
            var map = new CellMap();
            var layout = new CellLayout(1.0);
            var directions = new[] { (1.0, 0.0), (-1.0, 0.0), (0.0, 1.0) };
            var ends = new List<CellCoord>();
            foreach (var (dx, dz) in directions)
            {
                var cell = CellCoord.Origin;
                for (int i = 0; i < 1500; i++)
                {
                    cell = cell.Neighbors().Where(n => !map.IsOccupied(n)).OrderByDescending(n =>
                    {
                        WorldPoint p = layout.CellToWorld(n);
                        return p.X * dx + p.Z * dz;
                    }).First();
                    Assert.AreEqual(PlacementResult.Ok, map.TryPlace(cell, Triangle3), $"({dx}, {dz}) adım {i}");
                }
                ends.Add(cell);
            }

            Assert.AreEqual(1 + 3 * 1500, map.Count);
            Assert.Greater(layout.CellToWorld(ends[0]).X, 1000.0);
            Assert.Less(layout.CellToWorld(ends[1]).X, -1000.0);
            Assert.Greater(layout.CellToWorld(ends[2]).Z, 1000.0);
            foreach (var end in ends)
            {
                Assert.IsTrue(map.IsOccupied(end));
                Assert.AreEqual(PlacementResult.Occupied, map.CheckPlacement(end, Triangle3));
                Assert.IsTrue(end.Neighbors().Any(n => map.CheckPlacement(n, Triangle3) == PlacementResult.Ok));
            }
            Assert.AreEqual(PlacementResult.NoNeighbor, map.CheckPlacement(new CellCoord(1_000_000, -1_000_000, 2), Triangle3));
        }

        [Test]
        public void Count_IncreasesOnlyOnSuccessfulPlacement()
        {
            var map = new CellMap();
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(At(4), Triangle3));
            Assert.AreEqual(PlacementResult.Occupied, map.TryPlace(At(4), Triangle3));
            Assert.AreEqual(PlacementResult.NoNeighbor, map.TryPlace(new CellCoord(10, 10, 0), Triangle3));
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(At(4, 1), Triangle3));
            Assert.AreEqual(3, map.Count);
        }

        [Test]
        public void Frontier_IsReadOnly_AndSortedCopyIsStable()
        {
            var map = new CellMap();
            Assert.IsNotInstanceOf<HashSet<CellCoord>>(map.FrontierCells, "sınır kümesi türe dönüştürülüp değiştirilememeli");
            Assert.IsNotInstanceOf<ICollection<CellCoord>>(map.FrontierCells);

            map.TryPlace(At(1), Triangle3);
            map.TryPlace(At(1, 0), Triangle3);

            var sorted = map.GetFrontierSorted();
            CollectionAssert.AreEquivalent(map.FrontierCells, sorted);
            for (int i = 1; i < sorted.Length; i++)
            {
                Assert.Less(sorted[i - 1].CompareTo(sorted[i]), 0, $"{sorted[i - 1]} < {sorted[i]}");
            }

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
            Assert.IsFalse(map.IsFrontier(CellCoord.Origin), "dolu hücre sınır değildir");
        }
    }
}

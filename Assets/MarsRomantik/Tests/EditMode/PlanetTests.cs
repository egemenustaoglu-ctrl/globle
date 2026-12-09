using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;
using static MarsRomantik.Tests.EditMode.TestKit;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Gezegen (Ege'nin kararı, 2026-11-19): Kahire beşgenleriyle kaplı küre, hücre, komşuluk, konum, seçim, delik
    /// kuralı ve gezegen dolunca oyun sonu.
    /// </summary>
    public class PlanetTests
    {
        private static readonly int[] AllSizes = { 1, 2, 3, 4 };

        private static IEnumerable<CellCoord> Cells(int size)
        {
            for (int i = 0; i < Planet.CellCountFor(size); i++)
            {
                yield return new CellCoord(size, i);
            }
        }

        // ---------- Topoloji ----------

        [Test]
        public void CellCount_Is24NSquared()
        {
            foreach (int n in AllSizes)
            {
                int expected = n == Planet.SmallSize ? 48 : 24 * n * n; // küçük gezegen eşkenar dörtgen onikiyüzlüden
                Assert.AreEqual(expected, Planet.Get(n).CellCount);
                Assert.AreEqual(expected, Planet.CellCountFor(n));
            }
            Assert.AreSame(Planet.Get(2), Planet.Get(2), "Önbellek");
            Assert.Throws<ArgumentOutOfRangeException>(() => Planet.Get(0));
        }

        [Test]
        public void PlanetShape_SmallPlanetsAreRound_BigOnesSlightlyBoxy()
        {
            Assert.AreEqual(2.0, Planet.Get(1).Roundness, "Globle 1 küre (48 hücre)");
            Assert.AreEqual(2.0, Planet.Get(2).Roundness);
            Assert.Greater(Planet.Get(3).Roundness, 2.0);
            Assert.Greater(Planet.Get(4).Roundness, Planet.Get(3).Roundness, "Büyük gezegen daha köşeli");
            Assert.AreEqual(1.0, Planet.Get(2).MaxRadius, 1e-9, "Kürede köşeler birim uzaklıkta");
            Assert.Greater(Planet.Get(4).MaxRadius, 1.0, "Köşeli gezegenin köşeleri dışarı taşar");
            var layout = new CellLayout(Planet.Get(4), 1.0);
            Assert.Greater(layout.Extent, layout.Radius);
        }

        [Test]
        public void Neighbors_AreFiveDistinct_Symmetric_AndFollowTheOppositeTable()
        {
            foreach (int n in AllSizes)
            {
                foreach (CellCoord cell in Cells(n))
                {
                    CellCoord[] neighbors = cell.Neighbors();
                    Assert.AreEqual(5, neighbors.Distinct().Count(), cell + " komşuları farklı olmalı");
                    Assert.IsFalse(neighbors.Contains(cell));
                    for (int e = 0; e < CellEdges.Count; e++)
                    {
                        var edge = (CellEdge)e;
                        Assert.AreEqual(cell, neighbors[e].Neighbor(CellEdges.Opposite(edge)), $"{cell} kenar {e}");
                    }
                }
            }
        }

        [Test]
        public void Planet_IsAClosedSphere_WithCairoVertexDegrees()
        {
            foreach (int n in AllSizes)
            {
                Planet planet = Planet.Get(n);
                var degree = new Dictionary<int, int>();
                for (int i = 0; i < planet.CellCount; i++)
                {
                    for (int c = 0; c < 5; c++)
                    {
                        degree.TryGetValue(planet.CornerId(i, c), out int d);
                        degree[planet.CornerId(i, c)] = d + 1;
                    }
                }
                int faces = planet.CellCount, edges = faces * 5 / 2, vertices = degree.Count;
                Assert.AreEqual(2, vertices - edges + faces, "Euler: küre");
                if (n == Planet.SmallSize)
                {
                    // Eşkenar dörtgen onikiyüzlü: 48 kenar noktası ve 8 üç yüzlü köşe 3; 6 dört yüzlü köşe ve 12 yüz merkezi 4 hücrede buluşur.
                    Assert.AreEqual(56, degree.Values.Count(d => d == 3), $"N={n}");
                    Assert.AreEqual(18, degree.Values.Count(d => d == 4), $"N={n}");
                    continue;
                }
                // Kenar üstü noktalar ve küpün 8 köşesi 3, ızgara köşeleri ve yüz merkezleri 4 hücrede buluşur.
                Assert.AreEqual(24 * n * n + 8, degree.Values.Count(d => d == 3), $"N={n}");
                Assert.AreEqual(12 * n * n - 6, degree.Values.Count(d => d == 4), $"N={n}");
            }
        }

        [Test]
        public void StartCell_IsAwayFromCubeCorners()
        {
            foreach (int n in new[] { 2, 3, 4 })
            {
                Planet planet = Planet.Get(n);
                for (int c = 0; c < 5; c++)
                {
                    int id = planet.CornerId(0, c);
                    int sharing = 0;
                    for (int i = 0; i < planet.CellCount; i++)
                    {
                        for (int k = 0; k < 5; k++)
                        {
                            sharing += planet.CornerId(i, k) == id ? 1 : 0;
                        }
                    }
                    // Köşe 2 ve 4 (90°) dört hücrede buluşmalı; küp köşesinde üç olurdu.
                    if (c == 2 || c == 4)
                    {
                        Assert.AreEqual(4, sharing, $"N={n} köşe {c}");
                    }
                }
            }
        }

        [Test]
        public void Cell_Equality_Hash_Order_AndValidation()
        {
            Assert.AreEqual(new CellCoord(2, 5), new CellCoord(2, 5));
            Assert.AreNotEqual(new CellCoord(2, 5), new CellCoord(3, 5), "Gezegen boyu kimliğin parçası");
            Assert.AreEqual(new CellCoord(2, 0), CellCoord.Origin);
            Assert.AreEqual(96, Cells(2).Select(c => c.GetHashCode()).Distinct().Count());
            Assert.Less(new CellCoord(2, 95).CompareTo(new CellCoord(3, 0)), 0, "Önce boy");
            Assert.Less(new CellCoord(2, 4).CompareTo(new CellCoord(2, 5)), 0, "Sonra indeks");
            Assert.Throws<ArgumentOutOfRangeException>(() => new CellCoord(2, 96));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CellCoord(2, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CellCoord(0, 0));
            Assert.AreEqual("#7", new CellCoord(2, 7).ToString());
        }

        // ---------- Konum ----------

        [Test]
        public void Layout_CellsHaveTheOldTileArea_AndSitOnTheSphere()
        {
            foreach (int n in new[] { 2, 3, 4 })
            {
                var layout = new CellLayout(Planet.Get(n), 1.0);
                double total = 0;
                foreach (CellCoord cell in Cells(n))
                {
                    double area = 0;
                    for (int c = 0; c < 5; c++)
                    {
                        var a = layout.LocalCorner(cell, c);
                        var b = layout.LocalCorner(cell, (c + 1) % 5);
                        area += a.x * b.z - b.x * a.z;
                        Vec3 corner = layout.Corner(cell, c);
                        Assert.AreEqual(0.0, (layout.SurfacePoint(corner) - corner).Length, 1e-9, "Köşe gezegenin yüzeyinde");
                    }
                    Assert.Less(area, 0.0, $"{cell}: köşeler saat yönünde (yerel XZ)");
                    total += -area / 2;
                }
                double hexArea = 3 * Math.Sqrt(3) / 2;
                Assert.AreEqual(hexArea, total / Planet.CellCountFor(n), hexArea * 0.08, $"N={n} ortalama alan");
            }
        }

        [Test]
        public void Layout_LocalFrame_IsOrthonormal_AndBaseFacesSouth()
        {
            var layout = new CellLayout(Planet.Get(3), 1.0);
            foreach (CellCoord cell in Cells(3))
            {
                Vec3 n = layout.Normal(cell), f = layout.Forward(cell), r = layout.Right(cell);
                Assert.AreEqual(1.0, n.Length, 1e-9);
                Assert.AreEqual(1.0, f.Length, 1e-9);
                Assert.AreEqual(0.0, Vec3.Dot(n, f), 1e-9);
                Assert.AreEqual(0.0, Vec3.Dot(n, r), 1e-9);
                var b0 = layout.LocalCorner(cell, 0);
                var b1 = layout.LocalCorner(cell, 1);
                Assert.Less((b0.z + b1.z) / 2, 0.0, "Taban hücrenin güneyinde");
            }
        }

        [Test]
        public void RayFromOutside_HitsTheCellUnderIt()
        {
            foreach (int n in new[] { 2, 4 })
            {
                var layout = new CellLayout(Planet.Get(n), 1.0);
                foreach (CellCoord cell in Cells(n))
                {
                    Vec3 origin = layout.CellToWorld(cell).Normalized * (layout.Extent * 4);
                    Assert.IsTrue(layout.TryRayToCell(origin, origin * -1.0, out CellCoord hit, out Vec3 point));
                    Assert.AreEqual(cell, hit);
                    Assert.AreEqual(0.0, (layout.SurfacePoint(point) - point).Length, layout.Radius * 0.08, "Nokta yüzeyde (hücre düzlemi)");
                }
                Assert.IsFalse(layout.TryRayPlanet(new Vec3(0, layout.Extent * 1.1, -50), new Vec3(0, 0, 1), out _), "Iskalayan ışın");
                Assert.IsFalse(layout.TryRayPlanet(new Vec3(0, 0, -50), new Vec3(0, 0, -1), out _), "Arkada kalan gezegen");
            }
        }

        [Test]
        public void WorldToCell_FindsTheCellContainingThePoint()
        {
            var layout = new CellLayout(Planet.Get(2), 1.0);
            foreach (CellCoord cell in Cells(2))
            {
                for (int c = 0; c < 5; c++)
                {
                    // Merkezle köşe arasında, hücrenin içinde.
                    Vec3 point = layout.CellToWorld(cell) + (layout.Corner(cell, c) - layout.CellToWorld(cell)) * 0.8;
                    Assert.IsTrue(layout.TryWorldToCell(point, out CellCoord found));
                    Assert.AreEqual(cell, found, $"{cell} köşe {c}");
                    Assert.LessOrEqual(layout.OutsideDistance(cell, point), 0.0);
                }
            }
            Assert.IsFalse(layout.TryWorldToCell(new Vec3(0, 0, 0), out _), "Merkez");
            Assert.IsFalse(layout.TryWorldToCell(new Vec3(double.NaN, 0, 1), out _));
        }

        [Test]
        public void FrontierPicker_SnapsToTheNearestFrontierCell()
        {
            var map = new CellMap();
            var layout = new CellLayout(map.Planet, 1.0);
            // Başlangıç karosunun üstü: sınır hücresi değil, en yakın sınır hücresine yapışılır.
            Assert.IsTrue(FrontierPicker.TryNearest(map, layout, layout.CellToWorld(map.StartCell), 2.5, out CellCoord picked));
            Assert.IsTrue(map.IsFrontier(picked));
            CellCoord frontier = map.GetFrontierSorted()[0];
            Assert.IsTrue(FrontierPicker.TryNearest(map, layout, layout.CellToWorld(frontier), 1.25, out picked));
            Assert.AreEqual(frontier, picked);
            Assert.IsFalse(FrontierPicker.TryNearest(map, layout, layout.CellToWorld(map.StartCell) * -1.0, 1.25, out _),
                "Gezegenin öbür yüzü haritadan uzak");
        }

        // ---------- Harita, delik kuralı, oyun sonu ----------

        [Test]
        public void Map_FillsTheWholePlanet()
        {
            var map = new CellMap(Planet.Get(1));
            Assert.AreEqual(48, map.Planet.CellCount);
            while (map.FrontierCells.Count > 0)
            {
                Assert.AreEqual(PlacementResult.Ok, map.TryPlace(map.GetFrontierSorted()[0], Tile.Uniform(EdgeType.Circle)));
            }
            Assert.IsTrue(map.IsFull);
            Assert.AreEqual(0, map.EmptyCount);
        }

        [Test]
        public void HoleRule_TrackIsFreeOnlyWhenAllFiveNeighborsAreFilled()
        {
            var map = new CellMap(Planet.Get(Planet.DefaultSize), 5);
            CellCoord hole = At(0);
            Tile track = T(Only('H', 0));
            // Tek dolu komşu (başlangıç): hat Nötr kenara bakıyor, konamaz.
            Assert.AreEqual(PlacementResult.TrackMismatch, map.CheckPlacement(hole, track));
            for (int e = 1; e < 5; e++)
            {
                CellCoord around = hole.Neighbor((CellEdge)e);
                FillTowards(map, around);
            }
            Assert.IsTrue(map.IsHole(hole));
            Assert.AreEqual(PlacementResult.Ok, map.CheckPlacement(hole, track), "Delikte hat kuralı aranmaz");
            Assert.AreEqual(EdgeFit.Mismatch, map.GetEdgeFits(hole, track)[0]);
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(hole, track));
            Assert.IsTrue(map.Tracks.TryGetLine(hole, out TrackLine line));
            Assert.AreEqual(0, line.OpenEnds, "Dolu karoya bakan hat ucu açık değildir");
        }

        [Test]
        public void HoleRule_ThresholdIsConfigurable()
        {
            var map = new CellMap(Planet.Get(2), 1);
            CellCoord cell = At(0);
            Assert.AreEqual(1, map.HoleNeighbors);
            Assert.IsTrue(map.IsHole(cell), "Eşik 1: tek dolu komşu yeter");
            Assert.AreEqual(PlacementResult.Ok, map.CheckPlacement(cell, T(Only('H', 0))));
            Assert.IsFalse(new CellMap(Planet.Get(2), 6).IsHole(cell), "Eşik 6: hiç delik yok");
            Assert.Throws<ArgumentOutOfRangeException>(() => new CellMap(Planet.Get(2), 0));
            Assert.AreEqual(GameConfig.Default.HoleNeighbors, PlacementSession.ForGame(GameConfig.Default, 1).Map.HoleNeighbors);
        }

        // Hücreyi, haritaya bağlanana dek başlangıçtan yol açarak doldurur (Nötr karolar).
        private static void FillTowards(CellMap map, CellCoord target)
        {
            for (int guard = 0; guard < 200 && !map.IsOccupied(target); guard++)
            {
                if (map.IsFrontier(target))
                {
                    Assert.AreEqual(PlacementResult.Ok, map.TryPlace(target, Tile.Uniform(EdgeType.Neutral)));
                    return;
                }
                var layout = new CellLayout(map.Planet, 1.0);
                CellCoord best = map.GetFrontierSorted()
                    .Where(c => c != At(0))
                    .OrderBy(c => (layout.CellToWorld(c) - layout.CellToWorld(target)).Length)
                    .First();
                Assert.AreEqual(PlacementResult.Ok, map.TryPlace(best, Tile.Uniform(EdgeType.Neutral)));
            }
            Assert.IsTrue(map.IsOccupied(target));
        }

        [Test]
        public void FullPlanet_EndsTheGame_WithTheBonus()
        {
            var session = new PlacementSession(new FixedTileSource(Tile.Uniform(EdgeType.Circle)), planet: Planet.Get(1));
            int ended = -1;
            session.GameEnded += score => ended = score;
            PlayFirstLegal(session, 100);
            Assert.IsTrue(session.Map.IsFull);
            Assert.IsTrue(session.IsOver);
            Assert.IsFalse(session.HasHand);
            Assert.IsFalse(session.CanUndo, "Gezegeni dolduran hamle geri alınamaz");
            Assert.AreEqual(47, session.PlacedCount);
            // Yalnızca Daire: diğer üç ihtiyaç 0, skor 0; bonus çarpanı yine de uygulanır.
            Assert.AreEqual(session.BaseScore * 150 / 100, session.Score);
            Assert.AreEqual(session.Score, ended);
            Assert.AreEqual(150, ScoreRules.WithPlanetBonus(100, session.Map, 150));
            Assert.AreEqual(100, ScoreRules.WithPlanetBonus(100, new CellMap(), 150), "Dolu değilse bonus yok");
        }

        [Test]
        public void Config_PlanetSizeAndDeck()
        {
            Assert.AreEqual(22, GameConfig.RulesVersion);
            Assert.AreEqual(50, GameConfig.DefaultDeckFor(2), "96 hücre: 95 boş hücrenin %53'ü");
            Assert.AreEqual(48, MarsRomantik.Game.Play.LevelProgress.ConfigFor(GameConfig.Default, 1).StartingDeckSize);
            Assert.AreEqual(50, MarsRomantik.Game.Play.LevelProgress.ConfigFor(GameConfig.Default, 2).StartingDeckSize);
            Assert.AreEqual(94, MarsRomantik.Game.Play.LevelProgress.ConfigFor(GameConfig.Default, 3).StartingDeckSize);
            Assert.AreEqual(165, MarsRomantik.Game.Play.LevelProgress.ConfigFor(GameConfig.Default, 4).StartingDeckSize, "Globle 4 en zor");
            Assert.AreEqual(114, GameConfig.DefaultDeckFor(3)); // 215 × %53 (Globle 3 kendi destesini kullanır)
            Assert.AreEqual(203, GameConfig.DefaultDeckFor(4)); // 383 × %53
            Assert.AreEqual(4, GameConfig.Default.HoleNeighbors);
            Assert.AreEqual(0, GameConfig.Default.FlagPercent, "Gezegende bayrak görevi yok");
            Assert.AreEqual(Planet.DefaultSize, GameConfig.Default.PlanetSize);
            Assert.AreEqual(GameConfig.DefaultPlanetBonusPercent, GameConfig.Default.PlanetBonusPercent);
            GameConfig big = GameConfig.Default.WithPlanet(4);
            Assert.AreEqual(4, big.PlanetSize);
            Assert.AreEqual(GameConfig.DefaultDeck384, big.StartingDeckSize);
            Assert.AreEqual(77, GameConfig.Default.WithPlanet(3, 77).StartingDeckSize);
            Assert.Less(GameConfig.DefaultDeckFor(2), GameConfig.DefaultDeckFor(3));
            Assert.Less(GameConfig.DefaultDeckFor(3), GameConfig.DefaultDeckFor(4));
            PlacementSession session = PlacementSession.ForGame(big, 5);
            Assert.AreEqual(384, session.Map.Planet.CellCount);
            Assert.Throws<ArgumentOutOfRangeException>(() => GameConfig.Default.WithPlanet(9));
        }
    }
}

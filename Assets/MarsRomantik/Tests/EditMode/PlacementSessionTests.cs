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
    /// <summary>M0-5 çekirdek testleri: tohumlu üreteç, karo kaynağı, yerleştirme oturumu, hücre seçimi.</summary>
    public class PlacementSessionTests
    {
        private static readonly Tile Mixed = new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Cross, EdgeType.Neutral, EdgeType.Triangle);

        // ---------- SeededRandom ----------

        [Test]
        public void SeededRandom_SameSeed_GivesSameSequence()
        {
            var a = new SeededRandom(42);
            var b = new SeededRandom(42);
            for (int i = 0; i < 200; i++)
            {
                Assert.AreEqual(a.NextUInt(), b.NextUInt());
            }
        }

        [Test]
        public void SeededRandom_DifferentSeeds_GiveDifferentSequences()
        {
            var a = new SeededRandom(1);
            var b = new SeededRandom(2);
            int same = 0;
            for (int i = 0; i < 100; i++)
            {
                if (a.NextUInt() == b.NextUInt())
                {
                    same++;
                }
            }
            Assert.Less(same, 5);
        }

        [Test]
        public void SeededRandom_ZeroSeed_StillProducesValues()
        {
            var random = new SeededRandom(0);
            var seen = new HashSet<uint>();
            for (int i = 0; i < 50; i++)
            {
                seen.Add(random.NextUInt());
            }
            Assert.Greater(seen.Count, 40, "Sıfır tohumu üreteci kilitlememeli.");
        }

        [Test]
        public void SeededRandom_NextInt_StaysInRange_AndCoversIt()
        {
            var random = new SeededRandom(7);
            var seen = new HashSet<int>();
            for (int i = 0; i < 2000; i++)
            {
                int value = random.NextInt(6);
                Assert.That(value, Is.InRange(0, 5));
                seen.Add(value);
            }
            Assert.AreEqual(6, seen.Count);
            Assert.Throws<ArgumentOutOfRangeException>(() => random.NextInt(0));
        }

        [Test]
        public void SeededRandom_KnownSeed_HasFixedFirstValue()
        {
            // Platformdan bağımsızlık: xorshift32 elle hesaplanabilir. Tohum 1, sekiz ısınma adımı.
            uint x = 1u;
            for (int i = 0; i < 9; i++)
            {
                x ^= x << 13;
                x ^= x >> 17;
                x ^= x << 5;
            }
            Assert.AreEqual(x, new SeededRandom(1).NextUInt());
        }

        // ---------- RandomTileSource ----------

        [Test]
        public void RandomTileSource_SameSeed_GivesSameTiles()
        {
            var a = new RandomTileSource(123);
            var b = new RandomTileSource(123);
            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(Draw(a), Draw(b));
            }
        }

        [Test]
        public void RandomTileSource_NeverProducesTrack_AndVariesTiles()
        {
            var source = new RandomTileSource(2026);
            var distinct = new HashSet<int>();
            bool sawNeutralOnly = false;
            bool sawMultipleTypes = false;

            for (int i = 0; i < 500; i++)
            {
                Tile tile = Draw(source);
                Assert.AreEqual(0, tile.CountOf(EdgeType.Track), "M0 kaynağı hat üretmemeli.");
                distinct.Add(tile.PackedKey);
                sawNeutralOnly |= tile == Tile.Uniform(EdgeType.Neutral);
                sawMultipleTypes |= new HashSet<EdgeType>(tile.ToArray()).Count >= 3;
            }

            Assert.Greater(distinct.Count, 30, "Karolar yeterince çeşitli değil.");
            Assert.IsTrue(sawNeutralOnly, "Tamamı Nötr karo hiç gelmedi.");
            Assert.IsTrue(sawMultipleTypes, "Karışık karo hiç gelmedi.");
        }

        [Test]
        public void FixedTileSource_CyclesThroughTiles_AndRejectsEmpty()
        {
            var source = new FixedTileSource(Mixed, Tile.Uniform(EdgeType.Triangle));
            Assert.AreEqual(Mixed, Draw(source));
            Assert.AreEqual(Tile.Uniform(EdgeType.Triangle), Draw(source));
            Assert.AreEqual(Mixed, Draw(source));

            Assert.Throws<ArgumentException>(() => new FixedTileSource());
            Assert.Throws<ArgumentNullException>(() => new FixedTileSource(null));
        }

        private static Tile Draw(ITileSource source)
        {
            Assert.IsTrue(source.TryDraw(out Tile tile), "Sınırsız kaynak karo vermeli.");
            return tile;
        }

        // ---------- PlacementSession ----------

        [Test]
        public void Session_StartsWithStartTile_AndAHand()
        {
            var session = new PlacementSession(new FixedTileSource(Mixed));
            Assert.AreEqual(1, session.Map.Count);
            Assert.AreEqual(Mixed, session.Hand);
            Assert.AreEqual(0, session.HandRotation);
            Assert.AreEqual(0, session.PlacedCount);
            Assert.Throws<ArgumentNullException>(() => new PlacementSession(null));
        }

        [Test]
        public void Session_Rotate_TurnsHandClockwise_AndFiveTurnsReturnToStart()
        {
            var session = new PlacementSession(new FixedTileSource(Mixed));

            session.RotateHandClockwise();
            Assert.AreEqual(1, session.HandRotation);
            Assert.AreEqual(Mixed.RotatedClockwise(1), session.Hand);
            // Saat yönünde bir adım: 0 (taban) kenarı 1'e (sol alt) gider.
            Assert.AreEqual(Mixed.GetEdge(0), session.Hand.GetEdge(1));

            for (int i = 0; i < 4; i++)
            {
                session.RotateHandClockwise();
            }
            Assert.AreEqual(0, session.HandRotation);
            Assert.AreEqual(Mixed, session.Hand);
        }

        [Test]
        public void Session_Rotate_DoesNotChangeTheMap()
        {
            var session = new PlacementSession(new FixedTileSource(Mixed));
            session.RotateHandClockwise();
            Assert.AreEqual(1, session.Map.Count);
            Assert.AreEqual(0, session.PlacedCount);
        }

        [Test]
        public void Session_Place_PutsRotatedHandOnTheMap_AndDrawsNextTile()
        {
            Tile second = Tile.Uniform(EdgeType.Square);
            var session = new PlacementSession(new FixedTileSource(Mixed, second));
            var cell = CellCoord.Origin.Neighbor(CellEdge.LowerRight);

            session.RotateHandClockwise();
            session.RotateHandClockwise();
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));

            Assert.IsTrue(session.Map.TryGetTile(cell, out Tile placed));
            Assert.AreEqual(Mixed.RotatedClockwise(2), placed);
            Assert.AreEqual(second, session.Hand, "Yeni karo ele gelmedi.");
            Assert.AreEqual(0, session.HandRotation, "Yeni karonun dönüşü sıfırlanmadı.");
            Assert.AreEqual(1, session.PlacedCount);
        }

        [Test]
        public void Session_RejectedPlacement_KeepsHandRotationAndMap()
        {
            var session = new PlacementSession(new FixedTileSource(Mixed, Tile.Uniform(EdgeType.Square)));
            session.RotateHandClockwise();

            Assert.AreEqual(PlacementResult.Occupied, session.TryPlaceHand(CellCoord.Origin));
            Assert.AreEqual(PlacementResult.NoNeighbor, session.TryPlaceHand(Far));

            Assert.AreEqual(1, session.Map.Count);
            Assert.AreEqual(Mixed.RotatedClockwise(1), session.Hand);
            Assert.AreEqual(1, session.HandRotation);
            Assert.AreEqual(0, session.PlacedCount);
        }

        [Test]
        public void Session_SameSeedAndMoves_GiveSameMap()
        {
            CellMap first = PlayScripted(99);
            CellMap second = PlayScripted(99);

            Assert.AreEqual(first.Count, second.Count);
            foreach (CellCoord cell in first.OccupiedCells)
            {
                Assert.IsTrue(first.TryGetTile(cell, out Tile a));
                Assert.IsTrue(second.TryGetTile(cell, out Tile b));
                Assert.AreEqual(a, b);
            }
        }

        private static CellMap PlayScripted(int seed)
        {
            var session = new PlacementSession(new RandomTileSource(seed));
            for (int move = 0; move < 30; move++)
            {
                for (int turn = 0; turn < move % 5; turn++)
                {
                    session.RotateHandClockwise();
                }
                CellCoord[] frontier = session.Map.GetFrontierSorted();
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(frontier[move % frontier.Length]));
            }
            return session.Map;
        }

        // ---------- FrontierPicker ----------


        [Test]
        public void FrontierPicker_Sticky_KeepsTheCurrentCell_NearItsEdge()
        {
            // UX turu (2026-12-09): iki hücrenin sınırında el gidip gelmesin.
            var map = new CellMap();
            var layout = new CellLayout(map.Planet, 1.0);
            CellCoord[] frontier = map.GetFrontierSorted();
            CellCoord a = frontier[0];
            CellCoord b = default;
            bool found = false;
            for (int e = 0; e < CellEdges.Count && !found; e++)
            {
                b = a.Neighbor((CellEdge)e);
                found = map.IsFrontier(b);
            }
            Assume.That(found, "İki komşu boş sınır hücresi");
            Vec3 ca = layout.CellToWorld(a), cb = layout.CellToWorld(b);
            // a'dan b'ye giderken sınırın az ötesi (b'nin içinde ama a'ya çok yakın) ve çok ötesi.
            Vec3 justPast = default, wellPast = cb;
            for (double t = 0.3; t < 1.0; t += 0.005)
            {
                Vec3 p = ca + (cb - ca) * t;
                if (layout.TryWorldToCell(p, out CellCoord inside) && inside.Equals(b))
                {
                    justPast = ca + (cb - ca) * (t + 0.01);
                    break;
                }
            }
            Assert.IsTrue(FrontierPicker.TryNearest(map, layout, justPast, 1.25, out CellCoord plain));
            Assert.AreEqual(b, plain, "Yapışkansız: sınırı geçince hemen b");
            Assert.IsTrue(FrontierPicker.TryNearestSticky(map, layout, justPast, 1.25, true, a, 0.15, out CellCoord sticky));
            Assert.AreEqual(a, sticky, "Yapışkan: sınırın az ötesinde el a'da kalır");
            Assert.IsTrue(FrontierPicker.TryNearestSticky(map, layout, wellPast, 1.25, true, a, 0.15, out sticky));
            Assert.AreEqual(b, sticky, "Belirgin geçince b");
            Assert.IsTrue(FrontierPicker.TryNearestSticky(map, layout, justPast, 1.25, false, a, 0.15, out sticky));
            Assert.AreEqual(b, sticky, "El yokken yapışma yok");
        }
        [Test]
        public void FrontierPicker_PicksTheFrontierCellNearestToThePoint()
        {
            var map = new CellMap();
            var layout = new CellLayout(map.Planet, 1.0);
            Vec3 start = layout.CellToWorld(map.StartCell);

            foreach (CellCoord cell in map.GetFrontierSorted())
            {
                Vec3 center = layout.CellToWorld(cell);
                Vec3 nearCenter = center + (start - center) * 0.1;
                Assert.IsTrue(FrontierPicker.TryNearest(map, layout, nearCenter, 1.25, out CellCoord picked));
                Assert.AreEqual(cell, picked);
            }
        }

        [Test]
        public void FrontierPicker_PointBeyondMaxDistance_PicksNothing()
        {
            var map = new CellMap();
            CellCoord placed = CellCoord.Origin.Neighbor(CellEdge.LowerRight);
            map.TryPlace(placed, Mixed);
            var layout = new CellLayout(map.Planet, 1.0);

            // Dolu hücrenin tam ortası: en yakın boş komşunun merkezi 0,5'ten uzakta.
            Vec3 occupied = layout.CellToWorld(placed);
            Assert.IsFalse(FrontierPicker.TryNearest(map, layout, occupied, 0.5, out _));

            // Aynı nokta, eşik yeterince büyükse komşu bir boş hücreye oturur.
            Assert.IsTrue(FrontierPicker.TryNearest(map, layout, occupied, 2.5, out CellCoord near));
            Assert.IsTrue(map.IsFrontier(near), near.ToString());

            // Haritadan çok uzaktaki nokta (gezegenin öbür yüzü) hiçbir hücreye oturmaz.
            Assert.IsFalse(FrontierPicker.TryNearest(map, layout, layout.CellToWorld(Far), 1.25, out _));

            // Boş hücrenin köşelerine yakın noktalar da (merkezden köşeye %95) o hücreye oturur: seçim çokgene göredir.
            CellCoord target = placed.Neighbor(CellEdge.LowerLeft);
            Assert.IsTrue(map.IsFrontier(target) || !map.IsOccupied(target));
            map.TryPlace(target.Neighbor(CellEdge.UpperRight), Mixed);
            if (map.IsFrontier(target))
            {
                Vec3 center = layout.CellToWorld(target);
                for (int i = 0; i < 5; i++)
                {
                    Vec3 point = center + (layout.Corner(target, i) - center) * 0.95;
                    Assert.IsTrue(FrontierPicker.TryNearest(map, layout, point, 1.0, out CellCoord inside));
                    Assert.AreEqual(target, inside, "köşe " + i);
                }
            }
        }

        [Test]
        public void FrontierPicker_OverAnOccupiedCell_SnapsToTheClosestPolygon_Deterministically()
        {
            var map = new CellMap();
            var layout = new CellLayout(map.Planet, 1.0);
            Vec3 point = layout.CellToWorld(map.StartCell);
            Vec3 onSurface = point.Normalized * layout.Radius;

            Assert.IsTrue(FrontierPicker.TryNearest(map, layout, point, 2.5, out CellCoord picked));
            CellCoord expected = CellCoord.Origin.Neighbors().OrderBy(c => layout.OutsideDistance(c, onSurface)).ThenBy(c => c).First();
            Assert.AreEqual(expected, picked);
            Assert.IsTrue(FrontierPicker.TryNearest(map, layout, point, 2.5, out CellCoord again));
            Assert.AreEqual(picked, again, "Aynı noktada aynı sonuç.");
        }

        [Test]
        public void FrontierPicker_NonFinitePoint_ReturnsFalse()
        {
            var map = new CellMap();
            var layout = new CellLayout(map.Planet, 1.0);
            Assert.IsFalse(FrontierPicker.TryNearest(map, layout, new Vec3(double.NaN, 0.0, 1.0), 2.0, out _));
            Assert.IsFalse(FrontierPicker.TryNearest(map, layout, new Vec3(0.0, double.PositiveInfinity, 0.0), 2.0, out _));
            Assert.IsFalse(FrontierPicker.TryNearest(map, layout, new Vec3(0.0, 0.0, 0.0), 2.0, out _), "Gezegenin merkezi");
            Assert.Throws<ArgumentNullException>(() => FrontierPicker.TryNearest(null, layout, new Vec3(1.0, 0.0, 0.0), 2.0, out _));
        }    }
}

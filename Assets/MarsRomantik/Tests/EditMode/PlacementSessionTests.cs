using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M0-5 çekirdek testleri: tohumlu üreteç, karo kaynağı, yerleştirme oturumu, hücre seçimi.</summary>
    public class PlacementSessionTests
    {
        private static readonly Tile Mixed = new Tile(
            EdgeType.Circle, EdgeType.Circle, EdgeType.Cross, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Triangle);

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
        public void Session_Rotate_TurnsHandClockwise_AndSixTurnsReturnToStart()
        {
            var session = new PlacementSession(new FixedTileSource(Mixed));

            session.RotateHandClockwise();
            Assert.AreEqual(1, session.HandRotation);
            Assert.AreEqual(Mixed.RotatedClockwise(1), session.Hand);
            // Saat yönünde bir adım: 0 (Doğu) kenarı 1'e (Güneydoğu) gider.
            Assert.AreEqual(Mixed.GetEdge(0), session.Hand.GetEdge(1));

            for (int i = 0; i < 5; i++)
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
            var cell = new HexCoord(1, 0);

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

            Assert.AreEqual(PlacementResult.Occupied, session.TryPlaceHand(HexMap.StartCell));
            Assert.AreEqual(PlacementResult.NoNeighbor, session.TryPlaceHand(new HexCoord(5, 5)));

            Assert.AreEqual(1, session.Map.Count);
            Assert.AreEqual(Mixed.RotatedClockwise(1), session.Hand);
            Assert.AreEqual(1, session.HandRotation);
            Assert.AreEqual(0, session.PlacedCount);
        }

        [Test]
        public void Session_SameSeedAndMoves_GiveSameMap()
        {
            HexMap first = PlayScripted(99);
            HexMap second = PlayScripted(99);

            Assert.AreEqual(first.Count, second.Count);
            foreach (HexCoord cell in first.OccupiedCells)
            {
                Assert.IsTrue(first.TryGetTile(cell, out Tile a));
                Assert.IsTrue(second.TryGetTile(cell, out Tile b));
                Assert.AreEqual(a, b);
            }
        }

        private static HexMap PlayScripted(int seed)
        {
            var session = new PlacementSession(new RandomTileSource(seed));
            for (int move = 0; move < 30; move++)
            {
                for (int turn = 0; turn < move % 6; turn++)
                {
                    session.RotateHandClockwise();
                }
                HexCoord[] frontier = session.Map.GetFrontierSorted();
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(frontier[move % frontier.Length]));
            }
            return session.Map;
        }

        // ---------- FrontierPicker ----------

        [Test]
        public void FrontierPicker_PicksTheFrontierCellNearestToThePoint()
        {
            var map = new HexMap();
            var layout = new HexLayout(1.0);

            foreach (HexCoord cell in map.GetFrontierSorted())
            {
                WorldPoint center = layout.CellToWorld(cell);
                var nearCenter = new WorldPoint(center.X * 0.9, center.Z * 0.9);
                Assert.IsTrue(FrontierPicker.TryNearest(map, layout, nearCenter, 1.25, out HexCoord picked));
                Assert.AreEqual(cell, picked);
            }
        }

        [Test]
        public void FrontierPicker_PointBeyondMaxDistance_PicksNothing()
        {
            var map = new HexMap();
            map.TryPlace(new HexCoord(1, 0), Mixed);
            var layout = new HexLayout(1.0);

            // Dolu hücrenin (1, 0) tam ortası: en yakın boş komşu √3 uzakta, eşik 1,25.
            WorldPoint occupied = layout.CellToWorld(new HexCoord(1, 0));
            Assert.IsFalse(FrontierPicker.TryNearest(map, layout, occupied, 1.25, out _));

            // Aynı nokta, eşik yeterince büyükse en yakın boş komşuya oturur.
            Assert.IsTrue(FrontierPicker.TryNearest(map, layout, new WorldPoint(occupied.X + 0.3, occupied.Z), 2.0, out HexCoord near));
            Assert.AreEqual(new HexCoord(2, 0), near);

            // Haritadan çok uzaktaki nokta hiçbir hücreye oturmaz.
            Assert.IsFalse(FrontierPicker.TryNearest(map, layout, new WorldPoint(500.0, 0.0), 1.25, out _));

            // Boş hücrenin köşesine yakın nokta (sivri uçlu altıgende köşe ±Z yönünde, merkezden 1 uzakta)
            // da o hücreye oturur.
            WorldPoint target = layout.CellToWorld(new HexCoord(2, 0));
            foreach (double side in new[] { 0.99, -0.99 })
            {
                Assert.IsTrue(FrontierPicker.TryNearest(map, layout, new WorldPoint(target.X, target.Z + side), 1.0, out HexCoord inside));
                Assert.AreEqual(new HexCoord(2, 0), inside);
            }
        }

        [Test]
        public void FrontierPicker_ExactTie_IsBrokenBySmallerQ()
        {
            var map = new HexMap();
            var layout = new HexLayout(1.0);

            // Orijine Doğu (1, 0) ve Batı (−1, 0) hücreleri tam eşit uzaklıkta: küçük q kazanır.
            Assert.IsTrue(FrontierPicker.TryNearest(map, layout, new WorldPoint(0.0, 0.0), 2.0, out HexCoord picked));
            Assert.AreEqual(new HexCoord(-1, 0), picked);
        }

        [Test]
        public void FrontierPicker_NonFinitePoint_ReturnsFalse()
        {
            var map = new HexMap();
            var layout = new HexLayout(1.0);
            Assert.IsFalse(FrontierPicker.TryNearest(map, layout, new WorldPoint(double.NaN, 0.0), 2.0, out _));
            Assert.IsFalse(FrontierPicker.TryNearest(map, layout, new WorldPoint(0.0, double.PositiveInfinity), 2.0, out _));
            Assert.Throws<ArgumentNullException>(() => FrontierPicker.TryNearest(null, layout, new WorldPoint(0.0, 0.0), 2.0, out _));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M0-2 karo veri modeli testleri (QA planı K1–K6), beş kenarlı Kahire karosu.</summary>
    public class TileModelTests
    {
        private static readonly EdgeType[] AllTypes =
        {
            EdgeType.Neutral, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square,
            EdgeType.Cross, EdgeType.Bolt, EdgeType.Track,
        };

        /// <summary>Beş kenarı birbirinden farklı, dönme simetrisi olmayan örnek karo.</summary>
        private static readonly Tile Mixed = new Tile(
            EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Track);

        [Test]
        public void EdgeTypes_AreSeven_WithExpectedClasses()
        {
            Assert.AreEqual(7, EdgeTypes.Count);
            var values = Enum.GetValues(typeof(EdgeType)).Cast<EdgeType>().Select(v => (int)v).OrderBy(v => v).ToArray();
            // Destede ağırlıkla seçilen yedi tip boşluksuz; şanslı beşgen (2026-11-29) onların hemen ardında, 3 bitlik alanın son değeri.
            CollectionAssert.AreEqual(Enumerable.Range(0, EdgeTypes.Count + 1).ToArray(), values,
                "değerler 0'dan başlayıp boşluksuz sıralanmalı (IsDefined bunu varsayar)");
            Assert.AreEqual(EdgeTypes.Count, (int)EdgeType.Lucky);

            var elements = AllTypes.Where(EdgeTypes.IsElement).ToArray();
            CollectionAssert.AreEquivalent(
                new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt }, elements);

            var needs = AllTypes.Where(EdgeTypes.IsNeed).ToArray();
            CollectionAssert.AreEquivalent(new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross }, needs);

            Assert.IsFalse(EdgeTypes.IsElement(EdgeType.Track), "hat element değil");
            Assert.IsFalse(EdgeTypes.IsElement(EdgeType.Neutral), "Nötr element değil");
            Assert.IsFalse(EdgeTypes.IsNeed(EdgeType.Bolt), "Şimşek ihtiyaç değil");
        }

        // K1
        [Test]
        public void EveryType_IsAccepted_OnEveryEdge()
        {
            foreach (var type in AllTypes)
            {
                var background = type == EdgeType.Neutral ? EdgeType.Track : EdgeType.Neutral;
                for (int i = 0; i < 5; i++)
                {
                    var edges = Enumerable.Repeat(background, 5).ToArray();
                    edges[i] = type;
                    var tile = Tile.FromEdges(edges);
                    Assert.AreEqual(type, tile.GetEdge(i), $"{type} kenar {i}");
                    Assert.AreEqual(type, tile[(CellEdge)i], $"{type} kenar {i} (kenarla)");
                    Assert.AreEqual(1, tile.CountOf(type), $"{type} kenar {i}: yalnızca bir kenar değişmeli");
                    Assert.AreEqual(4, tile.CountOf(background), $"{type} kenar {i}: diğer dört kenar aynı kalmalı");
                }
            }
        }

        // K2
        [Test]
        public void AnyArrangement_IsAccepted_InExactPositions()
        {
            var arrangements = new List<EdgeType[]>
            {
                new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt },
                new[] { EdgeType.Track, EdgeType.Neutral, EdgeType.Cross, EdgeType.Circle, EdgeType.Square },
                new[] { EdgeType.Triangle, EdgeType.Triangle, EdgeType.Triangle, EdgeType.Neutral, EdgeType.Cross },
                new[] { EdgeType.Cross, EdgeType.Neutral, EdgeType.Cross, EdgeType.Neutral, EdgeType.Track },
            };
            arrangements.AddRange(AllTypes.Select(t => Enumerable.Repeat(t, 5).ToArray()));

            foreach (var input in arrangements)
            {
                var tile = Tile.FromEdges(input);
                CollectionAssert.AreEqual(input, tile.ToArray(), string.Join(",", input));
                Assert.AreEqual(tile, Tile.FromPackedKey(tile.PackedKey), "paketli anahtar gidiş dönüş");
            }

            foreach (var type in AllTypes)
            {
                Assert.AreEqual(Tile.FromEdges(Enumerable.Repeat(type, 5).ToArray()), Tile.Uniform(type), $"Uniform {type}");
            }
        }

        [Test]
        public void DefaultTile_IsAllNeutral()
        {
            var tile = default(Tile);
            Assert.AreEqual(Tile.Uniform(EdgeType.Neutral), tile);
            Assert.AreEqual(5, tile.CountOf(EdgeType.Neutral));
        }

        // K3
        [Test]
        public void AllTrackTile_IsAcceptedByModel()
        {
            var tile = Tile.Uniform(EdgeType.Track);
            Assert.AreEqual(5, tile.CountOf(EdgeType.Track), "engel yalnızca üretimde (Parça 7)");
        }

        // K4
        [Test]
        public void RotateOnce_MovesEdgeIToIPlusOne()
        {
            var rotated = Mixed.RotatedClockwise();
            for (int i = 0; i < 5; i++)
            {
                Assert.AreEqual(Mixed.GetEdge(i), rotated.GetEdge((i + 1) % 5), $"kenar {i} → {(i + 1) % 5}");
            }
            // Somut örnek: tabandaki Daire sol alta, sağ alttaki hat tabana geçer.
            Assert.AreEqual(EdgeType.Circle, rotated[CellEdge.LowerLeft]);
            Assert.AreEqual(EdgeType.Track, rotated[CellEdge.Base]);
        }

        [Test]
        public void Rotation_AgreesWithEdgeRotation()
        {
            for (int steps = -7; steps <= 7; steps++)
            {
                var rotated = Mixed.RotatedClockwise(steps);
                for (int i = 0; i < 5; i++)
                {
                    var d = (CellEdge)i;
                    Assert.AreEqual(Mixed[d], rotated[CellEdges.RotateClockwise(d, steps)], $"adım {steps} kenar {i}");
                }
            }
        }

        // K5
        [Test]
        public void FiveRotations_ReturnToStart_AndStepsCompose()
        {
            var tile = Mixed;
            for (int k = 0; k < 5; k++)
            {
                tile = tile.RotatedClockwise();
                if (k < 4)
                {
                    Assert.AreNotEqual(Mixed, tile, $"{k + 1} döndürmede başa dönmemeli");
                }
            }
            Assert.AreEqual(Mixed, tile, "beş döndürme başlangıca döner");

            Assert.AreEqual(Mixed.RotatedClockwise().RotatedClockwise().RotatedClockwise(), Mixed.RotatedClockwise(3));
            Assert.AreEqual(Mixed, Mixed.RotatedClockwise(4).RotatedClockwise(-4));
            Assert.AreEqual(Mixed.RotatedClockwise(4), Mixed.RotatedClockwise(-1));
            Assert.AreEqual(Mixed, Mixed.RotatedClockwise(0));
            Assert.AreEqual(Mixed, Mixed.RotatedClockwise(500));
        }

        // K6
        [Test]
        public void Rotation_DoesNotChangeOriginal()
        {
            var original = Mixed;
            var before = original.ToArray();
            var rotated = original.RotatedClockwise(2);

            CollectionAssert.AreEqual(before, original.ToArray(), "asıl karo değişmemeli");
            Assert.AreNotEqual(original, rotated);

            var array = original.ToArray();
            array[0] = EdgeType.Track;
            Assert.AreEqual(EdgeType.Circle, original.GetEdge(0), "ToArray kopyası karoyu değiştirmemeli");
        }

        [Test]
        public void Equality_IsByEdges()
        {
            var a = new Tile(EdgeType.Triangle, EdgeType.Cross, EdgeType.Neutral, EdgeType.Track, EdgeType.Circle);
            var b = Tile.FromEdges(new List<EdgeType> { EdgeType.Triangle, EdgeType.Cross, EdgeType.Neutral, EdgeType.Track, EdgeType.Circle });
            Assert.AreEqual(a, b);
            Assert.IsTrue(a == b);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
            Assert.IsTrue(a != a.RotatedClockwise());

            var symmetric = Tile.Uniform(EdgeType.Square);
            Assert.AreEqual(symmetric, symmetric.RotatedClockwise(), "tek tipli karo döndürmede değişmez");
        }

        [Test]
        public void PackedKey_IsDeterministicAndCollisionFree()
        {
            Assert.AreEqual(0, default(Tile).PackedKey, "tamamı Nötr = 0");
            // Kenar i, 3·i. bitten başlar: tabanda Daire (1), sağ altta hat (6).
            var t = new Tile(EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Track);
            Assert.AreEqual(1 | (6 << 12), t.PackedKey);
            Assert.AreEqual(t.PackedKey, t.GetHashCode());

            var seen = new HashSet<int>();
            foreach (var a in AllTypes)
            foreach (var b in AllTypes)
            foreach (var c in AllTypes)
            {
                var tile = new Tile(a, b, c, EdgeType.Cross, EdgeType.Triangle);
                Assert.IsTrue(seen.Add(tile.PackedKey), tile.ToString());
                Assert.AreEqual(tile, Tile.FromPackedKey(tile.PackedKey));
            }

            Assert.Throws<ArgumentOutOfRangeException>(() => Tile.FromPackedKey(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => Tile.FromPackedKey(1 << 15));
            Assert.AreEqual(EdgeType.Lucky, Tile.FromPackedKey(7).GetEdge(0), "3 bitlik alanın son değeri şanslı beşgen");
        }

        [Test]
        public void InvalidInput_IsRejected()
        {
            for (int i = 0; i < 5; i++)
            {
                var edges = Enumerable.Repeat(EdgeType.Neutral, 5).ToArray();
                edges[i] = (EdgeType)8;
                Assert.Throws<ArgumentOutOfRangeException>(() => Tile.FromEdges(edges), $"geçersiz tip kenar {i}");
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => Mixed.CountOf((EdgeType)8));
            Assert.Throws<ArgumentOutOfRangeException>(() => { var _ = Mixed[(CellEdge)5]; });
            Assert.Throws<ArgumentOutOfRangeException>(() => Tile.Uniform((EdgeType)200));
            Assert.Throws<ArgumentNullException>(() => Tile.FromEdges(null));
            Assert.Throws<ArgumentException>(() => Tile.FromEdges(new EdgeType[4]));
            Assert.Throws<ArgumentException>(() => Tile.FromEdges(new EdgeType[6]));
            Assert.Throws<ArgumentOutOfRangeException>(() => Mixed.GetEdge(5));
            Assert.Throws<ArgumentOutOfRangeException>(() => Mixed.GetEdge(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => EdgeTypes.IsElement((EdgeType)9));
        }

        [Test]
        public void ToString_ListsEdgesInIndexOrder()
        {
            Assert.AreEqual("[Circle, Triangle, Square, Cross, Track]", Mixed.ToString());
        }
    }
}

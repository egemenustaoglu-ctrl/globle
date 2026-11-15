using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M0-2 karo veri modeli testleri (QA planı K1–K6).</summary>
    public class TileModelTests
    {
        private static readonly EdgeType[] AllTypes =
        {
            EdgeType.Neutral, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square,
            EdgeType.Cross, EdgeType.Bolt, EdgeType.Track,
        };

        /// <summary>Altı kenarı birbirinden farklı, dönme simetrisi olmayan örnek karo.</summary>
        private static readonly Tile Mixed = new Tile(
            EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt, EdgeType.Track);

        [Test]
        public void EdgeTypes_AreSeven_WithExpectedClasses()
        {
            Assert.AreEqual(7, EdgeTypes.Count);
            var values = Enum.GetValues(typeof(EdgeType)).Cast<EdgeType>().Select(v => (int)v).OrderBy(v => v).ToArray();
            CollectionAssert.AreEqual(Enumerable.Range(0, EdgeTypes.Count).ToArray(), values,
                "değerler 0'dan başlayıp boşluksuz sıralanmalı (IsDefined bunu varsayar)");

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
                // Arka plan, denenen tipten farklı olmalı ki bağımsızlık ölçülsün.
                var background = type == EdgeType.Neutral ? EdgeType.Track : EdgeType.Neutral;
                for (int i = 0; i < 6; i++)
                {
                    var edges = Enumerable.Repeat(background, 6).ToArray();
                    edges[i] = type;
                    var tile = Tile.FromEdges(edges);
                    Assert.AreEqual(type, tile.GetEdge(i), $"{type} kenar {i}");
                    Assert.AreEqual(type, tile[(HexDirection)i], $"{type} kenar {i} (yönle)");
                    Assert.AreEqual(1, tile.CountOf(type), $"{type} kenar {i}: yalnızca bir kenar değişmeli");
                    Assert.AreEqual(5, tile.CountOf(background), $"{type} kenar {i}: diğer beş kenar aynı kalmalı");
                }
            }
        }

        // K2
        [Test]
        public void AnyArrangement_IsAccepted_InExactPositions()
        {
            var arrangements = new List<EdgeType[]>
            {
                // altısı farklı
                new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt, EdgeType.Track },
                new[] { EdgeType.Track, EdgeType.Neutral, EdgeType.Cross, EdgeType.Circle, EdgeType.Square, EdgeType.Triangle },
                // karışık
                new[] { EdgeType.Triangle, EdgeType.Triangle, EdgeType.Triangle, EdgeType.Neutral, EdgeType.Cross, EdgeType.Neutral },
                new[] { EdgeType.Cross, EdgeType.Neutral, EdgeType.Cross, EdgeType.Neutral, EdgeType.Cross, EdgeType.Track },
            };
            // altısı aynı (Nötr dahil)
            arrangements.AddRange(AllTypes.Select(t => Enumerable.Repeat(t, 6).ToArray()));

            foreach (var input in arrangements)
            {
                var tile = Tile.FromEdges(input);
                CollectionAssert.AreEqual(input, tile.ToArray(), string.Join(",", input));
                Assert.AreEqual(tile, Tile.FromPackedKey(tile.PackedKey), "paketli anahtar gidiş dönüş");
            }

            foreach (var type in AllTypes)
            {
                Assert.AreEqual(Tile.FromEdges(Enumerable.Repeat(type, 6).ToArray()), Tile.Uniform(type), $"Uniform {type}");
            }
        }

        [Test]
        public void DefaultTile_IsAllNeutral()
        {
            var tile = default(Tile);
            Assert.AreEqual(Tile.Uniform(EdgeType.Neutral), tile);
            Assert.AreEqual(6, tile.CountOf(EdgeType.Neutral));
        }

        // K3
        [Test]
        public void SixTrackTile_IsAcceptedByModel()
        {
            var tile = Tile.Uniform(EdgeType.Track);
            Assert.AreEqual(6, tile.CountOf(EdgeType.Track), "engel yalnızca üretimde (Parça 7)");
        }

        // K4
        [Test]
        public void RotateOnce_MovesEdgeIToIPlusOne()
        {
            var rotated = Mixed.RotatedClockwise();
            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(Mixed.GetEdge(i), rotated.GetEdge((i + 1) % 6), $"kenar {i} → {(i + 1) % 6}");
            }
            // Somut örnek: Doğu'daki Daire Güneydoğu'ya, Kuzeydoğu'daki hat Doğu'ya geçer.
            Assert.AreEqual(EdgeType.Circle, rotated[HexDirection.SouthEast]);
            Assert.AreEqual(EdgeType.Track, rotated[HexDirection.East]);
        }

        [Test]
        public void Rotation_AgreesWithDirectionRotation()
        {
            for (int steps = -7; steps <= 7; steps++)
            {
                var rotated = Mixed.RotatedClockwise(steps);
                for (int i = 0; i < 6; i++)
                {
                    var d = (HexDirection)i;
                    Assert.AreEqual(Mixed[d], rotated[HexDirections.RotateClockwise(d, steps)], $"adım {steps} kenar {i}");
                }
            }
        }

        // K5
        [Test]
        public void SixRotations_ReturnToStart_AndStepsCompose()
        {
            var tile = Mixed;
            for (int k = 0; k < 6; k++)
            {
                tile = tile.RotatedClockwise();
                if (k < 5)
                {
                    Assert.AreNotEqual(Mixed, tile, $"{k + 1} döndürmede başa dönmemeli");
                }
            }
            Assert.AreEqual(Mixed, tile, "altı döndürme başlangıca döner");

            Assert.AreEqual(Mixed.RotatedClockwise().RotatedClockwise().RotatedClockwise(), Mixed.RotatedClockwise(3));
            Assert.AreEqual(Mixed, Mixed.RotatedClockwise(4).RotatedClockwise(-4));
            Assert.AreEqual(Mixed.RotatedClockwise(5), Mixed.RotatedClockwise(-1));
            Assert.AreEqual(Mixed, Mixed.RotatedClockwise(0));
            Assert.AreEqual(Mixed, Mixed.RotatedClockwise(600));
        }

        // K6 — Asıl güvence derleyicidir: Tile readonly struct olduğu için alanları değiştirilemez.
        // Bu test tasarım kararını belgeler; asıl yakalayıcı kısım ToArray kopyası kontrolüdür.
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
            var a = new Tile(EdgeType.Triangle, EdgeType.Cross, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Track, EdgeType.Circle);
            var b = Tile.FromEdges(new List<EdgeType>
            {
                EdgeType.Triangle, EdgeType.Cross, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Track, EdgeType.Circle,
            });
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
            // Kenar i, 3·i. bitten başlar: Doğu'da Daire (1), Kuzeydoğu'da hat (6).
            var t = new Tile(EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Track);
            Assert.AreEqual(1 | (6 << 15), t.PackedKey);
            Assert.AreEqual(t.PackedKey, t.GetHashCode());

            var seen = new HashSet<int>();
            foreach (var a in AllTypes)
            foreach (var b in AllTypes)
            foreach (var c in AllTypes)
            {
                var tile = new Tile(a, b, c, EdgeType.Cross, EdgeType.Neutral, EdgeType.Triangle);
                Assert.IsTrue(seen.Add(tile.PackedKey), tile.ToString());
                Assert.AreEqual(tile, Tile.FromPackedKey(tile.PackedKey));
            }

            Assert.Throws<ArgumentOutOfRangeException>(() => Tile.FromPackedKey(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => Tile.FromPackedKey(1 << 18));
            Assert.Throws<ArgumentOutOfRangeException>(() => Tile.FromPackedKey(7), "3 bitlik alanda tanımsız tip (7)");
        }

        [Test]
        public void InvalidInput_IsRejected()
        {
            for (int i = 0; i < 6; i++)
            {
                var edges = Enumerable.Repeat(EdgeType.Neutral, 6).ToArray();
                edges[i] = (EdgeType)7;
                Assert.Throws<ArgumentOutOfRangeException>(() => Tile.FromEdges(edges), $"geçersiz tip kenar {i}");
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => Mixed.CountOf((EdgeType)7));
            Assert.Throws<ArgumentOutOfRangeException>(() => { var _ = Mixed[(HexDirection)6]; });
            Assert.Throws<ArgumentOutOfRangeException>(() => Tile.Uniform((EdgeType)200));
            Assert.Throws<ArgumentNullException>(() => Tile.FromEdges(null));
            Assert.Throws<ArgumentException>(() => Tile.FromEdges(new EdgeType[5]));
            Assert.Throws<ArgumentException>(() => Tile.FromEdges(new EdgeType[7]));
            Assert.Throws<ArgumentOutOfRangeException>(() => Mixed.GetEdge(6));
            Assert.Throws<ArgumentOutOfRangeException>(() => Mixed.GetEdge(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => EdgeTypes.IsElement((EdgeType)9));
        }

        [Test]
        public void ToString_ListsEdgesInIndexOrder()
        {
            Assert.AreEqual("[Circle, Triangle, Square, Cross, Bolt, Track]", Mixed.ToString());
        }
    }
}

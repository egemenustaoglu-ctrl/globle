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
            EdgeType.Regolith, EdgeType.Habitat, EdgeType.Food, EdgeType.Oxygen,
            EdgeType.Water, EdgeType.Electricity, EdgeType.Conveyor,
        };

        /// <summary>Altı kenarı birbirinden farklı, dönme simetrisi olmayan örnek karo.</summary>
        private static readonly Tile Mixed = new Tile(
            EdgeType.Habitat, EdgeType.Food, EdgeType.Oxygen, EdgeType.Water, EdgeType.Electricity, EdgeType.Conveyor);

        [Test]
        public void EdgeTypes_AreSeven_WithExpectedClasses()
        {
            Assert.AreEqual(7, EdgeTypes.Count);
            var values = Enum.GetValues(typeof(EdgeType)).Cast<EdgeType>().Select(v => (int)v).OrderBy(v => v).ToArray();
            CollectionAssert.AreEqual(Enumerable.Range(0, EdgeTypes.Count).ToArray(), values,
                "değerler 0'dan başlayıp boşluksuz sıralanmalı (IsDefined bunu varsayar)");

            var elements = AllTypes.Where(EdgeTypes.IsElement).ToArray();
            CollectionAssert.AreEquivalent(
                new[] { EdgeType.Habitat, EdgeType.Food, EdgeType.Oxygen, EdgeType.Water, EdgeType.Electricity }, elements);

            var needs = AllTypes.Where(EdgeTypes.IsNeed).ToArray();
            CollectionAssert.AreEquivalent(new[] { EdgeType.Habitat, EdgeType.Food, EdgeType.Oxygen, EdgeType.Water }, needs);

            Assert.IsFalse(EdgeTypes.IsElement(EdgeType.Conveyor), "bant element değil");
            Assert.IsFalse(EdgeTypes.IsElement(EdgeType.Regolith), "Regolit element değil");
            Assert.IsFalse(EdgeTypes.IsNeed(EdgeType.Electricity), "Elektrik ihtiyaç değil");
        }

        // K1
        [Test]
        public void EveryType_IsAccepted_OnEveryEdge()
        {
            foreach (var type in AllTypes)
            {
                // Arka plan, denenen tipten farklı olmalı ki bağımsızlık ölçülsün.
                var background = type == EdgeType.Regolith ? EdgeType.Conveyor : EdgeType.Regolith;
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
                new[] { EdgeType.Habitat, EdgeType.Food, EdgeType.Oxygen, EdgeType.Water, EdgeType.Electricity, EdgeType.Conveyor },
                new[] { EdgeType.Conveyor, EdgeType.Regolith, EdgeType.Water, EdgeType.Habitat, EdgeType.Oxygen, EdgeType.Food },
                // karışık
                new[] { EdgeType.Food, EdgeType.Food, EdgeType.Food, EdgeType.Regolith, EdgeType.Water, EdgeType.Regolith },
                new[] { EdgeType.Water, EdgeType.Regolith, EdgeType.Water, EdgeType.Regolith, EdgeType.Water, EdgeType.Conveyor },
            };
            // altısı aynı (Regolit dahil)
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
        public void DefaultTile_IsAllRegolith()
        {
            var tile = default(Tile);
            Assert.AreEqual(Tile.Uniform(EdgeType.Regolith), tile);
            Assert.AreEqual(6, tile.CountOf(EdgeType.Regolith));
        }

        // K3
        [Test]
        public void SixConveyorTile_IsAcceptedByModel()
        {
            var tile = Tile.Uniform(EdgeType.Conveyor);
            Assert.AreEqual(6, tile.CountOf(EdgeType.Conveyor), "engel yalnızca üretimde (Parça 7)");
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
            // Somut örnek: Doğu'daki Barınma Güneydoğu'ya, Kuzeydoğu'daki bant Doğu'ya geçer.
            Assert.AreEqual(EdgeType.Habitat, rotated[HexDirection.SouthEast]);
            Assert.AreEqual(EdgeType.Conveyor, rotated[HexDirection.East]);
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
            array[0] = EdgeType.Conveyor;
            Assert.AreEqual(EdgeType.Habitat, original.GetEdge(0), "ToArray kopyası karoyu değiştirmemeli");
        }

        [Test]
        public void Equality_IsByEdges()
        {
            var a = new Tile(EdgeType.Food, EdgeType.Water, EdgeType.Regolith, EdgeType.Regolith, EdgeType.Conveyor, EdgeType.Habitat);
            var b = Tile.FromEdges(new List<EdgeType>
            {
                EdgeType.Food, EdgeType.Water, EdgeType.Regolith, EdgeType.Regolith, EdgeType.Conveyor, EdgeType.Habitat,
            });
            Assert.AreEqual(a, b);
            Assert.IsTrue(a == b);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
            Assert.IsTrue(a != a.RotatedClockwise());

            var symmetric = Tile.Uniform(EdgeType.Oxygen);
            Assert.AreEqual(symmetric, symmetric.RotatedClockwise(), "tek tipli karo döndürmede değişmez");
        }

        [Test]
        public void PackedKey_IsDeterministicAndCollisionFree()
        {
            Assert.AreEqual(0, default(Tile).PackedKey, "tamamı Regolit = 0");
            // Kenar i, 3·i. bitten başlar: Doğu'da Barınma (1), Kuzeydoğu'da bant (6).
            var t = new Tile(EdgeType.Habitat, EdgeType.Regolith, EdgeType.Regolith, EdgeType.Regolith, EdgeType.Regolith, EdgeType.Conveyor);
            Assert.AreEqual(1 | (6 << 15), t.PackedKey);
            Assert.AreEqual(t.PackedKey, t.GetHashCode());

            var seen = new HashSet<int>();
            foreach (var a in AllTypes)
            foreach (var b in AllTypes)
            foreach (var c in AllTypes)
            {
                var tile = new Tile(a, b, c, EdgeType.Water, EdgeType.Regolith, EdgeType.Food);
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
                var edges = Enumerable.Repeat(EdgeType.Regolith, 6).ToArray();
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
            Assert.AreEqual("[Habitat, Food, Oxygen, Water, Electricity, Conveyor]", Mixed.ToString());
        }
    }
}

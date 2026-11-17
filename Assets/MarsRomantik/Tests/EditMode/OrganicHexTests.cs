using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Organik altıgen altyapısı (Organik-Altigen-Arastirma.md, seçenek B): köşe anahtarı, deterministik kayma,
    /// hücre şekli ve karo mesh'i. Titreme 0 iken görünüm bugünküyle aynı kalmalı.
    /// </summary>
    public class OrganicHexTests
    {
        private const double Size = 1.0;
        private static readonly HexLayout Layout = new HexLayout(Size);

        private static IEnumerable<HexCoord> Area(int radius)
        {
            for (int q = -radius; q <= radius; q++)
            {
                for (int r = Math.Max(-radius, -q - radius); r <= Math.Min(radius, -q + radius); r++)
                {
                    yield return new HexCoord(q, r);
                }
            }
        }

        private static int HexDistance(HexCoord c) => Math.Max(Math.Abs(c.Q), Math.Max(Math.Abs(c.R), Math.Abs(c.Q + c.R)));

        private static double Distance(WorldPoint a, WorldPoint b)
        {
            double dx = a.X - b.X, dz = a.Z - b.Z;
            return Math.Sqrt(dx * dx + dz * dz);
        }

        // ---------- Köşe anahtarı ----------

        [Test]
        public void KeyOf_RegularPosition_MatchesTileGeometryCorner()
        {
            var field = new OrganicHexField(Layout, 1, 0.0);
            foreach (HexCoord cell in Area(4))
            {
                WorldPoint center = Layout.CellToWorld(cell);
                for (int i = 0; i < 6; i++)
                {
                    WorldPoint fromKey = field.RegularCorner(OrganicHexField.KeyOf(cell, i));
                    // TileGeometry.CornerBefore sözleşmesi (açı 30° − 60°·i), double duyarlıkta.
                    double angle = (30.0 - 60.0 * i) * Math.PI / 180.0;
                    Assert.AreEqual(center.X + Math.Cos(angle) * Size, fromKey.X, 1e-9, $"{cell} köşe {i} x");
                    Assert.AreEqual(center.Z + Math.Sin(angle) * Size, fromKey.Z, 1e-9, $"{cell} köşe {i} z");
                }
            }
        }

        [Test]
        public void EveryCorner_IsSharedByExactlyThreeCells_AndAreaHasTwoKeysPerCell()
        {
            var count = new Dictionary<CornerKey, int>();
            foreach (HexCoord cell in Area(6))
            {
                for (int i = 0; i < 6; i++)
                {
                    CornerKey key = OrganicHexField.KeyOf(cell, i);
                    count.TryGetValue(key, out int n);
                    count[key] = n + 1;
                }
            }
            int inner = 0;
            foreach (KeyValuePair<CornerKey, int> pair in count)
            {
                Assert.LessOrEqual(pair.Value, 3, pair.Key.ToString());
                // İç bölgedeki köşeler tam üç hücrede görünür.
                if (HexDistance(pair.Key.Owner) <= 4)
                {
                    Assert.AreEqual(3, pair.Value, pair.Key.ToString());
                    inner++;
                }
            }
            Assert.AreEqual(2 * 61, inner, "Yarıçap 4 içindeki 61 hücrenin her birinin üst ve alt köşesi.");
        }

        [Test]
        public void NeighborCells_SeeSharedCorners_BitForBit()
        {
            var field = new OrganicHexField(Layout, 99, 0.15);
            foreach (HexCoord cell in Area(4))
            {
                for (int edge = 0; edge < 6; edge++)
                {
                    HexCoord other = cell.Neighbor((HexDirection)edge);
                    int opposite = (edge + 3) % 6;
                    // Kenar i'nin köşeleri (i, i+1); komşunun karşı kenarının köşeleri ters sırada.
                    WorldPoint a = field.Corner(cell, edge);
                    WorldPoint b = field.Corner(cell, (edge + 1) % 6);
                    WorldPoint oa = field.Corner(other, (opposite + 1) % 6);
                    WorldPoint ob = field.Corner(other, opposite);
                    Assert.IsTrue(a.X == oa.X && a.Z == oa.Z, $"{cell} kenar {edge} ilk köşe");
                    Assert.IsTrue(b.X == ob.X && b.Z == ob.Z, $"{cell} kenar {edge} ikinci köşe");
                }
            }
        }

        // ---------- Hash ve kayma ----------

        [Test]
        public void Hash_GoldenValues_AreStable()
        {
            // Bağımsız (PowerShell) hesapla üretildi: platform ya da sürüm kayması görünümü sessizce değiştirmesin.
            Assert.AreEqual(1562398603u, OrganicHexField.Hash(new CornerKey(new HexCoord(0, 0), true), 0));
            Assert.AreEqual(2430068379u, OrganicHexField.Hash(new CornerKey(new HexCoord(0, 0), false), 0));
            Assert.AreEqual(465372379u, OrganicHexField.Hash(new CornerKey(new HexCoord(3, -2), true), 7));
            Assert.AreEqual(1239113236u, OrganicHexField.Hash(new CornerKey(new HexCoord(-5, 4), false), 12345));
            Assert.AreEqual(1245555331u,
                OrganicHexField.Hash(new CornerKey(new HexCoord(1000000, -1000000), true), 4294967295u));
        }

        [Test]
        public void UnitOffset_GoldenValues_AreStable_IncludingRejection()
        {
            // Bağımsız hesap. (3, −2) üst köşesi ilk denemede disk dışına düşer: reddetme yolu da sabitlenir.
            AssertOffset(new CornerKey(new HexCoord(0, 0), true), 0, -12405, -8928);
            AssertOffset(new CornerKey(new HexCoord(0, 0), false), 0, 26267, 4311);
            AssertOffset(new CornerKey(new HexCoord(3, -2), true), 7, 17271, 11248);
            AssertOffset(new CornerKey(new HexCoord(2, 1), false), 5, 18825, -16481);

            // Dünya konumu = düzenli köşe + kayma · titreme · boyut / Unit.
            var field = new OrganicHexField(new HexLayout(2.0), 0, 0.1);
            var key = new CornerKey(new HexCoord(0, 0), true);
            WorldPoint corner = field.Corner(key);
            Assert.AreEqual(-12405 * 0.1 * 2.0 / OrganicHexField.Unit, corner.X, 1e-12);
            Assert.AreEqual(2.0 + -8928 * 0.1 * 2.0 / OrganicHexField.Unit, corner.Z, 1e-12);
        }

        private static void AssertOffset(CornerKey key, uint seed, int x, int z)
        {
            OrganicHexField.UnitOffset(key, seed, out int ax, out int az);
            Assert.AreEqual(x, ax, key + " x");
            Assert.AreEqual(z, az, key + " z");
        }

        [Test]
        public void Offsets_StayInsideDisk_AndCoverIt()
        {
            int far = 0, positiveX = 0, total = 0;
            foreach (HexCoord cell in Area(10))
            {
                foreach (bool top in new[] { false, true })
                {
                    OrganicHexField.UnitOffset(new CornerKey(cell, top), 5, out int x, out int z);
                    double length = Math.Sqrt((double)x * x + (double)z * z);
                    Assert.LessOrEqual(length, OrganicHexField.Unit + 1e-9);
                    if (length > 0.7 * OrganicHexField.Unit) far++;
                    if (x > 0) positiveX++;
                    total++;
                }
            }
            // Diskte düzgün dağılımda yarıçapın %70'inden uzak olma olasılığı %51.
            Assert.That(far, Is.InRange(total * 40 / 100, total * 62 / 100), "Dış halka payı");
            Assert.That(positiveX, Is.InRange(total * 40 / 100, total * 60 / 100), "Sağ yarı payı");
        }

        [Test]
        public void ZeroJitter_GivesRegularCorners_Exactly()
        {
            var field = new OrganicHexField(Layout, 1234, 0.0);
            foreach (HexCoord cell in Area(3))
            {
                for (int i = 0; i < 6; i++)
                {
                    CornerKey key = OrganicHexField.KeyOf(cell, i);
                    WorldPoint regular = field.RegularCorner(key);
                    WorldPoint corner = field.Corner(key);
                    Assert.AreEqual(regular.X, corner.X);
                    Assert.AreEqual(regular.Z, corner.Z);
                }
            }
        }

        [Test]
        public void CornerShift_NeverExceedsJitter()
        {
            const double jitter = 0.18;
            var field = new OrganicHexField(Layout, 77, jitter);
            foreach (HexCoord cell in Area(6))
            {
                for (int i = 0; i < 6; i++)
                {
                    CornerKey key = OrganicHexField.KeyOf(cell, i);
                    Assert.LessOrEqual(Distance(field.Corner(key), field.RegularCorner(key)), jitter * Size + 1e-12);
                }
            }
        }

        [Test]
        public void FarCoordinates_AreFiniteAndBounded()
        {
            var field = new OrganicHexField(new HexLayout(2.0), 3, 0.2);
            foreach (var cell in new[] { new HexCoord(1000000, -1000000), new HexCoord(-1000000, 0), new HexCoord(0, 1000000) })
            {
                for (int i = 0; i < 6; i++)
                {
                    CornerKey key = OrganicHexField.KeyOf(cell, i);
                    WorldPoint corner = field.Corner(key);
                    Assert.IsTrue(corner.IsFinite);
                    Assert.LessOrEqual(Distance(corner, field.RegularCorner(key)), 0.2 * 2.0 + 1e-6);
                }
            }
        }

        [Test]
        public void Field_RejectsInvalidJitter()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrganicHexField(Layout, 0, -0.01));
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrganicHexField(Layout, 0, OrganicHexField.MaxJitter + 0.01));
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrganicHexField(Layout, 0, double.NaN));
            Assert.Throws<ArgumentException>(() => new OrganicHexField(default, 0, 0.1));
        }

        [Test]
        public void Field_DifferentSeeds_GiveDifferentShapes_SameSeedSameShape()
        {
            var a = new OrganicHexField(Layout, 1, 0.12);
            var b = new OrganicHexField(Layout, 2, 0.12);
            var a2 = new OrganicHexField(Layout, 1, 0.12);
            int differ = 0;
            foreach (HexCoord cell in Area(2))
            {
                WorldPoint ca = a.Corner(cell, 0), cb = b.Corner(cell, 0), ca2 = a2.Corner(cell, 0);
                Assert.IsTrue(ca.X == ca2.X && ca.Z == ca2.Z);
                if (Distance(ca, cb) > 1e-6) differ++;
            }
            Assert.Greater(differ, 15);
        }

        // ---------- Şekil güvenceleri ----------

        [TestCase(0.1)]
        [TestCase(0.2)]
        public void Cells_AreConvex_WithBoundedEdges(double jitter)
        {
            foreach (uint seed in new uint[] { 1, 42, 9001 })
            {
                var field = new OrganicHexField(Layout, seed, jitter);
                var corners = new WorldPoint[6];
                foreach (HexCoord cell in Area(5))
                {
                    field.GetCorners(cell, corners);
                    for (int i = 0; i < 6; i++)
                    {
                        WorldPoint a = corners[i], b = corners[(i + 1) % 6], c = corners[(i + 2) % 6];
                        double cross = (b.X - a.X) * (c.Z - b.Z) - (b.Z - a.Z) * (c.X - b.X);
                        Assert.Less(cross, 0.0, $"{cell} köşe {(i + 1) % 6} dışbükey değil (tohum {seed})");
                        Assert.GreaterOrEqual(Distance(a, b), (1.0 - 2.0 * jitter) * Size - 1e-9, $"{cell} kenar {i}");
                    }
                    Assert.IsTrue(field.Contains(cell, Layout.CellToWorld(cell)), $"{cell} merkezi dışarıda");
                }
            }
        }

        [TestCase(0.0)]
        [TestCase(0.12)]
        [TestCase(0.2)]
        public void TryLocate_PointsInsideACell_FindThatCell(double jitter)
        {
            var field = new OrganicHexField(Layout, 31, jitter);
            var random = new System.Random(42);
            var corners = new WorldPoint[6];
            foreach (HexCoord cell in Area(3))
            {
                field.GetCorners(cell, corners);
                WorldPoint center = Layout.CellToWorld(cell);
                for (int k = 0; k < 10; k++)
                {
                    // Rastgele dilimde, kenara 1e-6'dan yakın olmayan rastgele iç nokta.
                    int slice = random.Next(6);
                    double u = random.NextDouble(), v = random.NextDouble();
                    if (u + v > 1) { u = 1 - u; v = 1 - v; }
                    u = 1e-4 + u * 0.999; v = 1e-4 + v * 0.999;
                    WorldPoint a = corners[slice], b = corners[(slice + 1) % 6];
                    double w = Math.Max(1e-4, 1 - u - v);
                    double sum = u + v + w;
                    var point = new WorldPoint((center.X * w + a.X * u + b.X * v) / sum, (center.Z * w + a.Z * u + b.Z * v) / sum);
                    Assert.IsTrue(field.TryLocate(point, out HexCoord found));
                    Assert.AreEqual(cell, found, $"nokta {point}");
                }
            }
        }

        [Test]
        public void TryLocate_PointOnSharedEdge_FindsOneOfTheTwoCells()
        {
            var field = new OrganicHexField(Layout, 17, 0.2);
            foreach (HexCoord cell in Area(2))
            {
                for (int edge = 0; edge < 6; edge++)
                {
                    WorldPoint a = field.Corner(cell, edge), b = field.Corner(cell, (edge + 1) % 6);
                    foreach (double t in new[] { 0.5, 0.123, 0.877 })
                    {
                        var point = new WorldPoint(a.X + (b.X - a.X) * t, a.Z + (b.Z - a.Z) * t);
                        Assert.IsTrue(field.TryLocate(point, out HexCoord found));
                        HexCoord other = cell.Neighbor((HexDirection)edge);
                        Assert.IsTrue(found == cell || found == other, $"{cell} kenar {edge}: {found}");
                        Assert.LessOrEqual(field.OutsideDistance(found, point), 1e-9);
                    }
                }
            }
        }

        [Test]
        public void TryLocate_RejectsNonFinite()
        {
            var field = new OrganicHexField(Layout, 1, 0.1);
            Assert.IsFalse(field.TryLocate(new WorldPoint(double.NaN, 0), out _));
        }

        [Test]
        public void Field_ValidatesArguments()
        {
            var field = new OrganicHexField(Layout, 1, 0.1);
            Assert.Throws<ArgumentOutOfRangeException>(() => OrganicHexField.KeyOf(HexCoord.Origin, 6));
            Assert.Throws<ArgumentOutOfRangeException>(() => OrganicHexField.KeyOf(HexCoord.Origin, -1));
            Assert.Throws<ArgumentException>(() => field.GetCorners(HexCoord.Origin, new WorldPoint[5]));
            Assert.Throws<ArgumentOutOfRangeException>(() => CellShape.Regular.Inset(-0.01f));
            Assert.Throws<ArgumentOutOfRangeException>(() => CellShape.Regular.Inset(0.5f));
            Assert.Throws<ArgumentOutOfRangeException>(() => CellShape.Regular.CornerBefore(6));
            // Yassı bir altıgen: dikey apotemi 0,26; 0,49 boşluk (0,42 içe öteleme) şekli ters çevirir.
            var flat = new Vector3[6];
            for (int i = 0; i < 6; i++)
            {
                Vector3 c = TileGeometry.CornerBefore(i, 1f);
                flat[i] = new Vector3(c.x, 0f, c.z * 0.3f);
            }
            CellShape squashed = CellShape.FromCorners(flat);
            Assert.DoesNotThrow(() => squashed.Inset(0.1f));
            Assert.Throws<InvalidOperationException>(() => squashed.Inset(0.49f), "Boşluk şekli bozacak kadar büyük");
        }

        [TestCase(0.12, 12.0)]
        [TestCase(0.2, 13.5)]
        public void PortDirection_StaysCloseToRuleDirection(double jitter, double maxDegrees)
        {
            // Oyuncu kenarın hangi komşuya baktığını karıştırmasın: kapı yönü kural yönünden en çok
            // asin(titreme / apotem) kadar sapar.
            foreach (uint seed in new uint[] { 1, 2, 3 })
            {
                var field = new OrganicHexField(Layout, seed, jitter);
                foreach (HexCoord cell in Area(4))
                {
                    CellShape shape = CellShape.FromField(field, cell);
                    for (int i = 0; i < 6; i++)
                    {
                        float degrees = Vector3.Angle(TileGeometry.EdgeDirection(i), shape.PortDirection(i));
                        Assert.LessOrEqual(degrees, maxDegrees, $"{cell} kenar {i} (tohum {seed})");
                    }
                }
            }
        }

        // ---------- Hücre şekli (görünüm) ----------

        [Test]
        public void RegularShape_MatchesTileGeometry_Exactly()
        {
            CellShape shape = CellShape.Regular;
            Assert.IsTrue(shape.IsRegular);
            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(TileGeometry.CornerBefore(i, 1f), shape.CornerBefore(i));
                Assert.AreEqual(TileGeometry.CornerAfter(i, 1f), shape.CornerAfter(i));
                Assert.AreEqual(TileGeometry.SliceAnchor(i, 1f), shape.SliceAnchor(i));
                Assert.AreEqual(TileGeometry.SliceInradius(1f), shape.SliceInradius(i));
                Assert.AreEqual(TileGeometry.EdgeDirection(i), shape.PortDirection(i));
                Assert.AreEqual(TileGeometry.Apothem(1f), shape.PortDistance(i));
            }
            CellShape inset = shape.Inset(0.05f);
            Assert.AreEqual(TileGeometry.CornerBefore(2, 0.95f), inset.CornerBefore(2));
        }

        [Test]
        public void OrganicFormulas_OnRegularCorners_AgreeWithTileGeometry()
        {
            // Genel (organik) formüller düzenli köşelerle beslenince düzenli formüllerle aynı sonucu vermeli.
            var corners = new Vector3[6];
            for (int i = 0; i < 6; i++)
            {
                corners[i] = TileGeometry.CornerBefore(i, 1f);
            }
            CellShape general = CellShape.FromCorners(corners);
            Assert.IsFalse(general.IsRegular);
            CellShape inset = general.Inset(0.05f);
            for (int i = 0; i < 6; i++)
            {
                AssertNear(TileGeometry.SliceAnchor(i, 1f), general.SliceAnchor(i), "çapa " + i);
                Assert.AreEqual(TileGeometry.SliceInradius(1f), general.SliceInradius(i), 1e-5f);
                Assert.AreEqual(TileGeometry.Apothem(1f), general.EdgeApothem(i), 1e-5f);
                AssertNear(TileGeometry.CornerBefore(i, 0.95f), inset.CornerBefore(i), "içe öteleme köşe " + i);
                AssertNear(TileGeometry.EdgeDirection(i) * TileGeometry.Apothem(0.95f), inset.Port(i), "kapı " + i);
            }
        }

        [Test]
        public void FromCorners_RejectsConcaveOrInvertedShapes()
        {
            var corners = new Vector3[6];
            for (int i = 0; i < 6; i++)
            {
                corners[i] = TileGeometry.CornerBefore(i, 1f);
            }
            var reversed = (Vector3[])corners.Clone();
            Array.Reverse(reversed);
            Assert.Throws<ArgumentException>(() => CellShape.FromCorners(reversed));
            var dented = (Vector3[])corners.Clone();
            dented[3] *= 0.3f;
            Assert.Throws<ArgumentException>(() => CellShape.FromCorners(dented));
            Assert.Throws<ArgumentException>(() => CellShape.FromCorners(new Vector3[5]));
        }

        [Test]
        public void Inset_KeepsEveryEdgeParallel_AtTheSameDistance()
        {
            var field = new OrganicHexField(Layout, 8, 0.2);
            const float gap = 0.05f;
            float expected = gap * Mathf.Sqrt(3f) / 2f;
            foreach (HexCoord cell in Area(2))
            {
                CellShape shape = CellShape.FromField(field, cell);
                CellShape inset = shape.Inset(gap);
                for (int i = 0; i < 6; i++)
                {
                    Assert.AreEqual(shape.EdgeApothem(i) - expected, inset.EdgeApothem(i), 1e-5f, $"{cell} kenar {i}");
                    Vector3 e1 = (shape.CornerAfter(i) - shape.CornerBefore(i)).normalized;
                    Vector3 e2 = (inset.CornerAfter(i) - inset.CornerBefore(i)).normalized;
                    Assert.AreEqual(1f, Vector3.Dot(e1, e2), 1e-5f, $"{cell} kenar {i} paralel değil");
                }
            }
        }

        [Test]
        public void NeighborPorts_FaceEachOther_AcrossTheGap()
        {
            // Hat sürekliliği: iki komşunun ortak kenardaki kapıları, kenar normali boyunca aynı doğrudadır ve
            // kenar orta noktasına eşit uzaklıktadır.
            var field = new OrganicHexField(Layout, 3, 0.16);
            const float gap = 0.05f;
            foreach (HexCoord cell in Area(2))
            {
                // A'nın yerel uzayında: büyük koordinatta float dünya konumu duyarlılık kaybetmesin.
                WorldPoint centerA = Layout.CellToWorld(cell);
                CellShape a = CellShape.FromField(field, cell).Inset(gap);
                for (int edge = 0; edge < 6; edge++)
                {
                    HexCoord other = cell.Neighbor((HexDirection)edge);
                    WorldPoint centerB = Layout.CellToWorld(other);
                    CellShape b = CellShape.FromField(field, other).Inset(gap);
                    Vector3 pa = a.Port(edge);
                    Vector3 pb = b.Port((edge + 3) % 6)
                        + new Vector3((float)(centerB.X - centerA.X), 0f, (float)(centerB.Z - centerA.Z));
                    WorldPoint m0 = field.Corner(cell, edge), m1 = field.Corner(cell, (edge + 1) % 6);
                    var mid = new Vector3((float)((m0.X + m1.X) / 2 - centerA.X), 0f, (float)((m0.Z + m1.Z) / 2 - centerA.Z));
                    AssertNear(mid, (pa + pb) * 0.5f, $"{cell} kenar {edge} orta");
                    var along = new Vector3((float)(m1.X - m0.X), 0f, (float)(m1.Z - m0.Z)).normalized;
                    Assert.AreEqual(0f, Vector3.Dot(pb - pa, along), 1e-4f, $"{cell} kenar {edge} kapılar kayık");
                }
            }
        }

        // ---------- Karo mesh'i ----------

        [Test]
        public void TileMesh_ZeroJitterField_EqualsTodaysMesh()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                var field = new OrganicHexField(Layout, 5, 0.0);
                foreach (string text in new[] { "CTSXBH", "CCCCCC", "HNHNHN", "CCTTSB", "HHCCCN" })
                {
                    Tile tile = TileText.Parse(text);
                    Mesh today = TileMeshBuilder.BuildMesh(tile, palette);
                    Mesh organic = TileMeshBuilder.BuildMesh(tile, palette, CellShape.FromField(field, new HexCoord(2, -1)));
                    try
                    {
                        CollectionAssert.AreEqual(today.vertices, organic.vertices, text);
                        CollectionAssert.AreEqual(today.triangles, organic.triangles, text);
                        CollectionAssert.AreEqual(today.uv, organic.uv, text);
                    }
                    finally
                    {
                        UnityEngine.Object.DestroyImmediate(today);
                        UnityEngine.Object.DestroyImmediate(organic);
                    }
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(palette);
            }
        }

        [Test]
        public void TileMesh_RegularPath_MatchesMeshBeforeOrganicChange()
        {
            // Organik değişiklikten önceki koddan (commit e3ca772) alınmış parmak izleri; hatlı karolarınki görsel turda (ray) bilerek yenilendi: düzenli yol bugünkü görünümü
            // birebir korumalı. Köşe sayısı ve üçgen hash'i tam, köşe toplamı float toleransıyla.
            var golden = new (string tile, int count, double sum, long triangles)[]
            {
                ("CTSXBH", 1212, 4665.4139244511771, -2852383795767056657), // ray (gözden geçirme C2)
                ("CCCCCC", 822, 1962.8316282462017, 5306935647749850860),
                ("HNHNHN", 288, 642.54886649390744, 2361029642327964833),
                ("CCTTSB", 1002, 1956.7506159502907, -3956822039867036474),
                ("HHCCCN", 996, 1013.7540981944487, 4161623964121512323),
                ("BBBBBH", 264, 336.476104111866, 7659772267094235029),
                ("XXXXNN", 150, -327.37941322886513, -6315863315191203428),
                ("TTTNNN", 90, 10.754071157042489, 8753649492371475710),
            };
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                foreach (var entry in golden)
                {
                    Mesh mesh = TileMeshBuilder.BuildMesh(TileText.Parse(entry.tile), palette);
                    try
                    {
                        Vector3[] v = mesh.vertices;
                        double sum = 0;
                        for (int k = 0; k < v.Length; k++)
                        {
                            sum += v[k].x * (k % 7 + 1) + v[k].y * (k % 5 + 1) * 3 + v[k].z * (k % 3 + 1) * 7;
                        }
                        long hash = 17;
                        unchecked
                        {
                            foreach (int index in mesh.triangles)
                            {
                                hash = hash * 31 + index;
                            }
                        }
                        Assert.AreEqual(entry.count, v.Length, entry.tile + " köşe sayısı");
                        Assert.AreEqual(entry.triangles, hash, entry.tile + " üçgenler");
                        Assert.AreEqual(entry.sum, sum, 1e-6, entry.tile + " köşeler");
                    }
                    finally
                    {
                        UnityEngine.Object.DestroyImmediate(mesh);
                    }
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(palette);
            }
        }

        [Test]
        public void TileMesh_OrganicShape_StaysInsideItsBody()
        {
            // Sınır boşluğu açılmış gövdedir: sembol, şerit ya da hale boşluğa taşmamalı.
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                foreach (uint seed in new uint[] { 11, 12, 13 })
                {
                    var field = new OrganicHexField(Layout, seed, OrganicHexField.MaxJitter);
                    foreach (HexCoord cell in Area(3))
                    {
                        CellShape shape = CellShape.FromField(field, cell);
                        CellShape body = shape.Inset(palette.Gap);
                        foreach (string text in new[] { "CTSXBH", "CCCCCC", "HNHNHN", "CCTTSB", "XXXBBH", "HHHHHH", "BHBHBH" })
                        {
                            Mesh mesh = TileMeshBuilder.BuildMesh(TileText.Parse(text), palette, shape);
                            try
                            {
                                foreach (Vector3 v in mesh.vertices)
                                {
                                    Assert.IsTrue(InsideRegion(body, 0, 6, v, 1e-4f), $"{cell} {text} (tohum {seed}): {v} gövde dışında");
                                }
                            }
                            finally
                            {
                                UnityEngine.Object.DestroyImmediate(mesh);
                            }
                        }
                    }
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(palette);
            }
        }

        [Test]
        public void TileMesh_OrganicBlockSymbol_StaysInsideItsOwnSlices()
        {
            // Çok dilimli blok sembolü, organik dilimler simetrik olmasa da kendi bloğunun dilimlerinden komşu
            // dilime taşmamalı. Karoda tek blok var, gerisi sembolsüz Nötr: kâğıt üstündeki her yükseltilmiş köşe o
            // sembolündür.
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                float surface = palette.Thickness + 1e-4f;
                foreach (uint seed in new uint[] { 21, 22, 23 })
                {
                    var field = new OrganicHexField(Layout, seed, OrganicHexField.MaxJitter);
                    foreach (HexCoord cell in Area(3))
                    {
                        CellShape body = CellShape.FromField(field, cell).Inset(palette.Gap);
                        for (int length = 1; length <= 5; length++)
                        {
                            for (int start = 0; start < 6; start++)
                            {
                                var edges = new char[6];
                                for (int i = 0; i < 6; i++)
                                {
                                    edges[i] = ((i - start + 6) % 6) < length ? 'T' : 'N';
                                }
                                Mesh mesh = TileMeshBuilder.BuildMesh(TileText.Parse(new string(edges)), palette,
                                    CellShape.FromField(field, cell));
                                try
                                {
                                    foreach (Vector3 v in mesh.vertices)
                                    {
                                        if (v.y > surface)
                                        {
                                            Assert.IsTrue(InsideRegion(body, start, length, v, 1e-4f),
                                                $"{cell} blok {start}+{length} (tohum {seed}): {v} kendi dilimleri dışında");
                                        }
                                    }
                                }
                                finally
                                {
                                    UnityEngine.Object.DestroyImmediate(mesh);
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(palette);
            }
        }

        // Nokta (XZ), merkez ile first'ten başlayan count dilimin bölgesinde mi. Altı dilim: tüm gövde. Dilim bölgesi,
        // dilimlerden birinin (merkez, köşe, köşe) üçgeninde olmaktır.
        private static bool InsideRegion(CellShape body, int first, int count, Vector3 point, float tolerance)
        {
            for (int k = 0; k < count; k++)
            {
                int i = (first + k) % 6;
                Vector3 a = body.CornerBefore(i), b = body.CornerAfter(i);
                if (RightOf(Vector3.zero, a, point) <= tolerance && RightOf(a, b, point) <= tolerance
                    && RightOf(b, Vector3.zero, point) <= tolerance)
                {
                    return true;
                }
            }
            return false;
        }

        // Saat yönündeki üçgende iç taraf ≤ 0; uzunlukla bölünmüş (dik uzaklık).
        private static float RightOf(Vector3 a, Vector3 b, Vector3 p)
        {
            Vector3 e = b - a;
            return (e.x * (p.z - a.z) - e.z * (p.x - a.x)) / e.magnitude;
        }

        private static void AssertNear(Vector3 expected, Vector3 actual, string message)
        {
            Assert.AreEqual(expected.x, actual.x, 1e-5f, message + " x");
            Assert.AreEqual(expected.y, actual.y, 1e-5f, message + " y");
            Assert.AreEqual(expected.z, actual.z, 1e-5f, message + " z");
        }
    }
}

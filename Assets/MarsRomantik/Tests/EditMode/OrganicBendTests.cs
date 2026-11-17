using System;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

using static MarsRomantik.Tests.EditMode.TestKit;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Organik-3: kıvrımlı kenarlar. Her kenarın orta noktası iki komşunun paylaştığı bir kaymayla kenar normali
    /// boyunca itilir; kenar iki parçalı olur. Kurallar (altı kenar, altı komşu) değişmez; kıvrım 0 iken bugünkü
    /// organik görünüm birebir kalır (OrganicHexTests'in parmak izleri).
    /// </summary>
    public class OrganicBendTests
    {
        private static readonly HexLayout Layout = new HexLayout(1.0);
        private const double Jitter = OrganicHexField.MaxJitter;
        private const double Bend = OrganicHexField.MaxBend;

        // ---------- Alan ----------

        [Test]
        public void EdgeMid_IsSharedByNeighbors_BitForBit()
        {
            var field = new OrganicHexField(Layout, 7, Jitter, Bend);
            foreach (HexCoord cell in Area(4))
            {
                for (int edge = 0; edge < 6; edge++)
                {
                    WorldPoint a = field.EdgeMid(cell, edge);
                    WorldPoint b = field.EdgeMid(cell.Neighbor((HexDirection)edge), (edge + 3) % 6);
                    Assert.IsTrue(a.X == b.X && a.Z == b.Z, $"{cell} kenar {edge}");
                }
            }
        }

        [Test]
        public void ZeroBend_MidIsChordMidpoint_AndCornersDoNotDependOnBend()
        {
            var straight = new OrganicHexField(Layout, 7, 0.15);
            var bent = new OrganicHexField(Layout, 7, 0.15, 0.06);
            foreach (HexCoord cell in Area(3))
            {
                for (int i = 0; i < 6; i++)
                {
                    WorldPoint a = straight.Corner(cell, i), b = straight.Corner(cell, (i + 1) % 6);
                    WorldPoint mid = straight.EdgeMid(cell, i);
                    Assert.AreEqual((a.X + b.X) / 2, mid.X, 1e-12);
                    Assert.AreEqual((a.Z + b.Z) / 2, mid.Z, 1e-12);
                    WorldPoint c = bent.Corner(cell, i);
                    Assert.IsTrue(a.X == c.X && a.Z == c.Z, "Kıvrım köşeleri değiştirmemeli");
                }
            }
            Assert.IsFalse(new OrganicHexField(Layout, 1, 0.0).IsOrganic);
            Assert.IsTrue(new OrganicHexField(Layout, 1, 0.0, 0.05).IsOrganic);
        }

        [Test]
        public void EdgeMid_Displacement_IsBounded_AndGoesBothWays()
        {
            var field = new OrganicHexField(Layout, 11, 0.15, 0.08);
            int outward = 0, inward = 0;
            foreach (HexCoord cell in Area(4))
            {
                for (int i = 0; i < 6; i++)
                {
                    WorldPoint a = field.Corner(cell, i), b = field.Corner(cell, (i + 1) % 6);
                    WorldPoint mid = field.EdgeMid(cell, i);
                    double ex = b.X - a.X, ez = b.Z - a.Z, length = Math.Sqrt(ex * ex + ez * ez);
                    double dx = mid.X - (a.X + b.X) / 2, dz = mid.Z - (a.Z + b.Z) / 2;
                    double along = (dx * ex + dz * ez) / length;
                    double normal = (-dx * ez + dz * ex) / length; // dışa bakan normal (−ez, ex)
                    Assert.AreEqual(0.0, along, 1e-9, "Kayma kenar boyunca değil, normal boyunca");
                    Assert.LessOrEqual(Math.Abs(normal), 0.08 + 1e-12);
                    if (normal > 0.02) outward++;
                    if (normal < -0.02) inward++;
                }
            }
            Assert.Greater(outward, 20);
            Assert.Greater(inward, 20);
        }

        [Test]
        public void Field_RejectsBadBend()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrganicHexField(Layout, 0, 0.1, -0.01));
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrganicHexField(Layout, 0, 0.1, Bend + 0.01));
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrganicHexField(Layout, 0, 0.1, double.NaN));
            var field = new OrganicHexField(Layout, 0, 0.1, 0.05);
            Assert.Throws<ArgumentOutOfRangeException>(() => field.EdgeMid(HexCoord.Origin, 6));
            Assert.Throws<ArgumentOutOfRangeException>(() => field.OutlinePoint(HexCoord.Origin, 12));
            Assert.Throws<ArgumentOutOfRangeException>(() => OrganicHexField.EdgeUnit(HexCoord.Origin, 3, 0));
        }

        [Test]
        public void TryLocate_PointsInsideABentCell_FindThatCell()
        {
            var field = new OrganicHexField(Layout, 31, Jitter, Bend);
            var random = new System.Random(42);
            foreach (HexCoord cell in Area(3))
            {
                WorldPoint center = Layout.CellToWorld(cell);
                for (int n = 0; n < 24; n++)
                {
                    // Rastgele sınır parçasının (merkez, p_k, p_k+1) üçgeninde, kenarlara değmeyen nokta.
                    int k = random.Next(12);
                    WorldPoint a = field.OutlinePoint(cell, k), b = field.OutlinePoint(cell, (k + 1) % 12);
                    double u = random.NextDouble(), v = random.NextDouble();
                    if (u + v > 1) { u = 1 - u; v = 1 - v; }
                    u = 1e-4 + u * 0.998; v = 1e-4 + v * 0.998;
                    double w = Math.Max(1e-4, 1 - u - v);
                    double sum = u + v + w;
                    var point = new WorldPoint((center.X * w + a.X * u + b.X * v) / sum, (center.Z * w + a.Z * u + b.Z * v) / sum);
                    Assert.IsTrue(field.Contains(cell, point), $"{cell} nokta {point} kendi hücresinde değil");
                    Assert.IsTrue(field.TryLocate(point, out HexCoord found));
                    Assert.AreEqual(cell, found, $"nokta {point}");
                }
            }
        }

        [Test]
        public void TryLocate_PointOnBentSharedEdge_FindsOneOfTheTwoCells()
        {
            var field = new OrganicHexField(Layout, 17, Jitter, Bend);
            foreach (HexCoord cell in Area(2))
            {
                for (int edge = 0; edge < 6; edge++)
                {
                    WorldPoint a = field.Corner(cell, edge), m = field.EdgeMid(cell, edge);
                    foreach (double t in new[] { 0.3, 0.77 })
                    {
                        var point = new WorldPoint(a.X + (m.X - a.X) * t, a.Z + (m.Z - a.Z) * t);
                        Assert.IsTrue(field.TryLocate(point, out HexCoord found));
                        HexCoord other = cell.Neighbor((HexDirection)edge);
                        Assert.IsTrue(found == cell || found == other, $"{cell} kenar {edge}: {found}");
                        Assert.LessOrEqual(field.OutsideDistance(found, point), 1e-9);
                    }
                }
            }
        }

        [Test]
        public void TryPick_JustOutsideABentEdge_SnapsToThatCell()
        {
            var map = new HexMap();
            map.TryPlace(new HexCoord(1, 0), TileText.Parse("CCXNNT"));
            map.TryPlace(new HexCoord(0, 1), TileText.Parse("CCXNNT"));
            var field = new OrganicHexField(Layout, 4, Jitter, Bend);
            int checkedEdges = 0;
            foreach (HexCoord cell in map.GetFrontierSorted())
            {
                for (int edge = 0; edge < 6; edge++)
                {
                    if (!map.TryGetTile(cell.Neighbor((HexDirection)edge), out _))
                    {
                        continue;
                    }
                    // Kıvrım noktasının hemen dışında (iki parçanın normallerinin ortası boyunca).
                    WorldPoint center = Layout.CellToWorld(cell);
                    WorldPoint m = field.EdgeMid(cell, edge);
                    double dx = m.X - center.X, dz = m.Z - center.Z, length = Math.Sqrt(dx * dx + dz * dz);
                    var point = new WorldPoint(m.X + dx / length * 1e-3, m.Z + dz / length * 1e-3);
                    Assert.Greater(field.OutsideDistance(cell, point), 0.0, "nokta hücrenin dışında olmalı");
                    Assert.IsTrue(FrontierPicker.TryPick(map, field, point, 1.25, out HexCoord picked));
                    Assert.AreEqual(cell, picked, $"{cell} kenar {edge}");
                    checkedEdges++;
                }
            }
            Assert.Greater(checkedEdges, 3);
        }

        // ---------- Hücre şekli ----------

        [Test]
        public void Shapes_BentOnlyWhenFieldBends()
        {
            Assert.AreEqual(2, CellShape.Regular.EdgePointCount);
            Assert.IsFalse(CellShape.FromField(new OrganicHexField(Layout, 3, 0.15), HexCoord.Origin).IsBent);
            CellShape shape = CellShape.FromField(new OrganicHexField(Layout, 3, 0.15, 0.06), HexCoord.Origin);
            Assert.IsTrue(shape.IsBent);
            Assert.AreEqual(3, shape.EdgePointCount);
            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(shape.EdgePoint(i, 1), shape.Port(i), "Kapı kıvrım noktası");
                Assert.AreEqual(shape.CornerBefore(i), shape.PointAlongEdge(i, 0f));
                Assert.AreEqual(shape.Port(i), shape.PointAlongEdge(i, 0.5f));
                AssertNear(shape.CornerAfter(i), shape.PointAlongEdge(i, 1f), "kenar sonu");
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => shape.EdgePoint(0, 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => CellShape.Regular.EdgePoint(0, 2));
        }

        [Test]
        public void FromOutline_RejectsShapesNotStarShapedFromCenter()
        {
            var corners = new Vector3[6];
            var mids = new Vector3[6];
            for (int i = 0; i < 6; i++)
            {
                corners[i] = TileGeometry.CornerBefore(i, 1f);
                mids[i] = (TileGeometry.CornerBefore(i, 1f) + TileGeometry.CornerAfter(i, 1f)) * 0.5f;
            }
            Assert.DoesNotThrow(() => CellShape.FromOutline(corners, mids));
            var behind = (Vector3[])mids.Clone();
            behind[2] = -behind[2]; // orta nokta merkezin arkasına geçti
            Assert.Throws<ArgumentException>(() => CellShape.FromOutline(corners, behind));
            Assert.Throws<ArgumentException>(() => CellShape.FromOutline(corners, new Vector3[5]));
        }

        [Test]
        public void StraightOutline_AgreesWithCornerShape()
        {
            // Düz orta noktalı (kıvrımsız) 12 noktalı şekil, 6 köşeli şekille aynı boşluklu şekli vermeli.
            var field = new OrganicHexField(Layout, 8, 0.15);
            foreach (HexCoord cell in Area(2))
            {
                CellShape plain = CellShape.FromField(field, cell);
                var corners = new Vector3[6];
                var mids = new Vector3[6];
                plain.CopyCorners(corners);
                for (int i = 0; i < 6; i++)
                {
                    mids[i] = plain.Port(i);
                }
                CellShape outline = CellShape.FromOutline(corners, mids);
                CellShape a = plain.Inset(0.05f), b = outline.Inset(0.05f);
                for (int i = 0; i < 6; i++)
                {
                    AssertNear(a.CornerBefore(i), b.CornerBefore(i), $"{cell} köşe {i}");
                    AssertNear(a.Port(i), b.Port(i), $"{cell} kapı {i}");
                    Assert.AreEqual(a.EdgeApothem(i), b.EdgeApothem(i), 1e-4f);
                }
            }
        }

        [Test]
        public void BentShapes_SurviveEveryRadiusTheViewUses()
        {
            foreach (uint seed in new uint[] { 1, 2, 3, 4 })
            {
                var field = new OrganicHexField(Layout, seed, Jitter, Bend);
                foreach (HexCoord cell in Area(6))
                {
                    CellShape shape = CellShape.FromField(field, cell);
                    CellShape body = shape.Inset(0.1f);
                    Assert.DoesNotThrow(() => body.WithRadius(0.95f), $"{cell} koyu kenar (tohum {seed})");
                    foreach (float radius in new[] { 0.9f * 0.8f, 0.9f * 0.84f, 0.925f, 1.075f })
                    {
                        Assert.DoesNotThrow(() => shape.WithRadius(radius), $"{cell} r={radius} (tohum {seed})");
                    }
                }
            }
        }

        [Test]
        public void DefaultSettings_NeverNeedTheStraightFallback()
        {
            // Konsey (Organik-3): geniş tarama. Varsayılan ayarlarda (titreme 0,15, kıvrım 0,06) kıvrımlı öteleme hiç
            // bozulmamalı; en uç ayarlarda bozulursa kıvrımsız şekle geri düşülür, hata fırlatılmaz.
            float[] radii = { 0.95f, 0.9f * 0.8f, 0.9f * 0.84f, 0.95f * 0.84f, 0.95f * 0.92f, 0.925f, 1.075f };
            int fallbacks = 0;
            for (uint seed = 1; seed <= 12; seed++)
            {
                var standard = new OrganicHexField(Layout, seed, 0.15, 0.06);
                var extreme = new OrganicHexField(Layout, seed, Jitter, Bend);
                foreach (HexCoord cell in Area(20))
                {
                    CellShape shape = CellShape.FromField(standard, cell);
                    CellShape body = shape.Inset(0.05f);
                    Assert.IsTrue(body.TryWithRadius(0.95f, out _), $"{cell} koyu kenar (tohum {seed})");
                    foreach (float radius in radii)
                    {
                        Assert.IsTrue(shape.TryWithRadius(radius, out _), $"{cell} r={radius} (tohum {seed})");
                    }
                    CellShape wild = CellShape.FromField(extreme, cell);
                    foreach (float radius in radii)
                    {
                        if (!wild.TryWithRadius(radius, out _))
                        {
                            fallbacks++;
                        }
                        Assert.DoesNotThrow(() => wild.WithRadius(radius), $"{cell} r={radius} uç ayar (tohum {seed})");
                    }
                }
            }
            TestContext.WriteLine("Uç ayarda kıvrımsız geri düşüş: " + fallbacks);
        }

        [Test]
        public void Inset_MovesEverySegmentInward_ByTheSameDistance()
        {
            var field = new OrganicHexField(Layout, 8, Jitter, Bend);
            const float gap = 0.05f;
            float expected = gap * Mathf.Sqrt(3f) / 2f;
            foreach (HexCoord cell in Area(2))
            {
                CellShape shape = CellShape.FromField(field, cell);
                CellShape inset = shape.Inset(gap);
                for (int i = 0; i < 6; i++)
                {
                    for (int s = 0; s < 2; s++)
                    {
                        Vector3 a = shape.EdgePoint(i, s), b = shape.EdgePoint(i, s + 1);
                        Vector3 c = inset.EdgePoint(i, s), d = inset.EdgePoint(i, s + 1);
                        Vector3 e = (b - a).normalized;
                        Assert.AreEqual(1f, Vector3.Dot(e, (d - c).normalized), 1e-4f, $"{cell} kenar {i}.{s} paralel değil");
                        float shift = (e.x * (c.z - a.z) - e.z * (c.x - a.x)); // içe: sağ taraf, negatif
                        Assert.AreEqual(-expected, shift, 1e-5f, $"{cell} kenar {i}.{s}");
                    }
                }
            }
        }

        [Test]
        public void BentNeighborPorts_FaceEachOther_AcrossTheGap()
        {
            var field = new OrganicHexField(Layout, 3, 0.16, 0.08);
            const float gap = 0.05f;
            foreach (HexCoord cell in Area(2))
            {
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
                    WorldPoint m = field.EdgeMid(cell, edge);
                    var mid = new Vector3((float)(m.X - centerA.X), 0f, (float)(m.Z - centerA.Z));
                    AssertNear(mid, (pa + pb) * 0.5f, $"{cell} kenar {edge} orta");
                }
            }
        }

        // ---------- Mesh'ler ----------

        [Test]
        public void BentTileMeshes_StayInsideTheBody()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                foreach (uint seed in new uint[] { 5, 6 })
                {
                    var field = new OrganicHexField(Layout, seed, Jitter, Bend);
                    foreach (HexCoord cell in Area(3))
                    {
                        CellShape shape = CellShape.FromField(field, cell);
                        CellShape body = shape.Inset(palette.Gap);
                        foreach (string text in new[] { "CTSXBH", "CCCCCC", "TTTNNN", "BBBBBH", "HHCCCN", "HNHNHN", "HHHNNN", "XXXXNN" })
                        {
                            Mesh mesh = TileMeshBuilder.BuildMesh(TileText.Parse(text), palette, shape);
                            try
                            {
                                Vector3[] vertices = mesh.vertices;
                                foreach (Vector3 v in vertices)
                                {
                                    Assert.LessOrEqual(SignedOutside(body, v), 1e-4f, $"{cell} {text} (tohum {seed}): {v}");
                                }
                                // İçbükey hücrede iki iç nokta arasındaki kenar çentikten taşabilir: üçgen kenarlarının
                                // ortası da gövdede olmalı (konsey).
                                int[] triangles = mesh.triangles;
                                for (int k = 0; k < triangles.Length; k += 3)
                                {
                                    for (int e = 0; e < 3; e++)
                                    {
                                        Vector3 m = (vertices[triangles[k + e]] + vertices[triangles[k + (e + 1) % 3]]) * 0.5f;
                                        Assert.LessOrEqual(SignedOutside(body, m), 1e-4f, $"{cell} {text} kenar ortası {m}");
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
            finally
            {
                UnityEngine.Object.DestroyImmediate(palette);
            }
        }

        [Test]
        public void BentOverlays_FollowTheCellShape()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            var all = new[] { EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match };
            try
            {
                var field = new OrganicHexField(Layout, 9, Jitter, Bend);
                foreach (HexCoord cell in Area(3))
                {
                    CellShape shape = CellShape.FromField(field, cell);
                    CellShape body = shape.Inset(palette.Gap);
                    foreach (Mesh ring in new[] { OverlayMeshBuilder.BuildFrontierMarkerMesh(palette, shape),
                                 OverlayMeshBuilder.BuildBlockedMarkerMesh(palette, shape) })
                    {
                        foreach (Vector3 v in ring.vertices)
                        {
                            Assert.LessOrEqual(SignedOutside(body, v), 1e-4f, $"{cell} halka {v}");
                        }
                        UnityEngine.Object.DestroyImmediate(ring);
                    }
                    Mesh energy = OverlayMeshBuilder.BuildEnergyMesh(palette, 63, shape);
                    foreach (Vector3 v in energy.vertices)
                    {
                        Assert.LessOrEqual(SignedOutside(body, v), 0.006f, $"{cell} enerji {v}");
                    }
                    UnityEngine.Object.DestroyImmediate(energy);
                    Mesh glow = OverlayMeshBuilder.BuildEdgeGlowMesh(palette, all, 0.3f, shape);
                    foreach (Vector3 v in glow.vertices)
                    {
                        // Bant yarı genişliği 0,075 · √3/2; köşedeki gönye ucu sınıra (Öklid) 1/sin(iç açının yarısı)
                        // kat uzaktır, en büyük titremedeki dar köşede ≈ 1,55'e çıkar.
                        Assert.LessOrEqual(Mathf.Abs(SignedOutside(shape, v)), 0.075f * 0.8661f * 1.6f + 1e-4f, $"{cell} ışıldama {v}");
                    }
                    UnityEngine.Object.DestroyImmediate(glow);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(palette);
            }
        }

        // ---------- Yardımcılar ----------

        // Noktanın (XZ) şeklin 12 parçalı sınırına göre işaretli uzaklığı: içerideyse ≤ 0.
        private static float SignedOutside(CellShape shape, Vector3 p)
        {
            bool inside = false;
            float nearest = float.MaxValue;
            for (int i = 0; i < 6; i++)
            {
                for (int s = 0; s + 1 < shape.EdgePointCount; s++)
                {
                    Vector3 a = shape.EdgePoint(i, s), b = shape.EdgePoint(i, s + 1);
                    if ((a.z > p.z) != (b.z > p.z) && p.x < a.x + (p.z - a.z) * (b.x - a.x) / (b.z - a.z))
                    {
                        inside = !inside;
                    }
                    Vector3 ab = b - a;
                    float t = Mathf.Clamp01(((p.x - a.x) * ab.x + (p.z - a.z) * ab.z) / (ab.x * ab.x + ab.z * ab.z));
                    float dx = p.x - (a.x + ab.x * t), dz = p.z - (a.z + ab.z * t);
                    nearest = Mathf.Min(nearest, Mathf.Sqrt(dx * dx + dz * dz));
                }
            }
            return inside ? -nearest : nearest;
        }

        private static void AssertNear(Vector3 expected, Vector3 actual, string message)
        {
            Assert.AreEqual(expected.x, actual.x, 1e-5f, message + " x");
            Assert.AreEqual(expected.z, actual.z, 1e-5f, message + " z");
        }
    }
}

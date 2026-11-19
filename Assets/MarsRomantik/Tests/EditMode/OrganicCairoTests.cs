using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;
using static MarsRomantik.Tests.EditMode.TestKit;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Organik Kahire alanı (köşe titretme + kenar kıvrımı; Ege'nin kararı 2026-11-19: organik büküm Kahire'ye uyarlandı).
    /// Altıgene özgü köşe sahibi tabloları yerine kanonik köşe anahtarı (CornerKey) kullanılır; değişmezler aynıdır: komşular
    /// köşeyi ve kenar ortasını bit düzeyinde aynı görür, kayma sınırlıdır, nokta doğru hücreye düşer, şekiller ve mesh'ler
    /// geçerlidir.
    /// </summary>
    public class OrganicCairoTests
    {
        private static readonly CellLayout Layout = new CellLayout(1.0);

        private static OrganicField Field(uint seed = 7, double jitter = OrganicField.MaxJitter, double bend = 0.0) =>
            new OrganicField(Layout, seed, jitter, bend);

        private static IEnumerable<CellCoord> Cells(int radius = 4) => Area(radius);

        private static double Distance(WorldPoint a, WorldPoint b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Z - b.Z) * (a.Z - b.Z));

        // ---------- Köşeler ----------

        [Test]
        public void KeyOf_RegularPosition_IsTheLayoutCorner()
        {
            var field = Field(jitter: 0.0);
            foreach (CellCoord cell in Cells())
            {
                for (int i = 0; i < 5; i++)
                {
                    WorldPoint expected = Layout.Corner(cell, i);
                    WorldPoint actual = field.RegularCorner(OrganicField.KeyOf(cell, i));
                    Assert.AreEqual(expected.X, actual.X, 1e-9, cell + " köşe " + i);
                    Assert.AreEqual(expected.Z, actual.Z, 1e-9, cell + " köşe " + i);
                }
            }
        }

        [Test]
        public void NeighborCells_SeeSharedCornersAndEdgeMids_BitForBit()
        {
            foreach (double bend in new[] { 0.0, OrganicField.MaxBend })
            {
                var field = Field(bend: bend);
                foreach (CellCoord cell in Cells())
                {
                    for (int e = 0; e < 5; e++)
                    {
                        CellCoord neighbor = cell.Neighbor((CellEdge)e);
                        int back = Back(e);
                        WorldPoint a = field.Corner(cell, e), b = field.Corner(neighbor, (back + 1) % 5);
                        Assert.IsTrue(a.X == b.X && a.Z == b.Z, cell + " kenar " + e + " başı");
                        WorldPoint c = field.Corner(cell, (e + 1) % 5), d = field.Corner(neighbor, back);
                        Assert.IsTrue(c.X == d.X && c.Z == d.Z, cell + " kenar " + e + " sonu");
                        WorldPoint m = field.EdgeMid(cell, e), n = field.EdgeMid(neighbor, back);
                        Assert.IsTrue(m.X == n.X && m.Z == n.Z, cell + " kenar " + e + " ortası");
                    }
                }
            }
        }

        [Test]
        public void CornerShift_StaysInsideTheDisk_ZeroJitterIsRegular()
        {
            var field = Field(jitter: 0.15);
            var zero = Field(jitter: 0.0);
            double largest = 0;
            foreach (CellCoord cell in Cells())
            {
                for (int i = 0; i < 5; i++)
                {
                    double shift = Distance(field.Corner(cell, i), Layout.Corner(cell, i));
                    Assert.LessOrEqual(shift, 0.15 + 1e-9);
                    largest = Math.Max(largest, shift);
                    WorldPoint exact = zero.Corner(cell, i), regular = Layout.Corner(cell, i);
                    Assert.AreEqual(regular.X, exact.X, 1e-12);
                    Assert.AreEqual(regular.Z, exact.Z, 1e-12);
                }
            }
            Assert.Greater(largest, 0.1, "Kayma diski kullanılıyor.");
        }

        [Test]
        public void EdgeMid_ZeroBendIsTheChordMidpoint_AndBendIsBounded_BothWays()
        {
            var straight = Field(bend: 0.0);
            var bent = Field(bend: OrganicField.MaxBend);
            bool outward = false, inward = false;
            foreach (CellCoord cell in Cells())
            {
                for (int e = 0; e < 5; e++)
                {
                    WorldPoint a = straight.Corner(cell, e), b = straight.Corner(cell, (e + 1) % 5), mid = straight.EdgeMid(cell, e);
                    Assert.AreEqual((a.X + b.X) / 2, mid.X, 1e-12);
                    Assert.AreEqual((a.Z + b.Z) / 2, mid.Z, 1e-12);
                    WorldPoint moved = bent.EdgeMid(cell, e);
                    double shift = Distance(moved, mid);
                    Assert.LessOrEqual(shift, OrganicField.MaxBend + 1e-9);
                    WorldPoint center = Layout.CellToWorld(cell);
                    double side = Distance(moved, center) - Distance(mid, center);
                    outward |= side > 0.01;
                    inward |= side < -0.01;
                }
            }
            Assert.IsTrue(outward && inward, "Kıvrım iki yöne de gider.");
        }

        [Test]
        public void Field_ValidatesArguments_AndSeedsMatter()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrganicField(Layout, 1, -0.1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrganicField(Layout, 1, OrganicField.MaxJitter + 0.01));
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrganicField(Layout, 1, 0.1, OrganicField.MaxBend + 0.01));
            Assert.Throws<ArgumentException>(() => new OrganicField(default, 1, 0.1));
            Assert.Throws<ArgumentOutOfRangeException>(() => OrganicField.KeyOf(CellCoord.Origin, 5));
            WorldPoint a = Field(seed: 1).Corner(CellCoord.Origin, 0), b = Field(seed: 2).Corner(CellCoord.Origin, 0);
            Assert.IsFalse(a.X == b.X && a.Z == b.Z, "Farklı tohum farklı şekil.");
            WorldPoint c = Field(seed: 1).Corner(CellCoord.Origin, 0);
            Assert.IsTrue(a.X == c.X && a.Z == c.Z, "Aynı tohum aynı şekil.");
            Assert.AreNotEqual(OrganicField.DeriveSeed(1), OrganicField.DeriveSeed(2));
        }

        // ---------- Nokta bulma ----------

        [Test]
        public void TryLocate_PointsInsideACell_FindThatCell_AtTheExtremes()
        {
            foreach (double bend in new[] { 0.0, OrganicField.MaxBend })
            {
                var field = Field(seed: 3, bend: bend);
                foreach (CellCoord cell in Cells(3))
                {
                    WorldPoint center = Layout.CellToWorld(cell);
                    Assert.IsTrue(field.TryLocate(center, out CellCoord found));
                    Assert.AreEqual(cell, found, "Merkez");
                    for (int i = 0; i < 5; i++)
                    {
                        // Merkezle (titretilmiş) köşe arasında %70: kıvrım ve titreme bunu başka hücreye taşıyamaz.
                        WorldPoint corner = field.Corner(cell, i);
                        var p = new WorldPoint(center.X + (corner.X - center.X) * 0.7, center.Z + (corner.Z - center.Z) * 0.7);
                        if (field.Contains(cell, p))
                        {
                            Assert.IsTrue(field.TryLocate(p, out found));
                            Assert.AreEqual(cell, found, cell + " köşe " + i);
                        }
                    }
                }
            }
            Assert.IsFalse(Field().TryLocate(new WorldPoint(double.NaN, 0), out _));
        }

        [Test]
        public void TryLocate_PointOnASharedEdge_FindsOneOfTheTwoCells()
        {
            var field = Field(seed: 5, bend: OrganicField.MaxBend);
            foreach (CellCoord cell in Cells(2))
            {
                for (int e = 0; e < 5; e++)
                {
                    WorldPoint mid = field.EdgeMid(cell, e);
                    Assert.IsTrue(field.TryLocate(mid, out CellCoord found));
                    Assert.IsTrue(found == cell || found == cell.Neighbor((CellEdge)e), cell + " kenar " + e + " → " + found);
                }
            }
        }

        [Test]
        public void TryPick_OverAnOccupiedCell_SnapsToAFrontierCell()
        {
            var map = new CellMap();
            var field = Field(seed: 9, bend: 0.07);
            Assert.IsTrue(FrontierPicker.TryPick(map, field, new WorldPoint(0.0, 0.0), 2.0, out CellCoord picked));
            Assert.IsTrue(map.IsFrontier(picked));
            CellCoord inside = CellCoord.Origin.Neighbor(CellEdge.LowerRight);
            Assert.IsTrue(FrontierPicker.TryPick(map, field, Layout.CellToWorld(inside), 2.0, out picked));
            Assert.AreEqual(inside, picked, "Görünen hücre seçilen hücredir.");
        }

        // ---------- Şekiller ----------

        [Test]
        public void RegularShape_IsTheOrientedPentagon()
        {
            for (int k = 0; k < 4; k++)
            {
                CellShape shape = CellShape.RegularFor(k);
                Assert.IsTrue(shape.IsRegular);
                for (int i = 0; i < 5; i++)
                {
                    WorldPoint p = CellLayout.LocalCorner(k, i);
                    Vector3 c = shape.CornerBefore(i);
                    Assert.AreEqual((float)p.X, c.x, 1e-5f);
                    Assert.AreEqual((float)p.Z, c.z, 1e-5f);
                }
            }
            var field = Field(jitter: 0.0);
            CellCoord cell = new CellCoord(1, 2, 3);
            Assert.AreEqual(3, CellShape.FromField(field, cell).Orientation, "Organik olmayan alanda hücrenin düzenli beşgeni.");
        }

        [Test]
        public void Shapes_AreValid_AndSurviveEveryRadiusTheViewUses()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                foreach (double bend in new[] { 0.0, 0.07, OrganicField.MaxBend })
                {
                    var field = Field(seed: 11, jitter: 0.15, bend: bend);
                    foreach (CellCoord cell in Cells())
                    {
                        CellShape shape = CellShape.FromField(field, cell); // geçersizse fırlatır
                        Assert.AreEqual(bend > 0.0, shape.IsBent);
                        shape.Inset(palette.Gap);
                        foreach (float radius in new[] { 0.84f, 0.9f, 0.92f, 0.95f, 1.05f, 1.075f })
                        {
                            shape.WithRadius(radius);
                        }
                        if (bend <= 0.07)
                        {
                            Assert.IsTrue(shape.TryWithRadius(1f - palette.Gap, out _), cell + ": varsayılan ayarda düz şekle düşülmez.");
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
        public void NeighborPorts_MeetOnTheSharedEdge()
        {
            foreach (double bend in new[] { 0.0, 0.07 })
            {
                var field = Field(seed: 13, jitter: 0.15, bend: bend);
                foreach (CellCoord cell in Cells(2))
                {
                    CellShape a = CellShape.FromField(field, cell);
                    WorldPoint ca = Layout.CellToWorld(cell);
                    for (int e = 0; e < 5; e++)
                    {
                        CellCoord neighbor = cell.Neighbor((CellEdge)e);
                        CellShape b = CellShape.FromField(field, neighbor);
                        WorldPoint cb = Layout.CellToWorld(neighbor);
                        Vector3 pa = a.Port(e), pb = b.Port(Back(e));
                        Assert.AreEqual(ca.X + pa.x, cb.X + pb.x, 1e-4, cell + " kenar " + e);
                        Assert.AreEqual(ca.Z + pa.z, cb.Z + pb.z, 1e-4, cell + " kenar " + e);
                    }
                }
            }
        }

        // ---------- Mesh ----------

        [Test]
        public void TileMesh_StaysInsideTheCellOutline()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            var random = new Core.Play.SeededRandom(17);
            try
            {
                foreach (double bend in new[] { 0.0, 0.07 })
                {
                    var field = Field(seed: 19, jitter: 0.15, bend: bend);
                    foreach (CellCoord cell in Cells(2))
                    {
                        CellShape shape = CellShape.FromField(field, cell);
                        Tile tile = Core.Play.TileGenerator.Generate(random, Core.Play.GameConfig.Default);
                        Mesh mesh = TileMeshBuilder.BuildMesh(tile, palette, shape);
                        try
                        {
                            foreach (Vector3 v in mesh.vertices)
                            {
                                Assert.IsTrue(InsideOutline(shape, v, 2e-3f), cell + " " + tile + ": " + v + " hücrenin dışında");
                            }
                        }
                        finally
                        {
                            UnityEngine.Object.DestroyImmediate(mesh);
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
        public void TileMesh_EachSymbolStaysInItsOwnSlice()
        {
            // Kenar başına sembol: tek kenarı sembollü karoda yükseltilmiş her köşe o kenarın dilimindedir.
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                float surface = palette.Thickness + 0.003f; // semboller (hale +0,004) sayılır
                float divider = TileMeshBuilder.DividerHeight(palette);
                var field = Field(seed: 23, jitter: 0.15, bend: 0.07);
                foreach (CellCoord cell in Cells(2))
                {
                    CellShape shape = CellShape.FromField(field, cell);
                    for (int edge = 0; edge < 5; edge++)
                    {
                        Mesh mesh = TileMeshBuilder.BuildMesh(T(Only('T', edge)), palette, shape);
                        try
                        {
                            foreach (Vector3 v in mesh.vertices)
                            {
                                if (v.y > surface && Mathf.Abs(v.y - divider) > 1e-5f)
                                {
                                    Assert.IsTrue(InSlice(shape, edge, v, 2e-3f), cell + " kenar " + edge + ": " + v);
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
            finally
            {
                UnityEngine.Object.DestroyImmediate(palette);
            }
        }

        // Nokta (XZ), şeklin dış sınırının içinde mi (pay kadar dışarıyı da kabul eder).
        private static bool InsideOutline(CellShape shape, Vector3 point, float slack)
        {
            var outline = new List<Vector2>();
            for (int e = 0; e < 5; e++)
            {
                for (int k = 0; k + 1 < shape.EdgePointCount; k++)
                {
                    Vector3 p = shape.EdgePoint(e, k);
                    outline.Add(new Vector2(p.x, p.z));
                }
            }
            var q = new Vector2(point.x, point.z);
            bool inside = false;
            for (int i = 0, j = outline.Count - 1; i < outline.Count; j = i++)
            {
                if ((outline[i].y > q.y) != (outline[j].y > q.y)
                    && q.x < (outline[j].x - outline[i].x) * (q.y - outline[i].y) / (outline[j].y - outline[i].y) + outline[i].x)
                {
                    inside = !inside;
                }
            }
            if (inside)
            {
                return true;
            }
            for (int i = 0, j = outline.Count - 1; i < outline.Count; j = i++)
            {
                if (SegmentDistance(q, outline[j], outline[i]) <= slack)
                {
                    return true;
                }
            }
            return false;
        }

        // Nokta, merkez ile kenarın (kıvrımlı) sınırının oluşturduğu dilim çokgeninde mi.
        private static bool InSlice(CellShape shape, int edge, Vector3 point, float slack)
        {
            var polygon = new List<Vector2> { Vector2.zero };
            for (int k = 0; k < shape.EdgePointCount; k++)
            {
                Vector3 p = shape.EdgePoint(edge, k);
                polygon.Add(new Vector2(p.x, p.z));
            }
            var q = new Vector2(point.x, point.z);
            bool inside = false;
            for (int i = 0, j = polygon.Count - 1; i < polygon.Count; j = i++)
            {
                if ((polygon[i].y > q.y) != (polygon[j].y > q.y)
                    && q.x < (polygon[j].x - polygon[i].x) * (q.y - polygon[i].y) / (polygon[j].y - polygon[i].y) + polygon[i].x)
                {
                    inside = !inside;
                }
            }
            if (inside)
            {
                return true;
            }
            for (int i = 0, j = polygon.Count - 1; i < polygon.Count; j = i++)
            {
                if (SegmentDistance(q, polygon[j], polygon[i]) <= slack)
                {
                    return true;
                }
            }
            return false;
        }

        private static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Vector2.Dot(ab, ab));
            return (p - (a + ab * t)).magnitude;
        }
    }
}

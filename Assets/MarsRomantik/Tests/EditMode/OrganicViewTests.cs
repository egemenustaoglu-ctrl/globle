using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

using static MarsRomantik.Tests.EditMode.TestKit;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Organik-2: organik altıgenin harita görünümüne, eldeki karoya, seçime ve örtülere (halka, ışıldama, enerji)
    /// bağlanması. Titreme 0 iken bugünkü görünüm aynı kalmalı.
    /// </summary>
    public class OrganicViewTests
    {
        private const float Jitter = 0.12f;
        private const float EnergyEdgeTolerance = 0.004f;

        private static readonly Tile Mixed = new Tile(
            EdgeType.Circle, EdgeType.Circle, EdgeType.Cross, EdgeType.Neutral, EdgeType.Triangle);

        private readonly List<Object> _created = new List<Object>();
        private TilePalette _palette;
        private MapView _mapView;
        private FrontierHighlightView _highlight;
        private PlacementController _controller;

        [SetUp]
        public void SetUp()
        {
            _palette = ScriptableObject.CreateInstance<TilePalette>();
            _palette.SetOrganicJitter(Jitter);
            _created.Add(_palette);

            var host = new GameObject("Organik görünüm testi");
            _created.Add(host);
            _mapView = host.AddComponent<MapView>();
            _mapView.Configure(_palette, null, 1f);
            _highlight = host.AddComponent<FrontierHighlightView>();
            _controller = host.AddComponent<PlacementController>();
            _controller.Configure(null, _highlight, 7);
        }

        [TearDown]
        public void TearDown()
        {
            _controller.ReleaseResources();
            _highlight.ReleaseResources();
            var glow = _mapView.GetComponent<EdgeGlowView>();
            if (glow != null) glow.ReleaseResources();
            var energy = _mapView.GetComponent<EnergyView>();
            if (energy != null) energy.ReleaseResources();
            _mapView.ReleaseResources();
            foreach (Object item in _created)
            {
                if (item != null)
                {
                    Object.DestroyImmediate(item);
                }
            }
            _created.Clear();
        }

        // ---------- Düzenli yol değişmedi ----------

        [Test]
        public void RegularOverlays_AreDeterministic()
        {
            // Altıgen dönemi parmak izleri Kahire'ye geçişte (2026-11-19) anlamını yitirdi: aynı girdi aynı mesh'i verir.
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var all = new[] { EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match };
            var some = new[] { EdgeFit.Match, EdgeFit.Open, EdgeFit.Match, EdgeFit.Mismatch, EdgeFit.Open };
            AssertSameTwice(() => OverlayMeshBuilder.BuildFrontierMarkerMesh(palette));
            AssertSameTwice(() => OverlayMeshBuilder.BuildBlockedMarkerMesh(palette));
            AssertSameTwice(() => OverlayMeshBuilder.BuildEdgeGlowMesh(palette, all, 0.3f));
            AssertSameTwice(() => OverlayMeshBuilder.BuildEdgeGlowMesh(palette, some, 0.3f));
            AssertSameTwice(() => OverlayMeshBuilder.BuildEnergyMesh(palette, 31));
            AssertSameTwice(() => OverlayMeshBuilder.BuildEnergyMesh(palette, 5));
        }

        [Test]
        public void BendWithoutJitter_IsOrganic_AndPlaysNormally()
        {
            // Konsey (Organik-3): titreme 0 + kıvrım > 0 da organik yoldur (şekil, hücreye özel mesh, seçim).
            _palette.SetOrganicJitter(0f);
            _palette.SetOrganicBend(0.06f);
            _controller.Begin(new FixedTileSource(Mixed));
            Assert.IsTrue(_mapView.IsOrganic);
            Assert.AreEqual(0.06, _mapView.Field.Bend, 1e-6);
            CellCoord target = _controller.Session.Map.GetFrontierSorted()[0];
            Assert.IsTrue(_mapView.ShapeOf(target).IsBent);
            _controller.HoverAt(_mapView.Layout.CellToWorld(target));
            Assert.IsTrue(_controller.HasHover);
            Assert.AreEqual(target, _controller.HoverCell);
            Assert.IsTrue(_controller.PlaceAtHover());
            Assert.AreEqual(_mapView.TileViewCount, _mapView.OwnedMeshCount, "Karo başına bir mesh");
        }

        [Test]
        public void ZeroJitter_MapViewSharesTodaysMeshes()
        {
            _palette.SetOrganicJitter(0f);
            _mapView.ReleaseResources();
            Assert.IsFalse(_mapView.IsOrganic);
            Assert.AreSame(_mapView.GetTileMesh(Mixed), _mapView.GetTileMesh(Mixed, new CellCoord(3, -1, 0)));
            _mapView.SetTile(At(4), Mixed);
            Assert.AreEqual(0, _mapView.OwnedMeshCount);
            Assert.IsTrue(_mapView.ShapeOf(new CellCoord(2, 2, 1)).IsRegular);
        }

        // ---------- Harita ve el ----------

        [Test]
        public void OrganicMap_TileMeshIsCellShaped_AndReleasedWithTheTile()
        {
            Assert.IsTrue(_mapView.IsOrganic);
            var cell = new CellCoord(2, -1, 3);
            _mapView.SetTile(cell, Mixed);
            Assert.AreEqual(1, _mapView.OwnedMeshCount);
            Assert.IsTrue(_mapView.TryGetTileObject(cell, out GameObject tileObject));
            Mesh mesh = tileObject.GetComponent<MeshFilter>().sharedMesh;
            Assert.AreNotSame(_mapView.GetTileMesh(Mixed), mesh, "Organik karo paylaşılan mesh'i kullanmamalı");

            CellShape body = _mapView.ShapeOf(cell).Inset(_palette.Gap);
            foreach (Vector3 v in mesh.vertices)
            {
                Assert.LessOrEqual(Outside(body, v), 1e-4f, $"{v} gövde dışında");
            }

            Assert.IsTrue(_mapView.RemoveTile(cell));
            Assert.AreEqual(0, _mapView.OwnedMeshCount);
            Assert.IsTrue(mesh == null, "Karo kalkınca mesh'i de bırakılmalı");
        }

        [Test]
        public void HandCache_ReusesMeshes_StaysBounded_AndHandsMeshToPlacedTile()
        {
            var cell = At(4);
            Mesh first = _mapView.GetTileMesh(Mixed, cell);
            Assert.AreSame(first, _mapView.GetTileMesh(Mixed, cell), "Aynı hücre ve dizilişte yeniden üretilmemeli");
            Assert.AreNotSame(first, _mapView.GetTileMesh(Mixed.RotatedClockwise(1), cell), "Dönüş ayrı mesh");

            for (int q = 0; q < 10; q++)
            {
                _mapView.GetTileMesh(Mixed, new CellCoord(q, 3, q % 4));
            }
            Assert.LessOrEqual(_mapView.HandCacheCount, MapView.HandCacheCapacity);

            Mesh hand = _mapView.GetTileMesh(Mixed, cell);
            int cached = _mapView.HandCacheCount;
            _mapView.SetTile(cell, Mixed);
            Assert.IsTrue(_mapView.TryGetTileObject(cell, out GameObject tileObject));
            Assert.AreSame(hand, tileObject.GetComponent<MeshFilter>().sharedMesh, "Konan karo eldeki mesh'i devralmalı");
            Assert.AreEqual(cached - 1, _mapView.HandCacheCount);
        }

        [Test]
        public void ShapeSeed_ChangesShapes_AndBumpsVersion()
        {
            var cell = new CellCoord(1, 1, 1);
            _mapView.SetShapeSeed(1);
            Vector3 before = _mapView.ShapeOf(cell).CornerBefore(0);
            int version = _mapView.ShapeVersion;
            _mapView.SetShapeSeed(2);
            Assert.Greater(_mapView.ShapeVersion, version);
            Assert.AreNotEqual(before, _mapView.ShapeOf(cell).CornerBefore(0));
            _mapView.SetShapeSeed(1);
            Assert.AreEqual(before, _mapView.ShapeOf(cell).CornerBefore(0), "Aynı tohum aynı şekil");
        }

        [Test]
        public void Controller_HandTakesHoveredCellShape_AndPlacedTileKeepsIt()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            Assert.AreEqual(OrganicField.DeriveSeed(7), _mapView.ShapeSeed, "Şekil tohumu oyun tohumundan");
            CellCoord target = _controller.Session.Map.GetFrontierSorted()[0];
            _controller.HoverAt(_mapView.Layout.CellToWorld(target));
            Assert.IsTrue(_controller.HasHover);
            Assert.AreEqual(target, _controller.HoverCell);
            Mesh hand = _controller.HandObject.GetComponent<MeshFilter>().sharedMesh;
            Assert.AreSame(_mapView.GetTileMesh(_controller.Session.Hand, target), hand);

            Assert.IsTrue(_controller.PlaceAtHover());
            Assert.IsTrue(_mapView.TryGetTileObject(target, out GameObject tileObject));
            Assert.AreSame(hand, tileObject.GetComponent<MeshFilter>().sharedMesh);
        }

        // ---------- Seçim ----------

        [Test]
        public void TryPick_ChoosesTheVisibleFrontierCell()
        {
            var map = new CellMap();
            map.TryPlace(At(4), Mixed);
            map.TryPlace(At(0), Mixed);
            var field = new OrganicField(new CellLayout(1.0), 5, OrganicField.MaxJitter);
            var random = new System.Random(3);
            int differsFromNearest = 0, inside = 0;
            for (int k = 0; k < 4000; k++)
            {
                var point = new WorldPoint(random.NextDouble() * 6 - 3, random.NextDouble() * 6 - 3);
                if (!field.TryLocate(point, out CellCoord visible) || !map.IsFrontier(visible))
                {
                    continue;
                }
                inside++;
                Assert.IsTrue(FrontierPicker.TryPick(map, field, point, 1.25, out CellCoord picked));
                Assert.AreEqual(visible, picked, $"nokta {point}");
                FrontierPicker.TryNearest(map, field.Layout, point, 1.25, out CellCoord nearest);
                if (nearest != visible) differsFromNearest++;
            }
            Assert.Greater(inside, 500);
            Assert.Greater(differsFromNearest, 0, "Organik seçim, merkeze en yakın seçimden farklı sonuç vermeli (yoksa test boş)");
        }

        [Test]
        public void TryPick_OutsideFrontier_SnapsToNearest()
        {
            var map = new CellMap();
            var field = new OrganicField(new CellLayout(1.0), 5, 0.12);
            // Başlangıç karosunun üstü: sınır hücresi değil, en yakın sınır hücresine yapışılır.
            Assert.IsTrue(FrontierPicker.TryPick(map, field, new WorldPoint(0.6, 0.0), 1.25, out CellCoord picked));
            Assert.IsTrue(map.IsFrontier(picked));
            Assert.IsFalse(FrontierPicker.TryPick(map, field, new WorldPoint(40, 40), 1.25, out _), "Haritadan uzak");
        }

        // ---------- Örtüler ----------

        [Test]
        public void OrganicOverlays_FollowTheCellShape()
        {
            var all = new[] { EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match };
            foreach (uint seed in new uint[] { 9, 10, 11 })
            foreach (var cell in Area(3))
            {
                var field = new OrganicField(new CellLayout(1.0), seed, OrganicField.MaxJitter);
                CellShape shape = CellShape.FromField(field, cell);
                CellShape body = shape.Inset(_palette.Gap);

                // Halkalar hücrenin içinde, gövdeyi izler.
                foreach (Mesh ring in new[] { OverlayMeshBuilder.BuildFrontierMarkerMesh(_palette, shape),
                             OverlayMeshBuilder.BuildBlockedMarkerMesh(_palette, shape) })
                {
                    foreach (Vector3 v in ring.vertices)
                    {
                        Assert.LessOrEqual(Outside(body, v), 1e-4f, $"{cell} halka {v}");
                    }
                    Object.DestroyImmediate(ring);
                }

                // Enerji zikzağı gövdenin içinde. Kalın parçanın köşede uzatılan ucu dar organik köşede gövdeyi
                // binde birkaç aşabilir (≈ 0,05 piksel, görünmez); pay EnergyEdgeTolerance.
                Mesh energy = OverlayMeshBuilder.BuildEnergyMesh(_palette, 31, shape);
                foreach (Vector3 v in energy.vertices)
                {
                    Assert.LessOrEqual(Outside(body, v), EnergyEdgeTolerance, $"{cell} enerji {v}");
                    Assert.LessOrEqual(Outside(shape, v), -0.02f, $"{cell} enerji boşluğun ortasına yaklaştı {v}");
                }
                Object.DestroyImmediate(energy);

                // Işıldama ortak kenar çizgisinin iki yanında: kenara uzaklığı bant yarı genişliğini (0,075 · ortalama kenar
                // uzaklığı) ve köşe uzamasını aşmaz. Beşgenin 90°'lik (titreyince daha dar) köşesinde gönye ucu yarı genişliğin
                // 1 / sin(θ/2) katına uzar; θ ≥ 60° için en çok 2 kat.
                Mesh glow = OverlayMeshBuilder.BuildEdgeGlowMesh(_palette, all, 0.3f, shape);
                foreach (Vector3 v in glow.vertices)
                {
                    Assert.LessOrEqual(Mathf.Abs(Outside(shape, v)), 0.075f * TileGeometry.MeanApothem * 2f + 1e-4f, $"{cell} ışıldama {v}");
                }
                Object.DestroyImmediate(glow);
            }
        }

        [Test]
        public void FrontierHighlight_OrganicRings_ArePerCell_AndPruned()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            Assert.AreEqual(_highlight.MarkerCount, _highlight.CellMeshCount, "Her sınır hücresinin kendi (tek) halkası");
            CellCoord target = _controller.Session.Map.GetFrontierSorted()[0];
            Assert.IsTrue(_highlight.HasCellMesh(target));
            _controller.HoverAt(_mapView.Layout.CellToWorld(target));
            Assert.IsTrue(_controller.PlaceAtHover());
            Assert.IsFalse(_highlight.HasCellMesh(target), "Dolan hücrenin halkası bırakılmalı");
            Assert.AreEqual(_highlight.MarkerCount, _highlight.CellMeshCount, "Açık/kapalı değişen hücre iki önbellekte kalmamalı");
        }

        [Test]
        public void EnergyView_OrganicMarks_ArePerCell()
        {
            var map = new CellMap();
            // At(4) kenar 1 → At(4, 1), karşı kenar 2: iki Şimşek yüz yüze.
            map.TryPlace(At(4), new Tile(EdgeType.Triangle, EdgeType.Bolt, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Square));
            map.TryPlace(At(4, 1), new Tile(EdgeType.Neutral, EdgeType.Neutral, EdgeType.Bolt, EdgeType.Neutral, EdgeType.Neutral));
            var energy = _mapView.gameObject.AddComponent<EnergyView>();
            energy.Refresh(map);
            Assert.Greater(energy.MarkedEdges, 0);
            Transform marker = _mapView.transform.Find("Enerji " + At(4));
            Assert.IsNotNull(marker);
            Mesh mesh = marker.GetComponent<MeshFilter>().sharedMesh;
            CellShape body = _mapView.ShapeOf(At(4)).Inset(_palette.Gap);
            foreach (Vector3 v in mesh.vertices)
            {
                Assert.LessOrEqual(Outside(body, v), EnergyEdgeTolerance, $"enerji {v}");
            }
        }

        [Test]
        public void WithRadius_OverlayRadii_NeverBreakAShape()
        {
            // Halka, enerji ve ışıldamanın kullandığı en uç yarıçaplar (boşluk 0,1'e kadar), en büyük titremede.
            foreach (uint seed in new uint[] { 1, 2, 3 })
            {
                var field = new OrganicField(new CellLayout(1.0), seed, OrganicField.MaxJitter);
                foreach (CellCoord cell in Area(6))
                {
                    CellShape shape = CellShape.FromField(field, cell);
                    foreach (float radius in new[] { 0.9f * 0.8f, 0.9f * 0.84f, 0.925f, 1.075f })
                    {
                        Assert.DoesNotThrow(() => shape.WithRadius(radius), $"{cell} r={radius} (tohum {seed})");
                    }
                }
            }
        }

        // ---------- Yaşam döngüsü ----------

        [Test]
        public void Begin_HidesThePreviousHand()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            CellCoord target = _controller.Session.Map.GetFrontierSorted()[0];
            _controller.HoverAt(_mapView.Layout.CellToWorld(target));
            Assert.IsTrue(_controller.HandObject.activeSelf);
            _controller.Begin(new FixedTileSource(Mixed));
            Assert.IsFalse(_controller.HandObject.activeSelf, "Yeni oyunda önceki el açık kalmamalı");
            var glow = _mapView.GetComponent<EdgeGlowView>();
            Assert.IsFalse(glow.IsShowing);
        }

        [Test]
        public void PlaceUndoHover_NeverShowsADestroyedMesh_AndLeaksNothing()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            for (int round = 0; round < 5; round++)
            {
                CellCoord target = _controller.Session.Map.GetFrontierSorted()[round % 3];
                _controller.HoverAt(_mapView.Layout.CellToWorld(target));
                Assert.IsTrue(_controller.PlaceAtHover());
                Assert.IsTrue(_controller.Undo());
                _controller.HoverAt(_mapView.Layout.CellToWorld(target));
                Mesh hand = _controller.HandObject.GetComponent<MeshFilter>().sharedMesh;
                Assert.IsTrue(hand != null, "Geri almadan sonra el yok edilmiş mesh göstermemeli");
                Assert.AreEqual(_mapView.TileViewCount, _mapView.OwnedMeshCount, "Karo başına bir mesh, sızıntı yok");
            }
            CellCoord last = _controller.Session.Map.GetFrontierSorted()[0];
            _controller.HoverAt(_mapView.Layout.CellToWorld(last));
            Assert.IsTrue(_controller.PlaceAtHover());
            Assert.AreEqual(_mapView.TileViewCount, _mapView.OwnedMeshCount);
        }

        [Test]
        public void HoverBackAndForth_ReusesMeshesAndShapes()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            CellCoord[] frontier = _controller.Session.Map.GetFrontierSorted();
            CellCoord a = frontier[0], b = frontier[1];
            _controller.HoverAt(_mapView.Layout.CellToWorld(a));
            Mesh first = _controller.HandObject.GetComponent<MeshFilter>().sharedMesh;
            int shapes = _mapView.ShapeCacheCount;
            for (int k = 0; k < 50; k++)
            {
                _controller.HoverAt(_mapView.Layout.CellToWorld(k % 2 == 0 ? b : a));
            }
            _controller.HoverAt(_mapView.Layout.CellToWorld(a));
            Assert.AreSame(first, _controller.HandObject.GetComponent<MeshFilter>().sharedMesh, "Aynı hücreye dönünce aynı mesh");
            Assert.LessOrEqual(_mapView.HandCacheCount, 2);
            Assert.LessOrEqual(_mapView.ShapeCacheCount, shapes + 1, "Şekil hücre başına bir kez hesaplanır");
        }

        [Test]
        public void JitterChangedInPalette_AppliesOnlyOnRebuild()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            double before = _mapView.Field.Jitter;
            _palette.SetOrganicJitter(0.2f);
            Assert.AreEqual(before, _mapView.Field.Jitter, "Seçim ve görünüm aynı titremede kalmalı");
            _controller.Begin(new FixedTileSource(Mixed));
            Assert.AreEqual(OrganicField.MaxJitter, _mapView.Field.Jitter, 1e-6);
        }

        [Test]
        public void TryPick_JustOutsideAFrontierCell_SnapsToThatCell()
        {
            // İmleç dolu bir karonun üstünde, bir sınır hücresinin görünen kenarının hemen dışındayken el o hücreye
            // yapışmalı (düzenli merkeze göre başka hücreye sıçramamalı).
            var map = new CellMap();
            map.TryPlace(At(4), Mixed);
            map.TryPlace(At(0), Mixed);
            map.TryPlace(At(2), Mixed);
            var field = new OrganicField(new CellLayout(1.0), 4, OrganicField.MaxJitter);
            int checkedEdges = 0;
            foreach (CellCoord cell in map.GetFrontierSorted())
            {
                for (int edge = 0; edge < 5; edge++)
                {
                    CellCoord other = cell.Neighbor((CellEdge)edge);
                    if (!map.TryGetTile(other, out _))
                    {
                        continue;
                    }
                    WorldPoint a = field.Corner(cell, edge), b = field.Corner(cell, (edge + 1) % 5);
                    double ex = b.X - a.X, ez = b.Z - a.Z, length = System.Math.Sqrt(ex * ex + ez * ez);
                    // Dışa bakan normal boyunca 1e-3 dışarıda, kenarın ortasında.
                    var point = new WorldPoint((a.X + b.X) / 2 - ez / length * 1e-3, (a.Z + b.Z) / 2 + ex / length * 1e-3);
                    Assert.Greater(field.OutsideDistance(cell, point), 0.0, "nokta hücrenin dışında olmalı");
                    Assert.IsTrue(FrontierPicker.TryPick(map, field, point, 1.25, out CellCoord picked));
                    Assert.AreEqual(cell, picked, $"{cell} kenar {edge}");
                    checkedEdges++;
                }
            }
            Assert.Greater(checkedEdges, 5);
        }

        [Test]
        public void BlockedMarker_IsSolidPaper_NoDither()
        {
            // Gözden geçirme C3: ⊘ düz beyaz halka ve çizgi; dama/noktalı desen yok.
            Mesh mesh = OverlayMeshBuilder.BuildBlockedMarkerMesh(_palette);
            try
            {
                foreach (Color32 color in mesh.colors32)
                {
                    Assert.AreEqual(MeshBuffer.Encode(InkSurface.Paper), color);
                }
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        // ---------- Yardımcılar ----------


        // Noktanın (XZ) şeklin sınırına işaretli uzaklığı: içerideyse ≤ 0. Titretilmiş beşgen dışbükey olmayabilir
        // (90°'lik köşeler); bu yüzden kenar doğrularıyla değil, çokgenin kendisiyle ölçülür.
        private static float Outside(CellShape shape, Vector3 p)
        {
            var q = new Vector2(p.x, p.z);
            float nearest = float.PositiveInfinity;
            bool inside = false;
            for (int i = 0; i < 5; i++)
            {
                Vector3 a3 = shape.CornerBefore(i), b3 = shape.CornerAfter(i);
                Vector2 a = new Vector2(a3.x, a3.z), b = new Vector2(b3.x, b3.z), ab = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(q - a, ab) / Vector2.Dot(ab, ab));
                nearest = Mathf.Min(nearest, (q - (a + ab * t)).magnitude);
                if ((a.y > q.y) != (b.y > q.y) && q.x < (b.x - a.x) * (q.y - a.y) / (b.y - a.y) + a.x)
                {
                    inside = !inside;
                }
            }
            return inside ? -nearest : nearest;
        }

        private static void AssertSameTwice(System.Func<Mesh> build)
        {
            Mesh a = build(), b = build();
            try
            {
                Assert.Greater(a.vertexCount, 0, a.name + " boş");
                Assert.AreEqual(Fingerprint(a), Fingerprint(b), a.name);
            }
            finally
            {
                Object.DestroyImmediate(a);
                Object.DestroyImmediate(b);
            }
        }
    }
}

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
    /// Gezegenin görünümü (Ege'nin kararı, 2026-11-19): her hücrenin kendi düzlemi ve şekli, hücreye özel karo mesh'leri,
    /// eldeki karo, seçim, kamera ve örtüler (halka, ışıldama, enerji).
    /// </summary>
    public class PlanetViewTests
    {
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
            _created.Add(_palette);

            var host = new GameObject("Gezegen görünümü testi");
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

        [Test]
        public void RegularOverlays_AreDeterministic()
        {
            var all = new[] { EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match };
            var some = new[] { EdgeFit.Match, EdgeFit.Open, EdgeFit.Match, EdgeFit.Mismatch, EdgeFit.Open };
            AssertSameTwice(() => OverlayMeshBuilder.BuildFrontierMarkerMesh(_palette));
            AssertSameTwice(() => OverlayMeshBuilder.BuildBlockedMarkerMesh(_palette));
            AssertSameTwice(() => OverlayMeshBuilder.BuildEdgeGlowMesh(_palette, all, 0.3f));
            AssertSameTwice(() => OverlayMeshBuilder.BuildEdgeGlowMesh(_palette, some, 0.3f));
            AssertSameTwice(() => OverlayMeshBuilder.BuildEnergyMesh(_palette, 31));
            AssertSameTwice(() => OverlayMeshBuilder.BuildEnergyMesh(_palette, 5));
        }

        // ---------- Harita ve el ----------

        [Test]
        public void TileSitsOnItsCell_FacingOutward()
        {
            CellCoord cell = At(4, 1);
            _mapView.SetTile(cell, Mixed);
            Assert.IsTrue(_mapView.TryGetTileObject(cell, out GameObject tileObject));
            Transform t = tileObject.transform;
            Assert.AreEqual(0f, (t.localPosition - _mapView.CellToLocalPosition(cell)).magnitude, 1e-4f);
            Assert.Greater(Vector3.Dot(t.up, _mapView.CellNormal(cell)), 0.9999f, "Karonun yukarısı hücrenin dışa bakan normali");
            // Karo düzenli Kahire beşgenine yakın (Ege, 2026-12-08): hücreye yalnızca hafifçe bükülür, kenar oranları düzenli
            // şekildekinden en çok %15 sapar; köşeleri hücrenin gerçek köşelerine yakın.
            CellShape shape = _mapView.ShapeOf(cell);
            var layout = _mapView.Layout;
            float scale = (shape.CornerAfter(0) - shape.CornerBefore(0)).magnitude
                / (TileGeometry.CornerAfter(0, 1f) - TileGeometry.CornerBefore(0, 1f)).magnitude;
            for (int c = 0; c < 5; c++)
            {
                float edge = (shape.CornerAfter(c) - shape.CornerBefore(c)).magnitude;
                float regular = (TileGeometry.CornerAfter(c, 1f) - TileGeometry.CornerBefore(c, 1f)).magnitude * scale;
                Assert.AreEqual(regular, edge, 0.15f * regular, $"kenar {c} düzenliye yakın değil");
                Vector3 world = _mapView.CellLocalToMap(cell, shape.CornerBefore(c));
                Vec3 corner = layout.Corner(cell, c);
                var expected = new Vector3((float)corner.X, (float)corner.Y, (float)corner.Z);
                Assert.Less((world - expected).magnitude, 0.35f, $"köşe {c}");
            }
        }

        [Test]
        public void RegularTiles_StayInsideTheirCells()
        {
            foreach (int size in Planet.Sizes)
            {
                var layout = new CellLayout(Planet.Get(size), 1.0);
                for (int index = 0; index < Planet.CellCountFor(size); index++)
                {
                    var cell = new CellCoord(size, index);
                    CellShape cellShape = CellShape.FromCell(layout, cell);
                    CellShape tile = CellShape.FromCellRegular(layout, cell);
                    for (int c = 0; c < 5; c++)
                    {
                        Assert.LessOrEqual(Outside(cellShape, tile.CornerBefore(c)), 1e-3f, $"{cell} köşe {c} komşuya biniyor");
                    }
                }
            }
        }

        // Ege (2026-12-08): "beşgenler daha uyumlu, daha az boşluk bıraksın". Karo hücresinin büyük kısmını kaplar.
        [Test]
        public void RegularTiles_CoverMostOfTheirCell()
        {
            foreach (int size in Planet.Sizes)
            {
                var layout = new CellLayout(Planet.Get(size), 1.0);
                float total = 0f, worst = 1f;
                int count = Planet.CellCountFor(size);
                for (int index = 0; index < count; index++)
                {
                    var cell = new CellCoord(size, index);
                    float ratio = Area(CellShape.FromCellRegular(layout, cell)) / Area(CellShape.FromCell(layout, cell));
                    total += ratio;
                    worst = Mathf.Min(worst, ratio);
                }
                Debug.Log($"Gezegen {size}: karo/hücre alanı ortalama {total / count:0.000}, en az {worst:0.000}");
                Assert.Greater(total / count, CoverTarget, $"Gezegen {size}: karolar hücreyi yeterince kaplamıyor");
            }
        }

        // Ege (2026-12-09): "+ altındaki yeşil zeminden taşacak gibi". Organik dilimin sınırı kıvrımlı; sembol çizilen
        // dilimin içinde kalır, kıvrımlı sınıra da en az ayırıcı yarı genişliği kadar uzak durur.
        [Test]
        public void SliceSymbols_StayInsideTheirBentSlice()
        {
            TilePalette palette = _mapView.Palette;
            float worst = float.MaxValue;
            foreach (int size in Planet.Sizes)
            {
                var layout = new CellLayout(Planet.Get(size), 1.0);
                for (int index = 0; index < Planet.CellCountFor(size); index++)
                {
                    CellShape body = CellShape.FromCellRegular(layout, new CellCoord(size, index)).Inset(palette.Gap);
                    foreach (EdgeType type in new[] { EdgeType.Cross, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Bolt })
                    {
                        Tile tile = Tile.Uniform(type);
                        for (int slice = 0; slice < CellEdges.Count; slice++)
                        {
                            TileMeshBuilder.PlanSliceSymbol(tile, slice, palette, body, out Vector3 anchor, out float reach);
                            float room = TileMeshBuilder.PolygonRoom(TileMeshBuilder.OrganicSlice(body, slice), anchor);
                            worst = Mathf.Min(worst, room - reach);
                        }
                    }
                }
            }
            Debug.Log($"Sembol ile dilim sınırı arasındaki en dar pay: {worst:0.0000}");
            Assert.GreaterOrEqual(worst, TileMeshBuilder.SliceRoomMargin - 0.002f, "Sembol dilim zemininden taşıyor");
        }

        // Merkez sabitken ortalama 0,75–0,79 idi; kayma ve dönme ile 0,83–0,85 (2026-12-08 ölçümü).
        private const float CoverTarget = 0.8f;

        private static float Area(CellShape shape)
        {
            float area = 0f;
            for (int i = 0; i < 5; i++)
            {
                Vector3 a = shape.CornerBefore(i), b = shape.CornerBefore((i + 1) % 5);
                area += a.x * b.z - b.x * a.z;
            }
            return Mathf.Abs(area) * 0.5f;
        }

        [Test]
        public void TileMeshIsCellShaped_AndReleasedWithTheTile()
        {
            CellCoord cell = At(2, 3);
            _mapView.SetTile(cell, Mixed);
            Assert.AreEqual(1, _mapView.OwnedMeshCount);
            Assert.IsTrue(_mapView.TryGetTileObject(cell, out GameObject tileObject));
            Mesh mesh = tileObject.GetComponent<MeshFilter>().sharedMesh;
            Assert.AreNotSame(_mapView.GetTileMesh(Mixed), mesh, "Gezegende karo paylaşılan düzenli mesh'i kullanmamalı");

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
                _mapView.GetTileMesh(Mixed, new CellCoord(Planet.DefaultSize, 10 + q));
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
        public void Rebuild_SwitchesPlanet_AndBumpsShapeVersion()
        {
            int version = _mapView.ShapeVersion;
            var big = new CellMap(Planet.Get(4));
            _mapView.Rebuild(big);
            Assert.AreEqual(4, _mapView.Planet.Size);
            Assert.Greater(_mapView.ShapeVersion, version);
            Assert.Greater(_mapView.PlanetRadius, new CellLayout(Planet.Get(2), 1.0).Radius);
            Assert.AreEqual(1, _mapView.TileViewCount);
        }

        [Test]
        public void Controller_HandTakesHoveredCellShape_AndPlacedTileKeepsIt()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            CellCoord target = _controller.Session.Map.GetFrontierSorted()[0];
            _controller.HoverAt(_mapView.Layout.CellToWorld(target));
            Assert.IsTrue(_controller.HasHover);
            Assert.AreEqual(target, _controller.HoverCell);
            Mesh hand = _controller.HandObject.GetComponent<MeshFilter>().sharedMesh;
            Assert.AreSame(_mapView.GetTileMesh(_controller.Session.Hand, target), hand);
            Assert.Greater(Vector3.Dot(_controller.HandObject.transform.up, _mapView.CellNormal(target)), 0.9999f);

            Assert.IsTrue(_controller.PlaceAtHover());
            Assert.IsTrue(_mapView.TryGetTileObject(target, out GameObject tileObject));
            Assert.AreSame(hand, tileObject.GetComponent<MeshFilter>().sharedMesh);
        }

        [Test]
        public void Controller_BeginsOnTheChosenPlanet()
        {
            _controller.Begin(new FixedTileSource(Mixed), planet: Planet.Get(3));
            Assert.AreEqual(216, _controller.Session.Map.Planet.CellCount);
            Assert.AreEqual(3, _mapView.Planet.Size);
        }

        // ---------- Örtüler ----------

        [Test]
        public void EveryCellShape_IsValid_AndOverlaysStayInside()
        {
            var all = new[] { EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match, EdgeFit.Match };
            foreach (int size in new[] { 2, 3 })
            {
                var layout = new CellLayout(Planet.Get(size), 1.0);
                for (int index = 0; index < Planet.CellCountFor(size); index += size == 2 ? 1 : 3)
                {
                    var cell = new CellCoord(size, index);
                    CellShape shape = CellShape.FromCell(layout, cell);
                    CellShape body = shape.Inset(_palette.Gap);
                    foreach (float radius in new[] { 0.9f * 0.8f, 0.9f * 0.84f, 0.925f, 1.075f })
                    {
                        Assert.DoesNotThrow(() => shape.WithRadius(radius), $"{cell} r={radius}");
                    }

                    foreach (Mesh ring in new[] { OverlayMeshBuilder.BuildFrontierMarkerMesh(_palette, shape),
                                 OverlayMeshBuilder.BuildBlockedMarkerMesh(_palette, shape) })
                    {
                        foreach (Vector3 v in ring.vertices)
                        {
                            Assert.LessOrEqual(Outside(body, v), 1e-4f, $"{cell} halka {v}");
                        }
                        Object.DestroyImmediate(ring);
                    }

                    Mesh energy = OverlayMeshBuilder.BuildEnergyMesh(_palette, 31, shape);
                    foreach (Vector3 v in energy.vertices)
                    {
                        Assert.LessOrEqual(Outside(body, v), EnergyEdgeTolerance, $"{cell} enerji {v}");
                    }
                    Object.DestroyImmediate(energy);

                    // Işıldama ortak kenar çizgisinin iki yanında; köşedeki gönye ucu yarı genişliğin en çok 2 katı.
                    Mesh glow = OverlayMeshBuilder.BuildEdgeGlowMesh(_palette, all, 0.3f, shape);
                    foreach (Vector3 v in glow.vertices)
                    {
                        Assert.LessOrEqual(Mathf.Abs(Outside(shape, v)), 0.075f * TileGeometry.MeanApothem * 2.4f + 1e-4f, $"{cell} ışıldama {v}");
                    }
                    Object.DestroyImmediate(glow);
                }
            }
        }

        [Test]
        public void FrontierHighlight_RingsArePerCell_AndPruned()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            Assert.AreEqual(_highlight.MarkerCount, _highlight.CellMeshCount, "Her sınır hücresinin kendi (tek) halkası");
            CellCoord target = _controller.Session.Map.GetFrontierSorted()[0];
            Assert.IsTrue(_highlight.HasCellMesh(target));
            _controller.HoverAt(_mapView.Layout.CellToWorld(target));
            Assert.IsTrue(_controller.PlaceAtHover());
            Assert.IsFalse(_highlight.HasCellMesh(target), "Dolan hücrenin halkası bırakılmalı");
            Assert.AreEqual(_highlight.MarkerCount, _highlight.CellMeshCount);
        }

        [Test]
        public void EnergyView_MarksArePerCell()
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
            Assert.Greater(Vector3.Dot(marker.up, _mapView.CellNormal(At(4))), 0.9999f);
            Mesh mesh = marker.GetComponent<MeshFilter>().sharedMesh;
            CellShape body = _mapView.ShapeOf(At(4)).Inset(_palette.Gap);
            foreach (Vector3 v in mesh.vertices)
            {
                Assert.LessOrEqual(Outside(body, v), EnergyEdgeTolerance, $"enerji {v}");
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
            Assert.IsFalse(_mapView.GetComponent<EdgeGlowView>().IsShowing);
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
        public void PointerRay_PicksTheFrontierCellUnderTheCursor()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            CellLayout layout = _mapView.Layout;
            foreach (CellCoord cell in _controller.Session.Map.GetFrontierSorted())
            {
                Vec3 n = layout.Normal(cell);
                var normal = new Vector3((float)n.X, (float)n.Y, (float)n.Z);
                var ray = new Ray(normal * 40f, -normal);
                Assert.IsTrue(PointerProjection.TryRayToMapPoint(ray, _mapView.transform, layout, out Vec3 point));
                _controller.HoverAt(point);
                Assert.IsTrue(_controller.HasHover);
                Assert.AreEqual(cell, _controller.HoverCell);
            }
            Assert.IsFalse(PointerProjection.TryRayToMapPoint(new Ray(new Vector3(0f, 30f, -40f), Vector3.forward),
                _mapView.transform, layout, out _), "Gezegeni ıskalayan ışın");
        }

        [Test]
        public void BlockedMarker_IsASmallRedNoSign()
        {
            // Bauhaus (Ege, 2026-11-20): kırmızı daire ve içinde kırık beyaz kısa çizgi; hücrenin ortasında, küçük.
            Mesh mesh = OverlayMeshBuilder.BuildBlockedMarkerMesh(_palette);
            try
            {
                var surfaces = new HashSet<InkSurface>();
                foreach (Color32 color in mesh.colors32)
                {
                    surfaces.Add(MeshBuffer.Decode(color));
                }
                CollectionAssert.AreEquivalent(new[] { InkSurface.SquareColor, InkSurface.Paper }, surfaces);
                foreach (Vector3 v in mesh.vertices)
                {
                    Assert.LessOrEqual(new Vector2(v.x, v.z).magnitude,
                        _palette.CornerRadius * OverlayMeshBuilder.BlockedDiskRadius + 1e-4f, "Hücrenin ortasında küçük");
                }
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        // ---------- Kamera ----------

        [Test]
        public void Camera_FacesACell_AndOrbitsAroundThePlanet()
        {
            bool wasTopDown = GameSettings.Current.Get(GameSetting.TopDownCamera);
            GameSettings.Current.Set(GameSetting.TopDownCamera, true); // eski tepeden kamera
            try
            {
                TopDownCameraFacesACell();
            }
            finally
            {
                GameSettings.Current.Set(GameSetting.TopDownCamera, wasTopDown);
            }
        }

        // Ege (2026-12-08): varsayılan kamera eğik perspektif; yakında yüzeye eğik bakar, hücre ekranın ortasında kalır,
        // ufuk ekranın üstüne doğrudur. Bütün gezegen görünümünde eğim kalkar ve gezegen ortada durur.
        [Test]
        public void TiltedCamera_LooksAtTheCellObliquely_AndStraightenUpWhenZoomedOut()
        {
            bool wasTopDown = GameSettings.Current.Get(GameSetting.TopDownCamera);
            GameSettings.Current.Set(GameSetting.TopDownCamera, false);
            try
            {
                var cameraObject = new GameObject("Kamera");
                _created.Add(cameraObject);
                var camera = cameraObject.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = CameraController.DefaultMinSize;
                var controller = cameraObject.AddComponent<CameraController>();
                controller.PlanetRadius = () => _mapView.PlanetRadius;
                CellCoord cell = At(3, 3);
                Vector3 normal = _mapView.CellNormal(cell);
                controller.Face(normal);
                Assert.IsFalse(camera.orthographic, "Eğik kamera perspektiftir");
                float tilt = Vector3.Angle(-cameraObject.transform.forward, normal);
                Assert.AreEqual(CameraMath.MaxTiltDegrees, tilt, 1.5f, "Yakında yüzeye eğik bakar");
                Vector3 cellPoint = _mapView.CellPoint(cell, 0f);
                Vector3 viewport = camera.WorldToViewportPoint(cellPoint);
                Assert.AreEqual(0.5f, viewport.x, 0.02f, "Hücre ortada");
                Assert.AreEqual(0.5f, viewport.y, 0.02f, "Hücre ortada");
                Assert.Greater(Vector3.Dot(cameraObject.transform.up, normal), 0.3f, "Ufuk ekranın üstüne doğru");
                Assert.Less(cameraObject.transform.position.magnitude, CameraMath.MaxCameraDistance + 1e-3f, "Yıldız küresinin içinde");
                Assert.Greater(cameraObject.transform.position.magnitude, _mapView.PlanetRadius + 0.5f, "Gezegenin dışında");

                controller.ZoomBy(-1000f);
                Assert.Less(Vector3.Angle(-cameraObject.transform.forward, normal), 0.5f, "En uzakta eğim yok");
                Vector3 center = camera.WorldToViewportPoint(Vector3.zero);
                Assert.AreEqual(0.5f, center.x, 0.01f, "Gezegen ortada");
                Assert.AreEqual(0.5f, center.y, 0.01f, "Gezegen ortada");
                Assert.Less(cameraObject.transform.position.magnitude, CameraMath.MaxCameraDistance + 1e-3f, "Uzakta da yıldız küresinin içinde");
                Vector3 edge = camera.WorldToViewportPoint(cameraObject.transform.up * _mapView.PlanetRadius);
                Assert.Less(edge.y, 1f, "Bütün gezegen ekrana sığar");

                GameSettings.Current.Set(GameSetting.TopDownCamera, true);
                controller.ApplyOrbit();
                Assert.IsTrue(camera.orthographic, "Ayar tepeden kameraya döndürür");
            }
            finally
            {
                GameSettings.Current.Set(GameSetting.TopDownCamera, wasTopDown);
            }
        }

        private void TopDownCameraFacesACell()
        {
            var cameraObject = new GameObject("Kamera");
            _created.Add(cameraObject);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 4f;
            var controller = cameraObject.AddComponent<CameraController>();
            controller.PlanetRadius = () => _mapView.PlanetRadius;
            CellCoord cell = At(3, 3);
            Vector3 normal = _mapView.CellNormal(cell);
            controller.Face(normal);
            Assert.Greater(Vector3.Dot(-cameraObject.transform.forward, normal), 0.999f, "Kamera hücreye karşıdan bakar");
            Assert.Less(Vector3.Cross(cameraObject.transform.forward, -cameraObject.transform.position.normalized).magnitude, 1e-4f,
                "Kamera gezegenin merkezine bakar");

            controller.RememberHome();
            controller.Pan(new Vector2(3f, -2f));
            Assert.Greater(Vector3.Angle(-cameraObject.transform.forward, normal), 10f, "Çevirme yörüngede döndürür");
            controller.ZoomBy(1000f);
            Assert.AreEqual(controller.MinSize, camera.orthographicSize, 1e-5f);
            controller.ZoomBy(-1000f);
            Assert.AreEqual(controller.MaxSize, camera.orthographicSize, 1e-5f);
            Assert.GreaterOrEqual(controller.MaxSize, _mapView.PlanetRadius, "En uzakta bütün gezegen görünür");
            // Ege (2026-11-25): bütün gezegenin ötesine de biraz uzaklaşılabilir.
            Assert.GreaterOrEqual(controller.MaxSize, CameraMath.PlanetFrameSize(_mapView.PlanetRadius, camera.aspect) * CameraController.ZoomOutRoom - 1e-4f);
            controller.ResetView();
            Assert.Greater(Vector3.Dot(-cameraObject.transform.forward, normal), 0.999f);
            Assert.AreEqual(4f, camera.orthographicSize, 1e-5f);

            controller.SetOrbit(0f, 200f);
            Assert.AreEqual(CameraController.MaxPitch, controller.Pitch, 1e-4f, "Kutupta takla atmaz");
        }

        // ---------- Efektler ----------

        [Test]
        public void Intro_ShowsTheWholePlanet_ThenZoomsInToTheStart()
        {
            // Ege (2026-12-09): uzaktan süzülüş yerine anlaşılır ve pratik: önce bütün gezegen, sonra kısa yakınlaşma.
            var from = new Vector3(10f, 25f, 12f);
            var to = new Vector3(10f, 25f, 4f);
            Assert.AreEqual(from, CameraMath.IntroPose(0f, from, to));
            Assert.AreEqual(to, CameraMath.IntroPose(1f, from, to));
            Assert.AreEqual(0f, CameraController.IntroDriftDegrees, "Yana kayma yok");
            Assert.AreEqual(0f, CameraController.IntroTiltDegrees, "Yukarıdan gelme yok");
            Assert.GreaterOrEqual(CameraController.IntroDistance, 1f, "Bütün gezegen ekrana sığar");
            Assert.LessOrEqual(CameraController.IntroDistance, 1.4f, "Gezegen küçük bir nokta değil, okunur boyda");
            Assert.LessOrEqual(CameraController.IntroSeconds, 2.5f, "Kısa: oyuncu beklemez");
            Assert.Greater(CameraController.IntroHoldSeconds, 0.5f, "Gezegen bir an bütün görünür");
            Assert.Less(CameraController.IntroSkipSeconds, 0.5f, "Tıklayınca hızla biter");

            float holdEnd = CameraController.IntroHoldSeconds / CameraController.IntroSeconds;
            Assert.AreEqual(from, CameraMath.IntroPose(holdEnd * 0.9f, from, to), "Bekleme sırasında kamera durur");
            float previous = from.z;
            float biggestStep = 0f, firstStep = -1f, lastStep = 0f;
            for (float u = holdEnd + 0.05f; u <= 1.0001f; u += 0.05f)
            {
                float size = CameraMath.IntroPose(u, from, to).z;
                Assert.LessOrEqual(size, previous + 1e-4f, "Hep yaklaşır");
                float step = Mathf.Log(previous) - Mathf.Log(size);
                firstStep = firstStep < 0f ? step : firstStep;
                lastStep = step;
                biggestStep = Mathf.Max(biggestStep, step);
                previous = size;
            }
            Assert.Less(firstStep, biggestStep * 0.5f, "Yumuşak kalkış");
            Assert.Less(lastStep, biggestStep * 0.5f, "Yumuşak iniş");
        }

        [Test]
        public void PlaceBurst_GrowsAndBlinksOut_AndStaysAroundTheCell()
        {
            var (start, visibleStart) = MapEffects.BurstAt(0f, 1f);
            var (middle, _) = MapEffects.BurstAt(0.5f, 1f);
            var (_, visibleEnd) = MapEffects.BurstAt(1f, 1f);
            Assert.IsTrue(visibleStart);
            Assert.AreEqual(1f, start, 1e-5f);
            Assert.Greater(middle, 1.5f);
            Assert.IsFalse(visibleEnd);
            Assert.Greater(MapEffects.BurstAt(0.5f, MapEffects.IntroBurstScale).scale, middle, "Oyun başı halkası daha büyük");
            bool blinked = false;
            for (float u = 0.7f; u < 1f; u += 0.01f)
            {
                blinked |= !MapEffects.BurstAt(u, 1f).visible;
            }
            Assert.IsTrue(blinked, "1-bit sönme: sonda yanıp söner");

            CellShape shape = _mapView.ShapeOf(At(1));
            Mesh mesh = MapEffects.BuildBurstMesh(shape);
            try
            {
                Assert.Greater(mesh.vertexCount, 0);
                float outer = 0f;
                for (int i = 0; i < 5; i++)
                {
                    outer = Mathf.Max(outer, shape.CornerBefore(i).magnitude);
                }
                foreach (Vector3 v in mesh.vertices)
                {
                    Assert.LessOrEqual(new Vector2(v.x, v.z).magnitude, outer * 1.1f, "Halka hücrenin çevresinde başlar");
                    Assert.GreaterOrEqual(v.y, 0f);
                }
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
            Assert.AreEqual(0f, MapEffects.PlaceOffset(0f));
            Assert.AreEqual(0f, MapEffects.PlaceOffset(1f));
            Assert.Greater(MapEffects.PlaceOffset(0.3f), 0f, "Komşu karo hafifçe zıplar");
        }

        [Test]
        public void PlaceEffect_DoesNothingInTheEditor_AndControllerShowsStars()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            Assert.AreEqual(0f, _controller.Effects.PlayPlace(At(1), 0f), "Editör testlerinde efekt yok");
            Assert.AreEqual(0, _controller.Effects.BurstCount);
            var stars = _mapView.GetComponent<StarfieldView>();
            Assert.IsNotNull(stars);
            Assert.IsTrue(stars.IsShowing);
            Mesh mesh = StarfieldView.BuildMesh();
            try
            {
                Assert.AreEqual(StarfieldView.StarCount * 2 * 3, mesh.vertexCount, "Yıldız başına bir kare");
                foreach (Vector3 v in mesh.vertices)
                {
                    Assert.Greater(v.magnitude, StarfieldView.Radius * 0.9f, "Yıldızlar gezegenden çok uzakta");
                    Assert.Less(v.magnitude, StarfieldView.Radius * 1.01f + 0.1f);
                }
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
            stars.ReleaseResources();
        }

        // ---------- Ses ----------

        [Test]
        public void Audio_EveryClipLoads_AndSettingsCanMuteIt()
        {
            foreach (Sound sound in System.Enum.GetValues(typeof(Sound)))
            {
                string[] names = GameAudio.ClipNames(sound);
                Assert.Greater(names.Length, 0, sound.ToString());
                foreach (string name in names)
                {
                    Assert.IsNotNull(Resources.Load<AudioClip>("Audio/" + name), sound + ": " + name);
                }
            }
            foreach (Music music in new[] { Music.Menu, Music.Game })
            {
                AudioClip clip = Resources.Load<AudioClip>("Audio/" + GameAudio.MusicName(music));
                Assert.IsNotNull(clip, music.ToString());
                Assert.Greater(clip.length, 10f, "Müzik döngüsü");
            }
            Assert.IsNull(GameAudio.MusicName(Music.None));

            GameAudio.Play(Sound.Place); // editör testinde ses yok, hata da yok
            GameAudio.PlayMusic(Music.Game);
        }

        // ---------- Ayarlar ve rekorlar ----------

        [Test]
        public void Levels_StartOnTheSmallPlanet_UnlockByCoveringIt_AndPersist()
        {
            var store = new MemorySettingsStore();
            var progress = new LevelProgress(store);
            Assert.AreEqual(1, progress.Unlocked);
            Assert.AreEqual(1, progress.Selected);
            Assert.AreEqual(1, progress.SelectedPlanetSize, "İlk gezegen küçük (24 hücre; Ege, 2026-11-25)");
            Assert.AreEqual(12, Planet.CellCountFor(progress.SelectedPlanetSize));
            Assert.IsFalse(progress.Select(2), "Kilitli seviye seçilemez");
            progress.CycleSelected();
            Assert.AreEqual(1, progress.Selected, "Tek açık seviyede döngü yerinde kalır");
            Assert.AreEqual("Cover all of Globle 1 to unlock Globle 2", progress.UnlockHint);
            Assert.AreEqual(progress.UnlockHint, progress.LockedNotice, "Düğmeye basana nasıl açılacağı söylenir");
            Assert.IsFalse(progress.Step(1), "Sıradaki kilitli: seçim değişmez (2026-12-08)");
            Assert.IsFalse(progress.Step(-1), "Tek açık gezegen");

            // Küçük gezegeni kaplamak 96 hücrelik gezegeni açar ve seçer.
            Assert.AreEqual(2, progress.Complete(1));
            Assert.AreEqual(2, progress.Unlocked);
            Assert.AreEqual(2, progress.Selected);
            Assert.AreEqual(Planet.DefaultSize, progress.SelectedPlanetSize);
            Assert.AreEqual(string.Empty, progress.LockedNotice, "İki gezegen arasında seçim değişir");
            progress.CycleSelected();
            Assert.AreEqual(1, progress.Selected);
            Assert.IsTrue(LevelProgress.IsDemo, "Bu sürüm demo (Ege, 2026-11-20)");
            Assert.AreEqual("Cover all of Globle 2 to unlock Globle 3", progress.UnlockHint);

            // Demo dört gezegenin hepsini içerir (Ege, 2026-12-07); son gezegen Globle 4: onu kaplamak "End of demo".
            Assert.IsTrue(progress.Step(-1), "Geri: baştan sona döner");
            Assert.AreEqual(2, progress.Selected);
            Assert.IsFalse(progress.Step(1), "Globle 3 kilitli");
            Assert.IsTrue(progress.Step(-1));
            Assert.AreEqual(1, progress.Selected);
            Assert.AreEqual(3, progress.Complete(2), "Globle 3 açılır");
            Assert.AreEqual(4, progress.Complete(3), "Globle 4 açılır");
            StringAssert.Contains("finish the demo", progress.UnlockHint);
            Assert.AreEqual(0, progress.Complete(4), "Sonrası yok");
            Assert.AreEqual(4, progress.Unlocked);
            Assert.IsTrue(progress.DemoCompleted);
            StringAssert.Contains("Demo complete", progress.UnlockHint);
            progress.Select(1);

            var reloaded = new LevelProgress(store);
            Assert.IsTrue(reloaded.DemoCompleted, "Saklanır");
            Assert.AreEqual(4, reloaded.Unlocked, "Yeni kayıt yeniden kaydırılmaz");
            Assert.AreEqual(1, reloaded.Selected);
            Assert.AreEqual(1, LevelProgress.LevelOf(1));
            Assert.AreEqual(2, LevelProgress.LevelOf(2));
            Assert.AreEqual(4, LevelProgress.LevelOf(4));
            Assert.AreEqual("Globle 1: 12 cells", LevelProgress.Label(1));
            Assert.AreEqual("Globle 3: 216 cells", LevelProgress.Label(3));
            StringAssert.Contains("not available in demo version", LevelProgress.DemoLockedText);
            store.Set("MarsRomantik.Progress.Unlocked", 9);
            Assert.AreEqual(LevelProgress.DemoLevels, new LevelProgress(store).Unlocked, "Demoda daha üstü açılamaz");
        }

        [Test]
        public void OldProgress_KeepsItsPlanet_AfterTheSmallPlanetIsAddedFirst()
        {
            // Küçük gezegenden önceki kayıt: seviye 1 = 96 hücre, sürüm anahtarı yok.
            var store = new MemorySettingsStore();
            store.Set("MarsRomantik.Progress.Unlocked", 1);
            store.Set("MarsRomantik.Progress.Selected", 1);
            var progress = new LevelProgress(store);
            Assert.AreEqual(2, progress.Unlocked, "Eski oyuncu 96 hücrelik gezegenini kaybetmez");
            Assert.AreEqual(2, progress.Selected);
            Assert.AreEqual(Planet.DefaultSize, progress.SelectedPlanetSize);
            Assert.IsTrue(progress.Select(1), "Küçük gezegen de açık");
            Assert.AreEqual(1, new LevelProgress(store).Selected, "Taşıma bir kez yapılır");
        }

        [Test]
        public void MainMenu_ShowsTheLevelUnderPlay()
        {
            var lines = new List<string>();
            var buttons = new List<HudButtonSlot>();
            var progress = new LevelProgress(new MemorySettingsStore());
            HudView.ScreenContent(MenuScreen.Main, new GameSettings(new MemorySettingsStore()), null, false, lines, buttons, true, progress);
            Assert.AreEqual(HudButton.Play, buttons[0].Id);
            Assert.AreEqual(HudButton.CycleLevel, buttons[1].Id, "Seviye Play'in hemen altında");
            Assert.IsTrue(buttons[1].Enabled, "Basılabilir: kilitliyken nasıl açılacağını söyler");
            Assert.AreEqual("<  Globle 1: 12 cells  >", buttons[1].Label, "İki yanda ok (2026-12-08)");
            StringAssert.Contains("12", buttons[1].Label);
            Assert.IsFalse(lines.Exists(l => l.Contains("unlock") || l.Contains("demo")), "İpucu menüde yazmaz; açılır kutuda");
            progress.Complete(1);
            HudView.ScreenContent(MenuScreen.Main, new GameSettings(new MemorySettingsStore()), null, false, lines, buttons, true, progress);
            StringAssert.Contains("96", buttons[1].Label, "Küçük gezegen bitince 96 hücrelik açılır ve seçilir");
            HudView.ScreenContent(MenuScreen.Settings, new GameSettings(new MemorySettingsStore()), null, false, lines, buttons, true, progress);
            Assert.IsFalse(buttons.Exists(b => b.Id == HudButton.CycleLevel), "Gezegen boyu Ayarlar'da değil");
        }        [Test]
        public void HighScores_AreKeptPerPlanetSize()
        {
            var small = new PlayerPrefsHighScoreStore(2);
            var big = new PlayerPrefsHighScoreStore(4);
            Assert.AreNotEqual(small.TableKey, big.TableKey);
            Assert.AreNotEqual(small.ScoreKey, big.ScoreKey);
            StringAssert.Contains(".v" + GameConfig.RulesVersion, small.TableKey);
        }

        [Test]
        public void PlanetGrid_DrawsOnlyEdgesNextToEmptyCells()
        {
            var map = new CellMap(Planet.Get(1));
            var grid = _mapView.gameObject.AddComponent<PlanetGridView>();
            grid.Refresh(map);
            int empty = 0;
            for (int i = 0; i < Planet.CellCountFor(1); i++)
            {
                empty += map.IsOccupied(new CellCoord(1, i)) ? 0 : 1;
            }
            Assert.AreEqual(empty * 5, grid.EdgeCount, "Her boş hücre kendi kenarlarını çizer");
            while (map.FrontierCells.Count > 0)
            {
                // Son karo farklı: beş kenarının hiçbiri eşleşmez.
                EdgeType type = map.FrontierCells.Count == 1 ? EdgeType.Triangle : EdgeType.Circle;
                Assert.AreEqual(PlacementResult.Ok, map.TryPlace(map.GetFrontierSorted()[0], Tile.Uniform(type)));
            }
            grid.Refresh(map);
            Assert.AreEqual(0, grid.EdgeCount, "Dolu gezegende çizgi yok");
            // Ege (2026-12-08): karolar arasından ışık yükselir; ortak kenar bir kez. 2026-12-09: eşleşen kenarda karolar
            // birleşik, ışık yalnızca eşleşmeyen kenarlardan.
            int mismatched = 0;
            for (int i = 0; i < Planet.CellCountFor(1); i++)
            {
                var cell = new CellCoord(1, i);
                map.TryGetTile(cell, out Tile tile);
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    CellCoord other = cell.Neighbor((CellEdge)e);
                    map.TryGetTile(other, out Tile neighbor);
                    mismatched += other.Index > i && neighbor[CellEdges.Opposite((CellEdge)e)] != tile[(CellEdge)e] ? 1 : 0;
                }
            }
            Assert.GreaterOrEqual(mismatched, 5, "Farklı karonun beş kenarı eşleşmez");
            Assert.AreEqual(0, grid.BeamCount, "2026-12-09: hüzme kapalı (Ege sarılığı istemedi)");
            PlanetGridView.Beams = true;
            grid.Refresh(map);
            Assert.AreEqual(mismatched, grid.BeamCount, "Hüzme yalnızca eşleşmeyen kenarlardan, ortak kenar bir kez");
            PlanetGridView.Beams = false;
            grid.ReleaseResources();
        }

        // Ege (2026-12-08): boş hücrelerin çizgileri arasında boşluk olmasın; çizgi hücrenin gerçek kenarından başlar ve
        // içe doğru tam verilen genişlikte uzanır.
        [Test]
        public void GridLines_StartOnTheRealCellEdge_WithTheGivenWidth()
        {
            var square = new[] { new Vector3(0f, 0f, 0f), new Vector3(1f, 0f, 0f), new Vector3(1f, 0f, 1f), new Vector3(0f, 0f, 1f) };
            Vector3[] inner = PlanetGridView.InsetPolygon(square, new[] { 0.1f, 0.2f, 0.1f, 0.2f });
            Assert.AreEqual(new Vector3(0.2f, 0f, 0.1f).x, inner[0].x, 1e-5f);
            Assert.AreEqual(0.1f, inner[0].z, 1e-5f);
            Assert.AreEqual(0.8f, inner[1].x, 1e-5f);
            Assert.AreEqual(0.1f, inner[1].z, 1e-5f);
            Assert.AreEqual(0.8f, inner[2].x, 1e-5f);
            Assert.AreEqual(0.9f, inner[2].z, 1e-5f);

            // İki boş komşunun ortak kenarı: ikisinin çizgisi de aynı köşelerden başlar (arada boşluk yok).
            Planet planet = Planet.Get(2);
            _mapView.SetPlanet(planet);
            var layout = new CellLayout(planet, _mapView.HexSize);
            var cell = new CellCoord(planet.Size, 0);
            int other = planet.Neighbor(0, 0);
            Vector3 a = Corner(layout, cell, 0), b = Corner(layout, cell, 1);
            var neighbor = new CellCoord(planet.Size, other);
            float nearestA = float.MaxValue, nearestB = float.MaxValue;
            for (int c = 0; c < 5; c++)
            {
                Vector3 p = Corner(layout, neighbor, c);
                nearestA = Mathf.Min(nearestA, Vector3.Distance(p, a));
                nearestB = Mathf.Min(nearestB, Vector3.Distance(p, b));
            }
            Assert.Less(nearestA, 0.03f * _mapView.HexSize, "Ortak köşe iki hücrede aynı yerde");
            Assert.Less(nearestB, 0.03f * _mapView.HexSize, "Ortak köşe iki hücrede aynı yerde");
        }

        // Hücrenin gerçek köşesinin kendi düzlemindeki izdüşümü, harita uzayında (ızgara çizgisinin dış kenarı).
        private Vector3 Corner(CellLayout layout, CellCoord cell, int corner)
        {
            var (x, z) = layout.LocalCorner(cell, corner);
            return _mapView.CellLocalToMap(cell, new Vector3((float)x, 0f, (float)z));
        }

        // ---------- Yardımcılar ----------

        // Noktanın (XZ) şeklin sınırına işaretli uzaklığı: içerideyse ≤ 0.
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

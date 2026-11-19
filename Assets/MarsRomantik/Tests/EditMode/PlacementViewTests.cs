using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M0-5 ve M0-6 görünüm testleri: imleç izdüşümü, vurgular, eldeki karo, kamera.</summary>
    public class PlacementViewTests
    {
        private const float Tolerance = 1e-4f;

        private static readonly Tile Mixed = new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Cross, EdgeType.Neutral, EdgeType.Triangle);

        // Kahire hücreleri: E başlangıcın sağ alt komşusu, E2 onun komşusu, S başlangıcın taban komşusu, W sol üst komşusu.
        private static readonly CellCoord E = CellCoord.Origin.Neighbor(CellEdge.LowerRight);
        private static readonly CellCoord E2 = E.Neighbor(CellEdge.LowerLeft);
        private static readonly CellCoord S = CellCoord.Origin.Neighbor(CellEdge.Base);
        private static readonly CellCoord W = CellCoord.Origin.Neighbor(CellEdge.UpperLeft);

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

            var host = new GameObject("Yerleştirme testi");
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
            // Editör modunda OnDestroy çağrılmaz; kaynaklar elle bırakılır.
            _controller.ReleaseResources();
            _highlight.ReleaseResources();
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

        private static float MaxCorner()
        {
            float max = 0f;
            for (int i = 0; i < 5; i++)
            {
                max = Mathf.Max(max, TileGeometry.CornerBefore(i, 1f).magnitude);
            }
            return max;
        }

        private WorldPoint CenterOf(CellCoord cell)
        {
            return _mapView.Layout.CellToWorld(cell);
        }

        // ---------- İmleç izdüşümü ----------

        [Test]
        public void PointerProjection_TiltedRay_HitsGroundPlane()
        {
            var direction = new Vector3(0f, -1f, 1f).normalized;
            var ray = new Ray(new Vector3(2f, 10f, -3f), direction);

            Assert.IsTrue(PointerProjection.TryRayToHorizontalPlane(ray, 0f, out Vector3 point));
            Assert.AreEqual(2f, point.x, Tolerance);
            Assert.AreEqual(0f, point.y, Tolerance);
            Assert.AreEqual(7f, point.z, Tolerance);
        }

        [Test]
        public void PointerProjection_ParallelOrBackwardRay_Misses()
        {
            Assert.IsFalse(PointerProjection.TryRayToHorizontalPlane(new Ray(Vector3.up, Vector3.right), 0f, out _));
            Assert.IsFalse(PointerProjection.TryRayToHorizontalPlane(new Ray(Vector3.up, Vector3.up), 0f, out _));
        }

        [Test]
        public void PointerProjection_TiltedCameraRay_LandsOnTheCellItPointsAt()
        {
            // Sahnedeki kamera gibi: 55° eğik, yaw 0. Harita nesnesi kaydırılmış.
            _mapView.transform.position = new Vector3(5f, 0f, 3f);
            Vector3 forward = Quaternion.Euler(55f, 0f, 0f) * Vector3.forward;

            foreach (CellCoord cell in new[] { E, new CellCoord(-2, 3, 1), new CellCoord(0, -4, 2) })
            {
                Vector3 target = _mapView.transform.TransformPoint(_mapView.CellToLocalPosition(cell));
                var ray = new Ray(target - forward * 30f, forward);

                Assert.IsTrue(PointerProjection.TryRayToMapPoint(ray, _mapView.transform, out WorldPoint point));
                Assert.AreEqual(cell, _mapView.Layout.WorldToCell(point));
            }

            Assert.IsFalse(PointerProjection.TryRayToMapPoint(new Ray(Vector3.up, Vector3.up), _mapView.transform, out _));
            Assert.IsFalse(PointerProjection.TryRayToMapPoint(new Ray(Vector3.up, Vector3.down), null, out _));
        }

        // ---------- Girdi kuralları ----------

        [Test]
        public void PointerRules_RightRotates_LeftPlaces()
        {
            Assert.AreEqual(PointerAction.Rotate, PointerRules.Decide(true, false, false, true));
            Assert.AreEqual(PointerAction.Place, PointerRules.Decide(false, true, false, true));
            Assert.AreEqual(PointerAction.None, PointerRules.Decide(false, false, false, true));
        }

        [Test]
        public void PointerRules_BothButtons_OnlyRotate_AndMiddleDragBlocksEverything()
        {
            Assert.AreEqual(PointerAction.Rotate, PointerRules.Decide(true, true, false, true));
            Assert.AreEqual(PointerAction.None, PointerRules.Decide(true, false, true, true));
            Assert.AreEqual(PointerAction.None, PointerRules.Decide(false, true, true, true));
        }

        [Test]
        public void PointerRules_PlacementNeedsPointerToMoveAfterTheLastOne()
        {
            Assert.AreEqual(PointerAction.None, PointerRules.Decide(false, true, false, false));
            Assert.AreEqual(PointerAction.Rotate, PointerRules.Decide(true, false, false, false), "Döndürme her zaman serbest.");

            var last = new Vector2(100f, 100f);
            Assert.IsFalse(PointerRules.HasMovedEnough(new Vector2(103f, 100f), last, 6f));
            Assert.IsTrue(PointerRules.HasMovedEnough(new Vector2(100f, 106f), last, 6f));
        }

        // ---------- Vurgular ----------

        [Test]
        public void Highlight_ShowsOneMarkerPerFrontierCell_AtCellPositions()
        {
            var map = new CellMap();
            _highlight.Show(map);
            Assert.AreEqual(5, _highlight.MarkerCount);

            map.TryPlace(E, Mixed);
            _highlight.Show(map);
            Assert.AreEqual(map.FrontierCells.Count, _highlight.MarkerCount);

            Transform container = _mapView.transform.Find("Konulabilir hücreler");
            Assert.IsNotNull(container);
            var positions = new HashSet<Vector3>();
            foreach (Transform marker in container)
            {
                if (marker.gameObject.activeSelf)
                {
                    positions.Add(marker.localPosition);
                }
            }
            foreach (CellCoord cell in map.FrontierCells)
            {
                Assert.IsTrue(positions.Contains(_mapView.CellToLocalPosition(cell)), cell + " hücresinde halka yok.");
            }
        }

        [Test]
        public void Highlight_FewerCellsLater_HidesExtraMarkers()
        {
            var big = new CellMap();
            big.TryPlace(E, Mixed);
            big.TryPlace(E2, Mixed);
            _highlight.Show(big);
            int many = _highlight.MarkerCount;

            _highlight.Show(new CellMap());
            Assert.AreEqual(5, _highlight.MarkerCount);
            Assert.Greater(many, 5);

            int active = 0;
            foreach (Transform marker in _mapView.transform.Find("Konulabilir hücreler"))
            {
                if (marker.gameObject.activeSelf)
                {
                    active++;
                }
            }
            Assert.AreEqual(5, active);
        }

        [Test]
        public void FrontierMarkerMesh_IsAFlatRingInsideTheCell()
        {
            Mesh mesh = OverlayMeshBuilder.BuildFrontierMarkerMesh(_palette);
            _created.Add(mesh);

            Assert.Greater(mesh.vertexCount, 0);
            foreach (Vector3 normal in mesh.normals)
            {
                Assert.Less(Vector3.Distance(Vector3.up, normal), Tolerance, "Halka yukarı bakmıyor.");
            }
            foreach (Vector3 vertex in mesh.vertices)
            {
                Assert.LessOrEqual(new Vector2(vertex.x, vertex.z).magnitude, MaxCorner() * _palette.CornerRadius + Tolerance);
                Assert.Less(vertex.y, _palette.Thickness, "Halka zemin düzeyinde olmalı.");
            }
        }

        // ---------- Yerleştirme denetçisi ----------

        [Test]
        public void Controller_Begin_DrawsStartTile_AndHighlights_WithHiddenHand()
        {
            _controller.Begin(new FixedTileSource(Mixed));

            Assert.AreEqual(1, _mapView.TileViewCount);
            Assert.AreEqual(5, _highlight.MarkerCount);
            Assert.IsFalse(_controller.HasHover);
            Assert.IsTrue(_controller.HandObject == null || !_controller.HandObject.activeSelf);
        }

        [Test]
        public void Controller_Hover_SnapsHandToNearestFrontierCell_AboveTheGround()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            var cell = S;

            _controller.HoverAt(CenterOf(cell));

            Assert.IsTrue(_controller.HasHover);
            Assert.AreEqual(cell, _controller.HoverCell);
            Assert.IsTrue(_controller.HandObject.activeSelf);
            Vector3 expected = _mapView.CellToLocalPosition(cell);
            Vector3 actual = _controller.HandObject.transform.localPosition;
            Assert.AreEqual(expected.x, actual.x, Tolerance);
            Assert.AreEqual(expected.z, actual.z, Tolerance);
            Assert.Greater(actual.y, 0f, "Eldeki karo hücrenin üstünde durmalı.");
            Assert.AreSame(_mapView.GetTileMesh(Mixed, cell), _controller.HandObject.GetComponent<MeshFilter>().sharedMesh,
                "El hücrenin yönelimindeki beşgen mesh'ini kullanır.");
        }

        [Test]
        public void Controller_HoverFarFromTheMap_HidesHand_AndClickDoesNothing()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            _controller.HoverAt(CenterOf(E));
            Assert.IsTrue(_controller.HasHover);

            _controller.HoverAt(new WorldPoint(40.0, 40.0));
            Assert.IsFalse(_controller.HasHover);
            Assert.IsFalse(_controller.HandObject.activeSelf);
            Assert.IsFalse(_controller.PlaceAtHover());

            _controller.HoverAt(CenterOf(CellMap.StartCell));
            Assert.IsFalse(_controller.HasHover, "Dolu hücrenin ortasında el bir komşuya atlamamalı.");
            Assert.AreEqual(1, _controller.Session.Map.Count);
        }

        [Test]
        public void Controller_Hover_DoesNotChangeTheGame()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            _controller.HoverAt(CenterOf(E));
            _controller.HoverAt(CenterOf(W));
            _controller.ClearHover();

            Assert.AreEqual(1, _controller.Session.Map.Count);
            Assert.AreEqual(0, _controller.Session.PlacedCount);
            Assert.AreEqual(1, _mapView.TileViewCount);
            Assert.IsFalse(_controller.HasHover);
        }

        [Test]
        public void Controller_Rotate_TurnsHandAndItsMesh()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            _controller.HoverAt(CenterOf(E));

            _controller.RotateHand();

            Assert.AreEqual(1, _controller.Session.HandRotation);
            Assert.AreEqual(Mixed.RotatedClockwise(1), _controller.Session.Hand);
            Assert.AreSame(_mapView.GetTileMesh(Mixed.RotatedClockwise(1), E),
                _controller.HandObject.GetComponent<MeshFilter>().sharedMesh);
            Assert.AreEqual(1, _controller.Session.Map.Count, "Döndürme haritayı değiştirmemeli.");
        }

        [Test]
        public void Controller_Place_PutsRotatedTileOnMap_RefreshesHighlights_AndDrawsNewHand()
        {
            Tile second = Tile.Uniform(EdgeType.Square);
            _controller.Begin(new FixedTileSource(Mixed, second));
            var cell = E;
            _controller.HoverAt(CenterOf(cell));
            _controller.RotateHand();

            Assert.IsTrue(_controller.PlaceAtHover());

            PlacementSession session = _controller.Session;
            Assert.IsTrue(session.Map.TryGetTile(cell, out Tile placed));
            Assert.AreEqual(Mixed.RotatedClockwise(1), placed);
            Assert.AreEqual(2, _mapView.TileViewCount);
            Assert.IsTrue(_mapView.TryGetTileObject(cell, out GameObject tileObject));
            Assert.AreSame(_mapView.GetTileMesh(placed, cell), tileObject.GetComponent<MeshFilter>().sharedMesh);
            Assert.AreEqual(session.Map.FrontierCells.Count, _highlight.MarkerCount);
            Assert.AreEqual(second, session.Hand);
            Assert.IsFalse(_controller.HasHover, "Dolu hücrenin üstünde el kalmamalı.");
        }

        [Test]
        public void Controller_BeginAgain_StartsOver_WithoutLeftovers()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            for (int i = 0; i < 3; i++)
            {
                _controller.HoverAt(CenterOf(_controller.Session.Map.GetFrontierSorted()[0]));
                Assert.IsTrue(_controller.PlaceAtHover());
            }

            _controller.Begin(new FixedTileSource(Mixed));

            Assert.AreEqual(1, _controller.Session.Map.Count);
            Assert.AreEqual(1, _mapView.TileViewCount);
            Assert.AreEqual(5, _highlight.MarkerCount);
            Assert.IsFalse(_controller.HasHover);
            Assert.IsTrue(_controller.HandObject == null || !_controller.HandObject.activeSelf);
        }

        [Test]
        public void Controller_PlaceWithoutHover_DoesNothing()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            Assert.IsFalse(_controller.PlaceAtHover());
            Assert.AreEqual(1, _controller.Session.Map.Count);
        }

        [Test]
        public void Controller_BeforeBegin_Throws()
        {
            Assert.Throws<System.InvalidOperationException>(() => _controller.RotateHand());
            Assert.Throws<System.InvalidOperationException>(() => _controller.PlaceAtHover());
        }

        [Test]
        public void Controller_ManyPlacements_KeepViewInStepWithMap()
        {
            _controller.Begin();
            for (int move = 0; move < 25; move++)
            {
                // Hat kısıtı yüzünden her hücre her dönüşte açık değil: sırayla ilk geçerli hücre ve dönüş aranır.
                CellCoord[] frontier = _controller.Session.Map.GetFrontierSorted();
                bool placed = false;
                for (int k = 0; k < frontier.Length && !placed; k++)
                {
                    CellCoord cell = frontier[(move * 3 + k) % frontier.Length];
                    for (int turn = 0; turn < 5 && !placed; turn++)
                    {
                        if (_controller.Session.CheckHand(cell) == PlacementResult.Ok)
                        {
                            _controller.HoverAt(CenterOf(cell));
                            placed = _controller.PlaceAtHover();
                            Assert.IsTrue(placed);
                        }
                        else
                        {
                            _controller.RotateHand();
                        }
                    }
                }
                Assert.IsTrue(placed, "Hamle " + move + ": geçerli yer bulunamadı.");
            }

            CellMap map = _controller.Session.Map;
            Assert.AreEqual(26, map.Count);
            Assert.AreEqual(map.Count, _mapView.TileViewCount);
            Assert.AreEqual(map.FrontierCells.Count, _highlight.MarkerCount);
        }

        // ---------- Kamera ----------

        [Test]
        public void CameraMath_Zoom_IsClamped_AndPositiveNotchesZoomIn()
        {
            Assert.Less(CameraMath.Zoom(5f, 1f, 0.1f, 2f, 10f), 5f);
            Assert.Greater(CameraMath.Zoom(5f, -1f, 0.1f, 2f, 10f), 5f);
            Assert.AreEqual(2f, CameraMath.Zoom(5f, 100f, 0.1f, 2f, 10f), Tolerance);
            Assert.AreEqual(10f, CameraMath.Zoom(5f, -100f, 0.1f, 2f, 10f), Tolerance);
            Assert.AreEqual(5f, CameraMath.Zoom(5f, 0f, 0.1f, 2f, 10f), Tolerance);
            Assert.AreEqual(10f, CameraMath.Zoom(0f, -1000f, 0.1f, 2f, 10f), Tolerance, "Boyut 0 iken NaN vermemeli.");
            Assert.IsFalse(float.IsNaN(CameraMath.Zoom(5f, float.NaN, 0.1f, 2f, 10f)));
        }

        [Test]
        public void CameraMath_ScreenDeltaToGround_ScalesWithZoomAndPitch()
        {
            Vector2 top = CameraMath.ScreenDeltaToGround(new Vector2(100f, 100f), 5f, 1000f, 90f);
            Assert.AreEqual(1f, top.x, Tolerance);
            Assert.AreEqual(1f, top.y, Tolerance);

            Vector2 tilted = CameraMath.ScreenDeltaToGround(new Vector2(100f, 100f), 5f, 1000f, 30f);
            Assert.AreEqual(1f, tilted.x, Tolerance);
            Assert.AreEqual(2f, tilted.y, Tolerance, "Eğik kamerada dikey kayma zeminde daha uzundur.");

            Assert.AreEqual(Vector2.zero, CameraMath.ScreenDeltaToGround(Vector2.one, 5f, 0f, 55f));
        }

        [Test]
        public void CameraController_ScrollToNotches_CountsOnePerNotch_AndCapsAtThree()
        {
            Assert.AreEqual(1f, CameraController.ScrollToNotches(1f), Tolerance);
            Assert.AreEqual(-2f, CameraController.ScrollToNotches(-2f), Tolerance);
            Assert.AreEqual(0.1f, CameraController.ScrollToNotches(0.1f), Tolerance);
            Assert.AreEqual(3f, CameraController.ScrollToNotches(30f), Tolerance);
            Assert.AreEqual(-3f, CameraController.ScrollToNotches(-30f), Tolerance);
            Assert.AreEqual(0f, CameraController.ScrollToNotches(float.NaN), Tolerance);
        }

        [Test]
        public void CameraController_ResetView_ReturnsToRememberedView()
        {
            var cameraObject = new GameObject("Kamera testi");
            _created.Add(cameraObject);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            var controller = cameraObject.AddComponent<CameraController>();
            cameraObject.transform.position = new Vector3(1f, 20f, -10f);

            controller.ResetView(); // başlangıç kaydedilmeden hiçbir şey yapmaz
            controller.RememberHome();
            controller.Pan(new Vector2(50f, 70f));
            controller.ZoomBy(-5f);
            controller.ResetView();

            Assert.AreEqual(new Vector3(1f, 20f, -10f), cameraObject.transform.position);
            Assert.AreEqual(5f, camera.orthographicSize, Tolerance);
        }

        [Test]
        public void CameraController_PanAndZoom_MoveOnlyTheCamera()
        {
            var cameraObject = new GameObject("Kamera testi");
            _created.Add(cameraObject);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            var controller = cameraObject.AddComponent<CameraController>();
            cameraObject.transform.position = new Vector3(0f, 20f, -10f);

            _controller.Begin(new FixedTileSource(Mixed));
            controller.Pan(new Vector2(3f, -2f));
            Assert.AreEqual(new Vector3(3f, 20f, -12f), cameraObject.transform.position);

            controller.ZoomBy(1f);
            Assert.Less(camera.orthographicSize, 5f);
            controller.ZoomBy(1000f);
            Assert.AreEqual(controller.MinSize, camera.orthographicSize, Tolerance);
            controller.ZoomBy(-1000f);
            Assert.AreEqual(controller.MaxSize, camera.orthographicSize, Tolerance);

            Assert.AreEqual(1, _controller.Session.Map.Count, "Kamera hareketi oyun durumunu değiştirmemeli.");
            Assert.AreEqual(0, _controller.Session.PlacedCount);
        }
    }
}

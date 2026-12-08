using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using static MarsRomantik.Tests.EditMode.TestKit;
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

        [Test]
        public void HandCell_HidesItsRing_SoTheLinesDoNotDouble()
        {
            // Ege (2026-12-08): havadaki karonun kenar çizgileri ile hücrenin halkası aynı yerde üst üste görünüyordu.
            _controller.Begin(new ListSource(new[] { Tile.Uniform(EdgeType.Neutral), Tile.Uniform(EdgeType.Neutral),
                Tile.Uniform(EdgeType.Neutral) }));
            CellCoord[] frontier = _controller.Session.Map.GetFrontierSorted();
            CellCoord target = frontier[0], other = frontier[1];
            Assert.IsTrue(_highlight.IsMarkerVisible(target), "El yokken bütün halkalar görünür");

            _controller.HoverCellDirect(target);
            Assert.IsFalse(_highlight.IsMarkerVisible(target), "Elin altındaki halka gizli");
            Assert.IsTrue(_highlight.IsMarkerVisible(other), "Öbür hücreler hâlâ işaretli");

            _controller.ClearHover();
            Assert.IsTrue(_controller.IsHandParked);
            Assert.IsFalse(_highlight.IsMarkerVisible(target), "Park eden elin altında da gizli");

            _controller.InputEnabled = false; // menü: el gizlenir, halka geri gelir
            Assert.IsTrue(_highlight.IsMarkerVisible(target));
            _controller.InputEnabled = true;

            _controller.HoverCellDirect(other);
            Assert.IsTrue(_highlight.IsMarkerVisible(target), "El ayrılınca halka geri gelir");
            Assert.IsFalse(_highlight.IsMarkerVisible(other));
            Assert.IsTrue(_controller.PlaceAtHover(), "Oyundaki gibi elin altındaki hücreye konur");
            Assert.IsTrue(_controller.Session.Map.IsOccupied(other));
            foreach (CellCoord cell in _controller.Session.Map.GetFrontierSorted())
            {
                Assert.AreEqual(!_controller.HasHover || cell != _controller.HoverCell, _highlight.IsMarkerVisible(cell),
                    "Konduktan sonra halkalar yenilenir: hücre " + cell.Index);
            }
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

        private Vec3 CenterOf(CellCoord cell)
        {
            return _mapView.Layout.CellToWorld(cell);
        }

        // ---------- İmleç izdüşümü ----------

        [Test]
        public void PointerProjection_TiltedCameraRay_LandsOnTheCellItPointsAt()
        {
            // Harita nesnesi (gezegenin merkezi) kaydırılmış; ışın hücreye 20° eğik gelir.
            _mapView.transform.position = new Vector3(5f, 0f, 3f);
            foreach (CellCoord cell in new[] { E, At(2, 3, 4), Far })
            {
                Vector3 normal = _mapView.CellNormal(cell);
                Vector3 side = Vector3.Cross(normal, Vector3.up).sqrMagnitude > 1e-4f ? Vector3.Cross(normal, Vector3.up).normalized : Vector3.right;
                Vector3 forward = Quaternion.AngleAxis(20f, side) * -normal;
                Vector3 target = _mapView.transform.TransformPoint(_mapView.CellToLocalPosition(cell));
                var ray = new Ray(target - forward * 30f, forward);

                Assert.IsTrue(PointerProjection.TryRayToMapPoint(ray, _mapView.transform, _mapView.Layout, out Vec3 point));
                Assert.IsTrue(_mapView.Layout.TryWorldToCell(point, out CellCoord hit));
                Assert.AreEqual(cell, hit);
            }

            Assert.IsFalse(PointerProjection.TryRayToMapPoint(new Ray(new Vector3(5f, 50f, 3f), Vector3.up), _mapView.transform, _mapView.Layout, out _));
            Assert.IsFalse(PointerProjection.TryRayToMapPoint(new Ray(Vector3.up, Vector3.down), null, _mapView.Layout, out _));
        }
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
            Vector3 offset = _controller.HandObject.transform.localPosition - _mapView.CellToLocalPosition(cell);
            Vector3 normal = _mapView.CellNormal(cell);
            Assert.Greater(Vector3.Dot(offset, normal), 0f, "Eldeki karo hücrenin üstünde durmalı.");
            Assert.Less(Vector3.Cross(offset, normal).magnitude, Tolerance, "El hücrenin normali boyunca kalkar.");
            Assert.AreSame(_mapView.GetTileMesh(Mixed, cell), _controller.HandObject.GetComponent<MeshFilter>().sharedMesh,
                "El hücrenin yönelimindeki beşgen mesh'ini kullanır.");
        }

        [Test]
        public void Controller_HoverFarFromTheMap_HidesHand_AndClickDoesNothing()
        {
            _controller.Begin(new FixedTileSource(Mixed));
            _controller.HoverAt(CenterOf(E));
            Assert.IsTrue(_controller.HasHover);

            _controller.HoverAt(CenterOf(Far));
            Assert.IsFalse(_controller.HasHover);
            Assert.IsFalse(_controller.HandObject.activeSelf);
            Assert.IsFalse(_controller.PlaceAtHover());

            _controller.HoverAt(CenterOf(CellCoord.Origin));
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
            Assert.IsNotNull(tileObject.GetComponent<MeshFilter>().sharedMesh);
            Assert.AreEqual(2, _mapView.OwnedMeshCount, "Karo başına hücreye biçimlenmiş bir mesh");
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
            // 96 hücrelik gezegende (küçük ilk gezegende 25 hamle sığmaz).
            var progress = new LevelProgress(new MemorySettingsStore());
            progress.Complete(1);
            LevelProgress.Current = progress;
            _controller.Begin();
            LevelProgress.Current = new LevelProgress(new MemorySettingsStore());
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
        public void CameraMath_ScreenDeltaToSurface_ScalesWithZoom()
        {
            Vector2 delta = CameraMath.ScreenDeltaToSurface(new Vector2(100f, 100f), 5f, 1000f);
            Assert.AreEqual(1f, delta.x, Tolerance);
            Assert.AreEqual(1f, delta.y, Tolerance);
            Assert.AreEqual(2f, CameraMath.ScreenDeltaToSurface(new Vector2(100f, 0f), 10f, 1000f).x, Tolerance);
            Assert.AreEqual(Vector2.zero, CameraMath.ScreenDeltaToSurface(Vector2.one, 5f, 0f));
        }

        [Test]
        public void CameraMath_FacePoint_RoundTrips()
        {
            foreach (Vector3 direction in new[] { Vector3.back, Vector3.right, new Vector3(0.3f, 0.6f, -0.2f), new Vector3(-0.5f, -0.4f, 0.7f) })
            {
                Vector2 angles = CameraMath.FacePoint(direction);
                Vector3 forward = CameraMath.OrbitRotation(angles.x, angles.y) * Vector3.forward;
                Assert.Greater(Vector3.Dot(-forward, direction.normalized), 0.9999f, direction.ToString());
            }
        }

        [Test]
        public void CameraController_ScrollToNotches_CountsOnePerNotch_AndCapsAtTwo()
        {
            // Hareket hastalığı turu (2026-11-26): karede en çok iki çentik (önceden üç).
            Assert.AreEqual(1f, CameraController.ScrollToNotches(1f), Tolerance);
            Assert.AreEqual(-2f, CameraController.ScrollToNotches(-2f), Tolerance);
            Assert.AreEqual(0.1f, CameraController.ScrollToNotches(0.1f), Tolerance);
            Assert.AreEqual(2f, CameraController.ScrollToNotches(30f), Tolerance);
            Assert.AreEqual(-2f, CameraController.ScrollToNotches(-30f), Tolerance);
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
            controller.SetOrbit(30f, 20f);
            Vector3 home = cameraObject.transform.position;

            controller.ResetView(); // başlangıç kaydedilmeden hiçbir şey yapmaz
            Assert.AreEqual(home, cameraObject.transform.position);
            controller.RememberHome();
            controller.Pan(new Vector2(5f, 7f));
            controller.ZoomBy(-5f);
            Assert.AreNotEqual(home, cameraObject.transform.position);
            controller.ResetView();

            Assert.Less((home - cameraObject.transform.position).magnitude, 1e-3f);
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
            controller.SetOrbit(0f, 30f);
            Vector3 before = cameraObject.transform.position;

            _controller.Begin(new FixedTileSource(Mixed));
            controller.Pan(new Vector2(3f, -2f));
            Assert.AreNotEqual(before, cameraObject.transform.position);
            Assert.AreEqual(before.magnitude, cameraObject.transform.position.magnitude, 1e-3f, "Kamera yörüngede kalır");
            Assert.Less(controller.Pitch, 30f, "Aşağı çevirme kamerayı güneye indirir");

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

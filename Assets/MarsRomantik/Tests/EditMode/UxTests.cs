using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// UX turu: iki yönlü döndürme, görüntü geçişlerinin hesapları, imlece doğru yakınlaştırma ve bildirim kayması.
    /// Geçişler yalnızca oyun çalışırken oynar; editör testleri son durumu anında görür.
    /// </summary>
    public class UxTests
    {
        [Test]
        public void RotationInput_KeysAndShiftWheel()
        {
            Assert.AreEqual(0, RotationInput.Decide(false, false, 0));
            Assert.AreEqual(1, RotationInput.Decide(false, true, 0), "E saat yönü");
            Assert.AreEqual(-1, RotationInput.Decide(true, false, 0), "Q tersi");
            Assert.AreEqual(0, RotationInput.Decide(true, true, 0), "İkisi birbirini götürür");
            Assert.AreEqual(1, RotationInput.Decide(false, true, 1), "En çok bir adım");

            float accumulated = 0f;
            Assert.AreEqual(0, RotationInput.AccumulateWheel(ref accumulated, false, 1f, 0f), "Shift'siz tekerlek yakınlaştırır");
            Assert.AreEqual(1, RotationInput.AccumulateWheel(ref accumulated, true, 1f, 0f), "Tam çentik bir adım");
            Assert.AreEqual(-1, RotationInput.AccumulateWheel(ref accumulated, true, -3f, 0f), "Büyük kayma da bir adım");
            // Dokunmatik yüzey: küçük kaymalar birikir, bir çentik dolunca tek adım.
            int steps = 0;
            for (int frame = 0; frame < 10; frame++)
            {
                steps += RotationInput.AccumulateWheel(ref accumulated, true, 0.15f, 0f);
            }
            Assert.AreEqual(1, steps, "1,5 çentiklik yayılmış kaydırma tek dönüş");
            accumulated = 0.5f;
            RotationInput.AccumulateWheel(ref accumulated, false, 0f, 0f);
            Assert.AreEqual(0f, accumulated, "Shift bırakılınca birikim sıfırlanır");
            Assert.AreEqual(1, RotationInput.AccumulateWheel(ref accumulated, true, 0f, 1f), "macOS: yatay kaydırma");
            Assert.AreEqual(0, RotationInput.AccumulateWheel(ref accumulated, true, float.NaN, 0f));
            Assert.IsTrue(RotationInput.WheelZooms(false));
            Assert.IsFalse(RotationInput.WheelZooms(true));
        }

        [Test]
        public void Session_RotatesBothWays()
        {
            var session = new MarsRomantik.Core.Play.PlacementSession(new MarsRomantik.Core.Play.FixedTileSource(
                MarsRomantik.Core.Tiles.Tile.Uniform(MarsRomantik.Core.Tiles.EdgeType.Circle)));
            session.RotateHandCounterClockwise();
            Assert.AreEqual(4, session.HandRotation);
            session.RotateHandClockwise();
            session.RotateHandClockwise();
            Assert.AreEqual(1, session.HandRotation);
        }

        [Test]
        public void Easing_StartsAtZero_EndsAtOne_AndIsClamped()
        {
            Assert.AreEqual(0f, ViewEasing.EaseOutCubic(0f));
            Assert.AreEqual(1f, ViewEasing.EaseOutCubic(1f));
            Assert.AreEqual(1f, ViewEasing.EaseOutCubic(3f));
            Assert.AreEqual(0f, ViewEasing.EaseOutCubic(-1f));
            Assert.Greater(ViewEasing.EaseOutCubic(0.5f), 0.5f, "Yavaşlayarak biter");
            Assert.AreEqual(1f, ViewEasing.Remaining(0f, 0.1f));
            Assert.AreEqual(0f, ViewEasing.Remaining(0.1f, 0.1f));
            Assert.AreEqual(0f, ViewEasing.Remaining(0.05f, 0f), "Süresiz geçiş anında biter");
            Assert.AreEqual(3f, ViewEasing.Approach(2.999f, 3f, 10f, 0.016f, 0.01f), "Yakınsa hedefe oturur");
            float step = ViewEasing.Approach(2f, 3f, 10f, 0.1f, 0.001f);
            Assert.Greater(step, 2f);
            Assert.Less(step, 3f);
            Assert.AreEqual(2f, ViewEasing.Approach(2f, 3f, 10f, 0f, 0.001f), "Süre geçmeden yerinde");
        }

        [Test]
        public void ZoomAnchor_KeepsTheGroundPointUnderTheCursor()
        {
            // Ortografik kamerada imlecin altındaki noktanın merkezden farkı boyutla ölçeklenir.
            var fromCenter = new Vector2(2f, -1f);
            float s0 = 4f, s1 = 3f;
            Vector2 shift = CameraMath.ZoomAnchorShift(fromCenter, s0, s1);
            Vector2 after = shift + fromCenter * (s1 / s0); // yeni merkez + ölçeklenmiş fark
            Assert.AreEqual(fromCenter.x, after.x, 1e-5f);
            Assert.AreEqual(fromCenter.y, after.y, 1e-5f);
            Assert.AreEqual(Vector2.zero, CameraMath.ZoomAnchorShift(Vector2.zero, s0, s1), "Merkezde kayma yok");
            Assert.AreEqual(Vector2.zero, CameraMath.ZoomAnchorShift(fromCenter, 0f, s1));
        }

        [Test]
        public void ZoomAround_MovesTheCameraTowardTheCursor()
        {
            var host = new GameObject("Kamera testi");
            try
            {
                Camera camera = host.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = 4f;
                camera.pixelRect = new Rect(0, 0, 640, 360);
                host.transform.rotation = Quaternion.Euler(60f, 0f, 0f);
                host.transform.position = -host.transform.forward * 30f;
                var controller = host.AddComponent<CameraController>();
                Vector3 start = host.transform.position;
                controller.ZoomAround(new Vector2(500f, 180f), 3f); // merkezin sağında
                Assert.AreEqual(3f, camera.orthographicSize, 1e-5f);
                Assert.Greater(host.transform.position.x, start.x, "İmlecin olduğu yana kayar");
                Assert.AreEqual(start.y, host.transform.position.y, 1e-4f, "Yükseklik değişmez");
                controller.ZoomAround(new Vector2(320f, 180f), 2f);
                controller.ZoomAround(new Vector2(320f, 180f), 100f);
                Assert.AreEqual(controller.MaxSize, camera.orthographicSize, 1e-5f, "Sınırlı");
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void Hints_FitBetweenTheButtonsAndTheDeckPanel()
        {
            // İpucu alt ortada, siyah şeridin (±4 px) iki yanında: soldaki düğmeler ve sağdaki 196 px'lik deste kutusu
            // (konsey). Ekran 640 px; kutu sağ kenardan 6 px içeride.
            int room = 2 * (PixelDisplay.DefaultWidth / 2 - 6 - 196 - 4) - 8;
            var session = new MarsRomantik.Core.Play.PlacementSession(new MarsRomantik.Core.Play.FixedTileSource(
                MarsRomantik.Core.Tiles.Tile.Uniform(MarsRomantik.Core.Tiles.EdgeType.Circle)));
            var cells = MarsRomantik.Core.Grid.CellCoord.Origin.Neighbors();
            for (int i = 0; i <= cells.Length; i++)
            {
                string hint = HudText.Hint(session);
                Assert.LessOrEqual(PixelFont.Measure(hint), room, "İpucu kutuya taşıyor: " + hint);
                if (i < cells.Length)
                {
                    session.TryPlaceHand(cells[i]);
                }
            }
        }

        [Test]
        public void FrameSize_FitsTheMap_WithinLimits()
        {
            const float aspect = 16f / 9f, pitch = 55f;
            float sin = Mathf.Sin(pitch * Mathf.Deg2Rad);
            // Geniş harita: yatay sınırlar.
            Assert.AreEqual(6f / aspect, CameraMath.FrameSize(new Vector2(-6f, -1f), new Vector2(6f, 1f), aspect, pitch, 1f, 0.5f, 100f), 1e-5f);
            // Derin harita: eğik bakışta derinlik sin(eğim) ile kısalır.
            Assert.AreEqual(5f * sin, CameraMath.FrameSize(new Vector2(-1f, -5f), new Vector2(1f, 5f), aspect, pitch, 1f, 0.5f, 100f), 1e-5f);
            Assert.AreEqual(4f, CameraMath.FrameSize(Vector2.zero, Vector2.one, aspect, pitch, 4f, 2.5f, 4.5f), "Küçük haritada başlangıç yakınlığı");
            Assert.AreEqual(4.5f, CameraMath.FrameSize(new Vector2(-50f, -50f), new Vector2(50f, 50f), aspect, pitch, 4f, 2.5f, 4.5f), "En uzak sınır");
        }

        [Test]
        public void Home_CentersTheWholeMap()
        {
            var created = new System.Collections.Generic.List<Object>();
            try
            {
                var palette = ScriptableObject.CreateInstance<TilePalette>();
                created.Add(palette);
                var cameraHost = new GameObject("Kamera");
                created.Add(cameraHost);
                Camera camera = cameraHost.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = 4f;
                cameraHost.transform.rotation = Quaternion.Euler(55f, 0f, 0f);
                cameraHost.transform.position = -cameraHost.transform.forward * 30f;
                var cameraController = cameraHost.AddComponent<CameraController>();
                cameraController.RememberHome();

                var host = new GameObject("Harita");
                created.Add(host);
                var mapView = host.AddComponent<MapView>();
                mapView.Configure(palette, null, 1f);
                var controller = host.AddComponent<PlacementController>();
                controller.Configure(camera, null, 7);
                controller.Begin(new MarsRomantik.Core.Play.FixedTileSource(
                    MarsRomantik.Core.Tiles.Tile.Uniform(MarsRomantik.Core.Tiles.EdgeType.Circle)));
                Assert.IsNotNull(cameraController.MapFrame, "Denetleyici haritayı kameraya bildirir");
                var session = controller.Session;
                // Doğuya uzanan bir zincir: her adımda dünyada en doğudaki boş komşu.
                var cell = MarsRomantik.Core.Grid.CellCoord.Origin;
                for (int i = 0; i < 4; i++)
                {
                    MarsRomantik.Core.Grid.CellCoord next = cell;
                    double best = double.MinValue;
                    foreach (var neighbor in cell.Neighbors())
                    {
                        double x = mapView.Layout.CellToWorld(neighbor).X;
                        if (!session.Map.IsOccupied(neighbor) && x > best)
                        {
                            best = x;
                            next = neighbor;
                        }
                    }
                    cell = next;
                    Assert.AreEqual(MarsRomantik.Core.Map.PlacementResult.Ok, session.TryPlaceHand(cell));
                }
                Assert.IsTrue(controller.TryGetMapFrame(out Vector2 min, out Vector2 max));

                cameraController.Pan(new Vector2(40f, -25f)); // harita gözden kayboldu
                cameraController.FlyHome();                    // editörde anında
                Ray ray = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                Vector3 ground = ray.origin + ray.direction * (-ray.origin.y / ray.direction.y);
                Vector2 middle = (min + max) * 0.5f;
                Assert.AreEqual(middle.x, ground.x, 1e-3f, "Harita ortada (X)");
                Assert.AreEqual(middle.y, ground.z, 1e-3f, "Harita ortada (Z)");
                Assert.GreaterOrEqual(camera.orthographicSize, 4f - 1e-4f);
                Assert.LessOrEqual(camera.orthographicSize, cameraController.MaxSize + 1e-4f);
            }
            finally
            {
                foreach (Object item in created)
                {
                    if (item != null)
                    {
                        var view = item is GameObject go ? go.GetComponent<PlacementController>() : null;
                        if (view != null) view.ReleaseResources();
                        var map = item is GameObject g2 ? g2.GetComponent<MapView>() : null;
                        if (map != null) map.ReleaseResources();
                        Object.DestroyImmediate(item);
                    }
                }
            }
        }

        [Test]
        public void PlacementPreview_MatchesWhatPlacingActuallyGives()
        {
            // Önizleme, gerçek yerleştirmenin kazandırdığı karoyla birebir aynı olmalı: rastgele oyunlarda her hamleden
            // önce bütün sınır hücreleri ve dönüşler için önizlenir, sonra hamle yapılıp karşılaştırılır.
            var random = new System.Random(11);
            int perfectSeen = 0;
            for (int game = 0; game < 30; game++)
            {
                var config = MarsRomantik.Core.Play.GameConfig.Default;
                var session = new MarsRomantik.Core.Play.PlacementSession(new MarsRomantik.Core.Play.TileDeck(game + 1, config),
                    config.FreeSends, config.EnergyPercent, null);
                for (int move = 0; move < 40 && session.HasHand; move++)
                {
                    var frontier = session.Map.GetFrontierSorted();
                    var options = new System.Collections.Generic.List<(MarsRomantik.Core.Grid.CellCoord cell, int rotation, int gained)>();
                    for (int r = 0; r < 5; r++)
                    {
                        foreach (var cell in frontier)
                        {
                            if (session.TryPreviewPlacement(cell, out MarsRomantik.Core.Play.PlacementPreview preview))
                            {
                                Assert.LessOrEqual(preview.Matches, preview.Neighbors);
                                options.Add((cell, session.HandRotation, preview.TilesGained));
                            }
                        }
                        session.RotateHandClockwise();
                    }
                    if (options.Count == 0)
                    {
                        break;
                    }
                    // Kusursuz seçenek varsa onu dene (testin boş kalmaması için), yoksa rastgele.
                    var pick = options.Find(o => o.gained > 0);
                    if (pick.gained == 0)
                    {
                        pick = options[random.Next(options.Count)];
                    }
                    while (session.HandRotation != pick.rotation)
                    {
                        session.RotateHandClockwise();
                    }
                    int before = session.TilesGained;
                    Assert.AreEqual(MarsRomantik.Core.Map.PlacementResult.Ok, session.TryPlaceHand(pick.cell));
                    Assert.AreEqual(pick.gained, session.TilesGained - before, $"oyun {game} hamle {move} {pick.cell}");
                    if (pick.gained > 0) perfectSeen++;
                }
            }
            Assert.Greater(perfectSeen, 0, "Test kusursuz hamleyi de denemeli");

            // Belirli durum: aynı karolarla başlangıcın çevresini doldurmak, son karoda başlangıcı kusursuz yapar.
            var ring = new MarsRomantik.Core.Play.PlacementSession(new MarsRomantik.Core.Play.FixedTileSource(
                MarsRomantik.Core.Tiles.Tile.Uniform(MarsRomantik.Core.Tiles.EdgeType.Neutral)));
            var origin = MarsRomantik.Core.Grid.CellCoord.Origin;
            for (int d = 0; d < 4; d++)
            {
                Assert.AreEqual(MarsRomantik.Core.Map.PlacementResult.Ok, ring.TryPlaceHand(origin.Neighbor((MarsRomantik.Core.Grid.CellEdge)d)));
            }
            var last = origin.Neighbor((MarsRomantik.Core.Grid.CellEdge)4);
            Assert.IsTrue(ring.TryPreviewPlacement(last, out MarsRomantik.Core.Play.PlacementPreview final));
            int filled = System.Linq.Enumerable.Count(last.Neighbors(), n => ring.Map.IsOccupied(n));
            Assert.AreEqual(filled, final.Neighbors);
            Assert.AreEqual(filled, final.Matches, "Hepsi Nötr: her dolu komşu uyar.");
            int start = ring.TilesGained;
            ring.TryPlaceHand(last);
            Assert.Greater(final.TilesGained, 0, "Başlangıç kusursuz olur");
            Assert.AreEqual(final.TilesGained, ring.TilesGained - start);
            Assert.IsFalse(ring.TryPreviewPlacement(last, out _), "Dolu hücre önizlenmez");
        }

        [Test]
        public void PreviewHint_PerfectFirst_ThenTutorial_ThenFit()
        {
            var session = new MarsRomantik.Core.Play.PlacementSession(new MarsRomantik.Core.Play.FixedTileSource(
                MarsRomantik.Core.Tiles.Tile.Uniform(MarsRomantik.Core.Tiles.EdgeType.Circle)));
            var plain = new MarsRomantik.Core.Play.PlacementPreview(1, 1, 0);
            var perfect = new MarsRomantik.Core.Play.PlacementPreview(5, 5, 2);
            Assert.AreEqual("Perfect! +2 tiles", HudText.Hint(session, perfect), "Ödül ipucundan önce");
            Assert.AreEqual(HudText.Hint(session), HudText.Hint(session, plain), "İlk hamlelerde ipucu");
            Assert.AreEqual(HudText.Hint(session), HudText.Hint(session, null));
            foreach (var cell in MarsRomantik.Core.Grid.CellCoord.Origin.Neighbors())
            {
                session.TryPlaceHand(cell);
            }
            Assert.AreEqual("Match 1/1", HudText.Hint(session, plain), "İpucu bitince uyum");
            Assert.AreEqual(string.Empty, HudText.Hint(session, new MarsRomantik.Core.Play.PlacementPreview(0, 0, 0)));
            foreach (string line in new[] { "Perfect! +12 tiles", "Match 5/5" })
            {
                foreach (char c in line)
                {
                    Assert.IsTrue(c == ' ' || PixelFont.Supports(c), "Çizimi olmayan harf: '" + c + "'");
                }
            }
        }

        [Test]
        public void ToastSlide_EntersAndLeavesFromAbove()
        {
            Assert.AreEqual(HudView.ToastSlidePixels, HudView.ToastSlide(0f, 1.6f), "Ekranın dışından başlar");
            Assert.AreEqual(0, HudView.ToastSlide(HudView.ToastSlideSeconds, 1f), "Yerine oturur");
            Assert.AreEqual(0, HudView.ToastSlide(0.8f, 0.8f), "Ortada durur");
            Assert.AreEqual(HudView.ToastSlidePixels, HudView.ToastSlide(1.6f, 0f), "Yukarı çıkarak kaybolur");
            int previous = HudView.ToastSlidePixels;
            for (float t = 0f; t <= HudView.ToastSlideSeconds; t += 0.01f)
            {
                int slide = HudView.ToastSlide(t, 1f);
                Assert.LessOrEqual(slide, previous, "Girerken hep aşağı iner");
                previous = slide;
            }
        }
    }
}
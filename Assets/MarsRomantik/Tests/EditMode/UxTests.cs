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
            Assert.AreEqual(5, session.HandRotation);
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
            var cells = new[] { new MarsRomantik.Core.Hex.HexCoord(1, 0), new MarsRomantik.Core.Hex.HexCoord(-1, 0),
                new MarsRomantik.Core.Hex.HexCoord(0, 1), new MarsRomantik.Core.Hex.HexCoord(0, -1),
                new MarsRomantik.Core.Hex.HexCoord(-1, 1) };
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
using MarsRomantik.Game.Play;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Hareket yumuşaklığı (Ege, 2026-11-26: "baş döndürüyor"; seçilen: gezegen yumuşak + süzülme, karo yumuşak kayma).</summary>
    public sealed class MotionFeelTests
    {
        private const float Dt = 1f / 60f;

        [Test]
        public void Instant_FollowsTheDragAtOnce()
        {
            var motion = new OrbitMotion(0f, 0f);
            motion.Drag(new Vector2(10f, 0f), Dt);
            motion.Step(0, Vector2.zero, Dt, 85f);
            Assert.AreEqual(10f, motion.Yaw, 1e-4f);
        }

        [Test]
        public void Smooth_LagsALittle_ThenArrives()
        {
            var motion = new OrbitMotion(0f, 0f);
            motion.Drag(new Vector2(10f, 0f), Dt);
            motion.Step(CameraController.TurnStyle, Vector2.zero, Dt, 85f);
            Assert.Greater(motion.Yaw, 0f, "Hemen yola çıkar");
            Assert.Less(motion.Yaw, 10f, "Ama birden sıçramaz");
            for (int i = 0; i < 120; i++)
            {
                motion.Step(CameraController.TurnStyle, Vector2.zero, Dt, 85f);
            }
            Assert.Greater(motion.Yaw, 10f, "Süzülme: bırakınca biraz daha gider");
            Assert.IsFalse(motion.Moving, "Sonra durur");
        }

        [Test]
        public void Keys_SpeedUpAndSlowDown_InsteadOfJumping()
        {
            var motion = new OrbitMotion(0f, 0f);
            var velocity = new Vector2(60f, 0f);
            motion.Step(CameraController.TurnStyle, velocity, Dt, 85f);
            float first = motion.Yaw;
            Assert.Less(first, 60f * Dt, "İlk karede tam hızda değil");
            for (int i = 0; i < 60; i++)
            {
                motion.Step(CameraController.TurnStyle, velocity, Dt, 85f);
            }
            float moving = motion.Yaw;
            motion.Step(CameraController.TurnStyle, Vector2.zero, Dt, 85f);
            Assert.Greater(motion.Yaw, moving, "Bırakınca hemen durmaz, yavaşlar");
        }

        [Test]
        public void Pitch_StaysWithinTheLimit()
        {
            var motion = new OrbitMotion(0f, 80f);
            motion.Drag(new Vector2(0f, 40f), Dt);
            for (int i = 0; i < 60; i++)
            {
                motion.Step(CameraController.TurnStyle, Vector2.zero, Dt, 85f);
            }
            Assert.LessOrEqual(motion.Pitch, 85f);
        }

        [Test]
        public void MotionSickness_NothingMovesFastOrJitters()
        {
            // Ege (2026-11-26): "motion sickness yaratabilecek her yeri düzelt".
            Assert.GreaterOrEqual(CameraController.HomeSeconds, 0.45f, "Kamera geçişleri ani değil");
            Assert.LessOrEqual(PlacementController.MenuSpinDegreesPerSecond, 2f, "Menüde gezegen çok yavaş döner");
            Assert.LessOrEqual(CameraController.DefaultKeyPanSpeed, 0.4f, "Tuşla çevirme sakin");
            Assert.LessOrEqual(CameraController.IntroDriftDegrees, 8f, "Açılışta yana kayma çok az");
            Assert.LessOrEqual(QuestTagLayer.BobRadiansPerSecond / (2f * Mathf.PI), 0.6f, "İşaretler saniyede 0,6 kezden hızlı sallanmaz");
            Assert.GreaterOrEqual(PlacementController.FloatSeconds, 2f, "El yavaş süzülür");
            Assert.LessOrEqual(PlacementController.FloatBob, 0.03f, "El az süzülür");
            Assert.GreaterOrEqual(TutorialFocusView.PulseSeconds, 1.5f, "Hedef halkası yavaş nabız atar");
            Assert.LessOrEqual(MapEffects.WaveHeight, 0.12f, "Harita dalgası zemini oynatmaz");
            Assert.LessOrEqual(MapEffects.CollapseDepth, 0.2f, "Çöküş hafif");
        }

        [Test]
        public void ReduceMotion_IsOffByDefault_AndStopsAmbientMotion()
        {
            var settings = new GameSettings(new MemorySettingsStore());
            Assert.IsFalse(settings.ReduceMotion, "Varsayılan kapalı");
            Assert.IsTrue(settings.AmbientMotion);
            Assert.AreEqual(CameraController.TurnStyle, CameraController.TurnStyleFor(settings));
            StringAssert.Contains("Reduce motion: Off", settings.Label(GameSetting.ReduceMotion));

            settings.Toggle(GameSetting.ReduceMotion);
            Assert.IsFalse(settings.AmbientMotion, "Uçuş, dönme, süzülme, dalga, sallanma durur");
            Assert.IsTrue(settings.Animations, "Kısa geri bildirimler kalır");
            Assert.AreEqual(CameraController.ReducedTurnStyle, CameraController.TurnStyleFor(settings));
            Assert.AreEqual(0f, MotionFeel.Glide(CameraController.ReducedTurnStyle), "Bırakınca süzülmez");

            settings.Toggle(GameSetting.Animations);
            Assert.AreEqual(0, CameraController.TurnStyleFor(settings), "Animasyon kapalı: anında");
        }

        [Test]
        public void ReduceMotion_ReleasedDragStops()
        {
            var motion = new OrbitMotion(0f, 0f);
            motion.Drag(new Vector2(10f, 0f), Dt);
            for (int i = 0; i < 120; i++)
            {
                motion.Step(CameraController.ReducedTurnStyle, Vector2.zero, Dt, 85f);
            }
            Assert.AreEqual(10f, motion.Yaw, 0.01f, "Tam bırakılan yerde durur, ileri kaymaz");
        }

        [Test]
        public void Starfield_DriftsAndSwaysGently()
        {
            // Ege (2026-11-26): arka plan uzay süzülsün; seçilen D (kayma + salınım).
            Assert.AreEqual(4, StarfieldView.DriftStyle);
            Assert.AreEqual(0f, Quaternion.Angle(Quaternion.identity, StarfieldView.LayerRotation(0, 1, 37f)), 1e-4f, "Kapalıyken hiç dönmez");
            for (int layer = 0; layer < 2; layer++)
            {
                float fastest = 0f;
                Quaternion previous = StarfieldView.LayerRotation(StarfieldView.DriftStyle, layer, 0f);
                // Yarım saniyelik adımlar: Quaternion.Angle çok küçük açıları 0 sayar.
                const float step = 0.5f;
                for (int i = 1; i <= 240; i++)
                {
                    Quaternion now = StarfieldView.LayerRotation(StarfieldView.DriftStyle, layer, i * step);
                    fastest = Mathf.Max(fastest, Quaternion.Angle(previous, now) / step);
                    previous = now;
                }
                Assert.Greater(fastest, 0.05f, "Hareket ediyor");
                Assert.Less(fastest, 2f, "Saniyede 2 dereceden hızlı dönmez");
            }
        }

        [Test]
        public void TileSlide_IsSlowerAndEasesInAndOut()
        {
            Assert.AreEqual(0.24f, PlacementController.SlideSeconds, 1e-4f);
            Assert.AreEqual(0f, MotionFeel.SlideEase(1, 0f), 1e-4f);
            Assert.AreEqual(1f, MotionFeel.SlideEase(1, 1f), 1e-4f);
            Assert.AreEqual(0.5f, MotionFeel.SlideEase(1, 0.5f), 1e-4f, "Ortada yarı yol");
            Assert.Less(MotionFeel.SlideEase(1, 0.1f), 0.1f, "Yavaş başlar");
            Assert.Greater(MotionFeel.SlideEase(1, 0.9f), 0.9f, "Yavaş biter");
        }

        // ---------- El karosu (UX turu, 2026-12-09: "havada gezdirme, yerleştirme ve döndürme daha smooth") ----------

        [Test]
        public void HandGlide_SlidesToANeighbour_InsteadOfTeleporting()
        {
            var glide = new HandGlide();
            Vector3 a = new Vector3(0f, 0f, 5f), b = Quaternion.Euler(0f, 20f, 0f) * a;
            glide.Snap(a, Quaternion.identity, 1f, false);
            glide.Step(b, Quaternion.identity, 1f, Dt, false);
            Assert.That(Vector3.Distance(glide.Position, a), Is.GreaterThan(0f), "Hareket başladı");
            Assert.That(Vector3.Distance(glide.Position, b), Is.GreaterThan(0.1f), "Ama ışınlanmadı");
            Assert.AreEqual(5f, glide.Position.magnitude, 1e-3f, "Yüzey boyunca kayar, gezegenin içinden geçmez");
            for (int i = 0; i < 30; i++)
            {
                glide.Step(b, Quaternion.identity, 1f, Dt, false);
            }
            Assert.Less(Vector3.Distance(glide.Position, b), 1e-3f, "Yarım saniyede yerine varır");
            Assert.IsFalse(glide.Moving);
        }

        [Test]
        public void HandGlide_FarJump_AppearsInPlace_WithAPop()
        {
            var glide = new HandGlide();
            Vector3 a = new Vector3(0f, 0f, 5f), far = new Vector3(0f, 0f, -5f);
            glide.Snap(a, Quaternion.identity, 1f, false);
            glide.Step(far, Quaternion.identity, 1f, Dt, false);
            Assert.AreEqual(far, glide.Position, "Öbür yüze kaymaz");
            Assert.Less(glide.Scale, 0.7f, "Küçükten belirir");
            Assert.AreEqual(1f, HandGlide.PopScale(HandGlide.PopSeconds));
            float peak = 0f;
            for (float t = 0f; t < HandGlide.PopSeconds; t += 0.005f)
            {
                peak = Mathf.Max(peak, HandGlide.PopScale(t));
            }
            Assert.That(peak, Is.GreaterThan(1f).And.LessThan(1.15f), "Hafifçe taşar, sonra oturur");
        }

        [Test]
        public void HandGlide_LeansGently_WhileMoving_AndStraightensAfter()
        {
            var glide = new HandGlide();
            Vector3 a = new Vector3(0f, 0f, 5f), b = Quaternion.Euler(0f, 15f, 0f) * a;
            glide.Snap(a, Quaternion.identity, 1f, false);
            glide.Step(b, Quaternion.identity, 1f, Dt, true);
            glide.Step(b, Quaternion.identity, 1f, Dt, true);
            float lean = Quaternion.Angle(glide.Rotation, Quaternion.identity);
            Assert.That(lean, Is.GreaterThan(0.5f).And.LessThanOrEqualTo(HandGlide.MaxTiltDegrees + 0.01f), "Hafif eğilir");
            for (int i = 0; i < 60; i++)
            {
                glide.Step(b, Quaternion.identity, 1f, Dt, true);
            }
            Assert.Less(Quaternion.Angle(glide.Rotation, Quaternion.identity), 0.1f, "Durunca düzelir");

            var calm = new HandGlide();
            calm.Snap(a, Quaternion.identity, 1f, false);
            calm.Step(b, Quaternion.identity, 1f, Dt, false);
            Assert.AreEqual(0f, Quaternion.Angle(calm.Rotation, Quaternion.identity), 1e-3f, "Reduce motion: eğilmez");
        }

        [Test]
        public void Landing_FallsFaster_ThenSquashesAndSettles()
        {
            Assert.AreEqual(1f, LandFeel.FallLeft(0f));
            Assert.AreEqual(0f, LandFeel.FallLeft(1f));
            Assert.Greater(LandFeel.FallLeft(0.5f), 0.5f, "Önce yavaş, sonra hızlanır (yerçekimi)");
            Vector2 mid = LandFeel.Squash(LandFeel.SettleSeconds * 0.3f);
            Assert.Greater(mid.x, 1f, "Yana açılır");
            Assert.Less(mid.y, 1f, "Yassılaşır");
            Assert.AreEqual(Vector2.one, LandFeel.Squash(LandFeel.SettleSeconds), "Sonra toparlanır");
            Assert.AreEqual(Vector2.one, LandFeel.Squash(-0.01f), "Düşerken basılmaz");
        }

        [Test]
        public void CameraFlight_StartsGently_SettlesWithoutOvershoot_AndKeepsSpeedOnRetarget()
        {
            // Ege (2026-12-09): "geçişleri daha smooth yap". Yay durgunken yavaş kalkar, hedefi aşmaz, yolda yeni hedefte
            // hızını korur (ani duruş ya da sıçrama yok).
            float smooth = FlightSpring.SmoothTime(0.7f);
            Vector3 pose = Vector3.zero, velocity = Vector3.zero, target = new Vector3(90f, 0f, 0f);
            float dt = 1f / 60f;
            FlightSpring.Step(ref pose, target, ref velocity, smooth, dt);
            float first = pose.x;
            FlightSpring.Step(ref pose, target, ref velocity, smooth, dt);
            Assert.Greater(pose.x - first, first, "İkinci kare ilkinden fazla yol alır: hızlanarak başlar");

            float max = 0f;
            bool settled = false;
            int frames = 2;
            while (!settled && frames < 600)
            {
                settled = FlightSpring.Step(ref pose, target, ref velocity, smooth, dt);
                max = Mathf.Max(max, pose.x);
                frames++;
            }
            Assert.IsTrue(settled);
            Assert.LessOrEqual(max, 90f + FlightSpring.DoneDegrees, "Hedefi aşmaz");
            Assert.Less(frames * dt, 1.4f, "Yaklaşık verilen sürede oturur");
            Assert.AreEqual(target, pose);

            // Yolda hedef değişince hız korunur.
            pose = Vector3.zero;
            velocity = Vector3.zero;
            for (int i = 0; i < 10; i++)
            {
                FlightSpring.Step(ref pose, target, ref velocity, smooth, dt);
            }
            float speed = velocity.x;
            Vector3 before = pose;
            FlightSpring.Step(ref pose, new Vector3(120f, 0f, 0f), ref velocity, smooth, dt);
            Assert.Greater(pose.x - before.x, speed * dt * 0.8f, "Yeni hedefte durup yeniden kalkmaz");
        }

        [Test]
        public void HoverRest_FiresOnce_WhenTheMouseStops_ButNotAfterDragsTurnsOrPlacing()
        {
            var rest = new HoverRest();
            Vector2 at = new Vector2(100f, 100f);
            Assert.IsFalse(rest.Step(0f, at, false, -1f));
            Assert.IsFalse(rest.Step(0.1f, at, false, -1f), "Henüz kısa");
            Assert.IsTrue(rest.Step(HoverRest.RestSeconds + 0.01f, at, false, -1f), "Durunca döner");
            Assert.IsFalse(rest.Step(1f, at, false, -1f), "Aynı duruşta bir kez");

            // Fare kımıldayıp yeniden durunca yine.
            at += new Vector2(20f, 0f);
            Assert.IsFalse(rest.Step(1.1f, at, false, -1f));
            Assert.IsTrue(rest.Step(1.5f, at, false, -1f));

            // Sürükleyerek çevirme sonrası duruş harcanır.
            at += new Vector2(40f, 0f);
            Assert.IsFalse(rest.Step(2f, at, true, -1f));
            Assert.IsFalse(rest.Step(2.1f, at, false, -1f));
            Assert.IsFalse(rest.Step(3f, at, false, -1f), "Sürüklemenin bittiği yerde kamera yarışmaz");

            // Oyuncu tuşla çevirdiyse de.
            at += new Vector2(40f, 0f);
            Assert.IsFalse(rest.Step(4f, at, false, -1f));
            Assert.IsFalse(rest.Step(4.5f, at, false, 4.2f), "Kendi çevirmesi");

            // Karo konunca fare oynamadan dönmez.
            at += new Vector2(40f, 0f);
            Assert.IsFalse(rest.Step(5f, at, false, -1f));
            rest.Spend();
            Assert.IsFalse(rest.Step(6f, at, false, -1f), "Koyduktan sonra");
        }
    }
}

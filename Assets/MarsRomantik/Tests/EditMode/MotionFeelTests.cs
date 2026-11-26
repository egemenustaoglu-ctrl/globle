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
    }
}

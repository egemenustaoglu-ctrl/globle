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

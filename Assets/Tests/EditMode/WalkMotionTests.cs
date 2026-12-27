using Etru.Walking;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class WalkMotionTests
    {
        private static readonly WalkRules Rules = new()
        {
            speed = 2f, acceleration = 10f, degreesPerPixel = 0.1f, minPitch = -60f, maxPitch = 50f
        };

        [Test]
        public void Look_TurnsWithTheMouse_AndStopsAtTheLimits()
        {
            var motion = new WalkMotion(Rules, startYaw: 0f);

            motion.Look(new Vector2(900f, 10000f));
            Assert.That(motion.Yaw, Is.EqualTo(90f).Within(0.001f));
            Assert.That(motion.Pitch, Is.EqualTo(50f));

            motion.Look(new Vector2(0f, -10000f));
            Assert.That(motion.Pitch, Is.EqualTo(-60f));
        }

        [Test]
        public void Walk_GoesWhereHeLooks()
        {
            var motion = new WalkMotion(Rules, startYaw: 90f);

            motion.Walk(Vector2.up, 1f);

            Assert.That(motion.Velocity.x, Is.EqualTo(2f).Within(0.001f));
            Assert.That(motion.Velocity.z, Is.Zero.Within(0.001f));
        }

        [Test]
        public void Walk_Sideways_IsToTheRight()
        {
            var motion = new WalkMotion(Rules, startYaw: 0f);

            motion.Walk(Vector2.right, 1f);

            Assert.That(motion.Velocity.x, Is.EqualTo(2f).Within(0.001f));
        }

        [Test]
        public void Walk_Diagonally_IsNotFaster()
        {
            var motion = new WalkMotion(Rules, startYaw: 0f);

            motion.Walk(Vector2.one, 1f);

            Assert.That(motion.Velocity.magnitude, Is.EqualTo(2f).Within(0.001f));
        }

        [Test]
        public void Walk_SpeedsUpAndStopsGradually()
        {
            var motion = new WalkMotion(Rules, startYaw: 0f);

            motion.Walk(Vector2.up, 0.1f);
            Assert.That(motion.Velocity.magnitude, Is.EqualTo(1f).Within(0.001f));

            motion.Walk(Vector2.zero, 0.05f);
            Assert.That(motion.Velocity.magnitude, Is.EqualTo(0.5f).Within(0.001f));
        }
    }
}

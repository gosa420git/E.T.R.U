using Etru.Driving;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class VanMotionTests
    {
        private static readonly VanRules Rules = new()
        {
            maxSpeed = 10f, reverseSpeed = 4f, acceleration = 5f, braking = 10f, rolling = 2f,
            maxSteer = 45f, steerSpeed = 90f, wheelbase = 2f, corneringGrip = 8f, sideGrip = 20f
        };

        private static readonly Vector2 Gas = Vector2.up;
        private static readonly Vector2 Brake = Vector2.down;

        [Test]
        public void Gas_SpeedsUp_AndStopsAtTheLimit()
        {
            var motion = new VanMotion(Rules);

            motion.Step(Gas, 0f, 0f, 1f);
            Assert.That(motion.ForwardSpeed, Is.EqualTo(5f).Within(0.001f));

            motion.Step(Gas, 9f, 0f, 1f);
            Assert.That(motion.ForwardSpeed, Is.EqualTo(10f).Within(0.001f));
        }

        [Test]
        public void Brake_StopsFirst_ThenReverses()
        {
            var motion = new VanMotion(Rules);

            motion.Step(Brake, 5f, 0f, 1f);
            Assert.That(motion.ForwardSpeed, Is.Zero);

            motion.Step(Brake, 0f, 0f, 10f);
            Assert.That(motion.ForwardSpeed, Is.EqualTo(-4f).Within(0.001f));
        }

        [Test]
        public void NoPedal_RollsToAStop()
        {
            var motion = new VanMotion(Rules);

            motion.Step(Vector2.zero, 5f, 0f, 1f);

            Assert.That(motion.ForwardSpeed, Is.EqualTo(3f).Within(0.001f));
        }

        [Test]
        public void Steering_DoesNotTurnAStandingVan()
        {
            var motion = new VanMotion(Rules);

            motion.Step(Vector2.right, 0f, 0f, 1f);

            Assert.That(motion.Steer, Is.EqualTo(45f).Within(0.001f));
            Assert.That(motion.TurnRate, Is.Zero);
        }

        [Test]
        public void Steering_TurnsTheOtherWayInReverse()
        {
            var motion = new VanMotion(Rules);

            motion.Step(new Vector2(1f, 1f), 1f, 0f, 0.5f);
            Assert.That(motion.TurnRate, Is.Positive);

            motion.Step(new Vector2(1f, -1f), -1f, 0f, 0.5f);
            Assert.That(motion.TurnRate, Is.Negative);
        }

        [Test]
        public void FastTurns_AreWider()
        {
            var motion = new VanMotion(Rules);

            motion.Step(new Vector2(1f, 1f), 10f, 0f, 1f);

            // The tyres hold 8 m/s2, so at 10 m/s it turns no faster than 0.8 radians per second.
            Assert.That(motion.TurnRate, Is.EqualTo(0.8f).Within(0.001f));
            Assert.That(motion.Cornering, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void Crash_ContinuesFromTheSpeedThatIsLeft()
        {
            var motion = new VanMotion(Rules);
            motion.Step(Gas, 9f, 0f, 1f);

            motion.Step(Gas, 0f, 0f, 0.1f);

            Assert.That(motion.ForwardSpeed, Is.EqualTo(0.5f).Within(0.001f));
        }
    }
}

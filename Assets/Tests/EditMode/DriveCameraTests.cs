using Etru.Driving;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class DriveCameraTests
    {
        private static readonly ChaseRules Rules = new()
        {
            restPitch = 15f, minPitch = 5f, maxPitch = 50f, degreesPerPixel = 0.1f,
            followSharpness = 5f, returnDelay = 1f, returnSharpness = 5f,
            clearDistance = 4f, roofLift = 2f
        };

        [Test]
        public void Orbit_SwingsBehindTheVan()
        {
            var orbit = new ChaseOrbit(Rules, vanYaw: 0f);

            orbit.Tick(90f, Vector2.zero, isMoving: true, 0.1f);
            Assert.That(orbit.Yaw, Is.GreaterThan(10f).And.LessThan(90f));

            orbit.Tick(90f, Vector2.zero, isMoving: true, 10f);
            Assert.That(orbit.Yaw, Is.EqualTo(90f).Within(0.01f));
        }

        [Test]
        public void Orbit_KeepsThePlayersView_WhileTheVanStands()
        {
            var orbit = new ChaseOrbit(Rules, vanYaw: 0f);

            orbit.Tick(0f, new Vector2(300f, 0f), isMoving: false, 0.1f);
            orbit.Tick(0f, Vector2.zero, isMoving: false, 10f);

            Assert.That(orbit.Yaw, Is.EqualTo(30f).Within(0.01f));
        }

        [Test]
        public void Orbit_ReturnsAfterAWhile_WhenTheVanMoves()
        {
            var orbit = new ChaseOrbit(Rules, vanYaw: 0f);
            orbit.Tick(0f, new Vector2(300f, -100f), isMoving: true, 0.1f);

            orbit.Tick(0f, Vector2.zero, isMoving: true, 0.5f);
            Assert.That(orbit.Yaw, Is.EqualTo(30f).Within(0.01f));

            orbit.Tick(0f, Vector2.zero, isMoving: true, 10f);
            Assert.That(orbit.Yaw, Is.Zero.Within(0.01f));
            Assert.That(orbit.Pitch, Is.EqualTo(15f).Within(0.01f));
        }

        [Test]
        public void Orbit_NeverLooksFromBelowTheRoad()
        {
            var orbit = new ChaseOrbit(Rules, vanYaw: 0f);

            orbit.Tick(0f, new Vector2(0f, 10000f), isMoving: false, 0.1f);

            Assert.That(orbit.Pitch, Is.EqualTo(5f));
        }

        [Test]
        public void Orbit_RisesOverTheRoof_OnlyWhenAWallPushesTheCameraIn()
        {
            var orbit = new ChaseOrbit(Rules, vanYaw: 0f);

            Assert.That(orbit.Lift(7f), Is.Zero);
            Assert.That(orbit.Lift(4f), Is.Zero);
            Assert.That(orbit.Lift(2f), Is.EqualTo(1f).Within(0.001f));
            Assert.That(orbit.Lift(0f), Is.EqualTo(2f).Within(0.001f));
        }

        [Test]
        public void Glide_StartsAndEndsAtTheTwoViews_AndBendsBetweenThem()
        {
            var from = new Pose(Vector3.zero, Quaternion.identity);
            var to = new Pose(new Vector3(0f, 0f, 10f), Quaternion.identity);
            var bend = new Vector3(4f, 0f, 5f);
            var glide = new CameraGlide(seconds: 1f);

            Assert.That(glide.Between(from, to, bend).position, Is.EqualTo(from.position));

            glide.Tick(0.5f);
            Assert.That(glide.IsDone, Is.False);
            Assert.That(glide.Between(from, to, bend).position.x, Is.EqualTo(2f).Within(0.001f));

            glide.Tick(0.5f);
            Assert.That(glide.IsDone, Is.True);
            Assert.That(glide.Between(from, to, bend).position, Is.EqualTo(to.position));
        }
    }
}

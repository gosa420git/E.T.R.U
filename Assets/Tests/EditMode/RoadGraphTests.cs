using Etru.Route;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class RoadGraphTests
    {
        // A square block: 0 (0,0), 1 (100,0), 2 (100,100), 3 (0,100), and a long way round from 1 over 4 to 2.
        private static RoadGraph Block() => new(
            new[] { new Vector2(0f, 0f), new Vector2(100f, 0f), new Vector2(100f, 100f), new Vector2(0f, 100f), new Vector2(300f, 50f) },
            new[] { 0, 1, 1, 2, 2, 3, 3, 0, 1, 4, 4, 2 });

        [Test]
        public void Nearest_FindsThePointOnTheRoad()
        {
            Vector2 onRoad = Block().Nearest(new Vector2(40f, -7f), out int edge);

            Assert.That(edge, Is.EqualTo(0));
            Assert.That(onRoad.x, Is.EqualTo(40f).Within(0.001f));
            Assert.That(onRoad.y, Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void Route_GoesTheShortWayRoundTheCorner()
        {
            var path = new Vector2[16];
            int count = Block().FindRoute(new Vector2(50f, -5f), new Vector2(105f, 60f), path);

            Assert.That(count, Is.EqualTo(5));
            Assert.That(path[2], Is.EqualTo(new Vector2(100f, 0f)), "it turns at the corner");
            Assert.That(path[3].x, Is.EqualTo(100f).Within(0.001f));
            Assert.That(path[3].y, Is.EqualTo(60f).Within(0.001f));
            Assert.That(path[4], Is.EqualTo(new Vector2(105f, 60f)));
        }

        [Test]
        public void Route_OnOnePieceOfRoad_HasNoCrossings()
        {
            var path = new Vector2[16];
            int count = Block().FindRoute(new Vector2(10f, 3f), new Vector2(90f, 3f), path);

            Assert.That(count, Is.EqualTo(4));
        }

        [Test]
        public void Route_WithAShortBuffer_IsEmpty()
        {
            Assert.That(Block().FindRoute(Vector2.zero, Vector2.one, new Vector2[3]), Is.EqualTo(0));
        }
    }
}

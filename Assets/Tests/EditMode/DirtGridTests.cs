using Etru.Cleaning;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class DirtGridTests
    {
        private static DirtGrid CreateTwoPoints() =>
            new(new[] { Vector3.zero, Vector3.right }, new[] { 1f, 1f }, visibleThreshold: 0.3f);

        [Test]
        public void Clean_RemovesOnlyDirtInsideRadius()
        {
            DirtGrid grid = CreateTwoPoints();

            Assert.That(grid.Clean(Vector3.zero, 0.5f, 0.4f), Is.True);
            Assert.That(grid[0], Is.EqualTo(0.6f).Within(0.0001f));
            Assert.That(grid[1], Is.EqualTo(1f));
        }

        [Test]
        public void Area_ShrinksOnlyWhenDirtIsNoLongerVisible()
        {
            DirtGrid grid = CreateTwoPoints();

            grid.Clean(Vector3.zero, 0.5f, 0.5f);
            Assert.That(grid.RemainingArea, Is.EqualTo(2));

            grid.Clean(Vector3.zero, 0.5f, 0.25f);

            Assert.That(grid[0], Is.EqualTo(0.25f).Within(0.0001f));
            Assert.That(grid.RemainingArea, Is.EqualTo(1));
        }

        [Test]
        public void Clean_FarAway_ChangesNothing()
        {
            DirtGrid grid = CreateTwoPoints();

            Assert.That(grid.Clean(Vector3.up * 10f, 0.5f, 1f), Is.False);
            Assert.That(grid.RemainingArea, Is.EqualTo(grid.InitialArea));
        }
    }
}

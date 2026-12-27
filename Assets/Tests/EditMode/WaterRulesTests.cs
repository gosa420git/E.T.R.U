using Etru.Cleaning;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class WaterRulesTests
    {
        private static readonly WaterRules Rules = new()
        {
            clean = Color.blue,
            yellow = Color.yellow,
            brown = Color.black,
            mlForFullYellow = 100f,
            maxYellow = 1f,
            maxBrown = 0.5f
        };

        /// <summary>Mixing colours rounds the last digits.</summary>
        private static void AssertSame(Color actual, Color expected) =>
            Assert.That(((Vector4)(actual - expected)).magnitude, Is.LessThan(0.001f), $"{actual} is not {expected}");

        [Test]
        public void Water_IsCleanAtFirst() =>
            AssertSame(Rules.ColorFor(0f, 0f), Color.blue);

        [Test]
        public void Water_TurnsYellow_AndStopsAtFullYellow()
        {
            AssertSame(Rules.ColorFor(50f, 0f), Color.Lerp(Color.blue, Color.yellow, 0.5f));
            AssertSame(Rules.ColorFor(500f, 0f), Color.yellow);
        }

        [Test]
        public void Water_TurnsPartlyBrown_WithWashedDirt() =>
            AssertSame(Rules.ColorFor(100f, 1f), Color.Lerp(Color.yellow, Color.black, 0.5f));
    }
}

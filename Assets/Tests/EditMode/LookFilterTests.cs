using Etru.Cleaning;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class LookFilterTests
    {
        private const float Frame = 0.02f;

        private static LookFilter Create() =>
            new(new LookRules { freeSpeed = 1000f, maxSpeedUp = 2f, maxSpeed = 5000f });

        [Test]
        public void NormalMovement_PassesUnchanged()
        {
            var delta = new Vector2(3f, -15f);

            Assert.That(Create().Apply(delta, Frame), Is.EqualTo(delta));
        }

        [Test]
        public void SuddenJump_IsCutDown()
        {
            LookFilter filter = Create();
            filter.Apply(new Vector2(0f, -5f), Frame);

            Vector2 result = filter.Apply(new Vector2(0f, -500f), Frame);

            Assert.That(result.y, Is.EqualTo(-20f).Within(0.001f));
        }

        [Test]
        public void FastFlick_PassesWhenItBuildsUp()
        {
            LookFilter filter = Create();
            filter.Apply(new Vector2(20f, 0f), Frame);
            filter.Apply(new Vector2(40f, 0f), Frame);

            Assert.That(filter.Apply(new Vector2(75f, 0f), Frame).x, Is.EqualTo(75f).Within(0.001f));
        }

        [Test]
        public void SlowFrame_MayMoveFurther()
        {
            Assert.That(Create().Apply(new Vector2(90f, 0f), 0.1f).x, Is.EqualTo(90f).Within(0.001f));
        }
    }
}

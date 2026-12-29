using Etru.Mission;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class BladderHoldTests
    {
        [Test]
        public void BeforeTheTime_NothingLeaks()
        {
            var hold = new BladderHold(10f, 5f, 150f);

            float left = hold.Tick(9f, 400f);

            Assert.That(left, Is.EqualTo(400f));
            Assert.That(hold.IsLeaking, Is.False);
            Assert.That(hold.RemainingSeconds, Is.EqualTo(1f).Within(1e-4));
        }

        [Test]
        public void AfterTheTime_ItLeaksSlowly()
        {
            var hold = new BladderHold(10f, 5f, 150f);
            hold.Tick(10f, 400f);

            float left = hold.Tick(4f, 400f);

            Assert.That(hold.IsLeaking, Is.True);
            Assert.That(left, Is.EqualTo(380f).Within(1e-4));
            Assert.That(hold.LeakedMl, Is.EqualTo(20f).Within(1e-4));
        }

        [Test]
        public void TheFrameThatCrossesTheTime_LeaksOnlyForTheRest()
        {
            var hold = new BladderHold(10f, 5f, 150f);
            hold.Tick(9f, 400f);

            float left = hold.Tick(3f, 400f);

            Assert.That(left, Is.EqualTo(390f).Within(1e-4));
        }

        [Test]
        public void Leaking_StopsAtWhatIsKept()
        {
            var hold = new BladderHold(0f, 5f, 150f);

            float left = hold.Tick(1000f, 400f);

            Assert.That(left, Is.EqualTo(150f).Within(1e-4));
            Assert.That(hold.LeakedMl, Is.EqualTo(250f).Within(1e-4));
            Assert.That(hold.Tick(10f, left), Is.EqualTo(150f).Within(1e-4));
        }

        [Test]
        public void ALowBladder_DoesNotLeakAtAll()
        {
            var hold = new BladderHold(0f, 5f, 150f);

            Assert.That(hold.Tick(10f, 100f), Is.EqualTo(100f));
            Assert.That(hold.LeakedMl, Is.EqualTo(0f));
        }
    }
}

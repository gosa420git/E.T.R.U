using Etru.Walking;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class FocusHoldTests
    {
        private const string Door = "door";
        private const string Van = "van";

        [Test]
        public void ShortLoss_DoesNotDropTheThing()
        {
            var hold = new FocusHold<string>(keepSeconds: 0.2f);

            hold.Tick(Door, true, 0.1f);

            Assert.That(hold.Tick(null, true, 0.1f), Is.EqualTo(Door));
            Assert.That(hold.Tick(Door, true, 0.1f), Is.EqualTo(Door));
            Assert.That(hold.Tick(null, true, 0.15f), Is.EqualTo(Door));
        }

        [Test]
        public void LongLoss_DropsTheThing()
        {
            var hold = new FocusHold<string>(keepSeconds: 0.2f);

            hold.Tick(Door, true, 0.1f);
            hold.Tick(null, true, 0.15f);

            Assert.That(hold.Tick(null, true, 0.15f), Is.Null);
        }

        [Test]
        public void AnotherThing_IsChosenAtOnce()
        {
            var hold = new FocusHold<string>(keepSeconds: 0.2f);

            hold.Tick(Door, true, 0.1f);

            Assert.That(hold.Tick(Van, true, 0.01f), Is.EqualTo(Van));
        }

        [Test]
        public void ThingThatCannotBeUsedAnyMore_IsDroppedAtOnce()
        {
            var hold = new FocusHold<string>(keepSeconds: 0.2f);

            hold.Tick(Door, true, 0.1f);

            Assert.That(hold.Tick(null, false, 0.01f), Is.Null);
        }

        [Test]
        public void Forget_DropsTheThing()
        {
            var hold = new FocusHold<string>(keepSeconds: 0.2f);

            hold.Tick(Door, true, 0.1f);
            hold.Forget();

            Assert.That(hold.Current, Is.Null);
        }
    }
}

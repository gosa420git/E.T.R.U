using Etru.Cleaning;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class BladderTests
    {
        [Test]
        public void Drain_TakesRequestedAmount()
        {
            var bladder = new Bladder(500f, 500f);

            Assert.That(bladder.Drain(100f), Is.EqualTo(100f));
            Assert.That(bladder.CurrentMl, Is.EqualTo(400f));
            Assert.That(bladder.Fill, Is.EqualTo(0.8f).Within(0.0001f));
        }

        [Test]
        public void Drain_ReturnsOnlyWhatIsLeft()
        {
            var bladder = new Bladder(500f, 30f);

            Assert.That(bladder.Drain(100f), Is.EqualTo(30f));
            Assert.That(bladder.IsEmpty, Is.True);
        }

        [Test]
        public void Add_FillsUpToCapacity()
        {
            var bladder = new Bladder(500f, 450f);

            Assert.That(bladder.Add(100f), Is.EqualTo(50f));
            Assert.That(bladder.Fill, Is.EqualTo(1f));
            Assert.That(bladder.Add(-20f), Is.EqualTo(0f));
        }

        [Test]
        public void Start_IsLimitedToCapacity()
        {
            Assert.That(new Bladder(500f, 900f).CurrentMl, Is.EqualTo(500f));
        }
    }
}

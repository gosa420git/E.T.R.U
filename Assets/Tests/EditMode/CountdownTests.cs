using Etru.Cleaning;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class CountdownTests
    {
        [Test]
        public void Limit_RunsOut()
        {
            var countdown = new Countdown(2f);

            countdown.Tick(1.5f);
            Assert.That(countdown.IsOver, Is.False);

            countdown.Tick(1f);
            Assert.That(countdown.IsOver, Is.True);
            Assert.That(countdown.RemainingSeconds, Is.Zero);
        }

        [Test]
        public void ZeroLimit_NeverRunsOut()
        {
            var countdown = new Countdown(0f);

            countdown.Tick(1000f);

            Assert.That(countdown.HasLimit, Is.False);
            Assert.That(countdown.IsOver, Is.False);
        }
    }
}

using Etru.Cleaning;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class CoverStackTests
    {
        private static CoverStack Closed() => new(lidStartsDown: true, seatStartsDown: true, liftSeconds: 0.5f);

        [Test]
        public void Lift_TakesTheLidFirst_ThenTheSeat()
        {
            CoverStack stack = Closed();

            stack.LiftNext();
            stack.Tick(1f);
            Assert.That(stack.LidOpenness, Is.EqualTo(1f));
            Assert.That(stack.SeatOpenness, Is.Zero);

            stack.LiftNext();
            stack.Tick(1f);
            Assert.That(stack.SeatOpenness, Is.EqualTo(1f));
        }

        [Test]
        public void Tick_MovesSlowly_AndOnlyWhatIsLifted()
        {
            CoverStack stack = Closed();
            Assert.That(stack.Tick(1f), Is.False);

            stack.LiftNext();

            Assert.That(stack.Tick(0.25f), Is.True);
            Assert.That(stack.LidOpenness, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(stack.IsLidDown, Is.False);
        }

        [Test]
        public void ClosedLid_MeansThatTheSeatIsDown()
        {
            var stack = new CoverStack(lidStartsDown: true, seatStartsDown: false, liftSeconds: 0.5f);

            Assert.That(stack.IsLidDown, Is.True);
            Assert.That(stack.SeatOpenness, Is.Zero);
        }

        [Test]
        public void OpenToilet_HasNothingToLift()
        {
            var stack = new CoverStack(lidStartsDown: false, seatStartsDown: false, liftSeconds: 0.5f);

            stack.LiftNext();

            Assert.That(stack.LidOpenness, Is.EqualTo(1f));
            Assert.That(stack.SeatOpenness, Is.EqualTo(1f));
            Assert.That(stack.Tick(1f), Is.False);
        }
    }
}

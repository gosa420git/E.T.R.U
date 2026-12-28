using Etru.Mission;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class JourneyTests
    {
        [SetUp]
        public void SetUp() => Journey.Reset();

        [TearDown]
        public void TearDown() => Journey.Reset();

        [Test]
        public void Restart_BringsBackWhatHeHadAtTheDoor()
        {
            Journey.Payday(900);
            Journey.BladderMl = 40f;
            Journey.EnterScene("Pub");

            Journey.Wallet.TrySpend(450);
            Journey.BladderMl = 270f;
            Journey.EnterScene("Pub");

            Assert.That(Journey.Wallet.Dinars, Is.EqualTo(900));
            Assert.That(Journey.BladderMl, Is.EqualTo(40f));
        }

        [Test]
        public void NextScene_KeepsWhatHeHasNow()
        {
            Journey.EnterScene("PostOffice");
            Journey.Payday(1400);
            Journey.EnterScene("City");

            Assert.That(Journey.Wallet.Dinars, Is.EqualTo(1400));
            Assert.That(Journey.HasBeenPaid, Is.True);
        }

        [Test]
        public void Reset_StartsTheStoryAgain()
        {
            Journey.Current = Journey.Leg.ToRaft;
            Journey.Payday(400);

            Journey.Reset();

            Assert.That(Journey.Current, Is.EqualTo(Journey.Leg.ToPostOffice));
            Assert.That(Journey.Wallet.Dinars, Is.EqualTo(0));
        }
    }
}

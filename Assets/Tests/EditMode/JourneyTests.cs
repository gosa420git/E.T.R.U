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
        public void FirstScene_FillsTheBladder_OnlyOnce()
        {
            Journey.EnterScene("Office", 500f);
            Journey.BladderMl = 120f;
            Journey.EnterScene("City", 500f);

            Assert.That(Journey.BladderMl, Is.EqualTo(120f));
        }

        [Test]
        public void Restart_BringsBackWhatHeHadAtTheDoor()
        {
            Journey.EnterScene("PostOffice", 500f);
            Journey.Payday(900);
            Journey.BladderMl = 40f;
            Journey.EnterScene("Pub", 500f);

            Journey.Wallet.TrySpend(450);
            Journey.BladderMl = 270f;
            Journey.EnterScene("Pub", 500f);

            Assert.That(Journey.Wallet.Dinars, Is.EqualTo(900));
            Assert.That(Journey.BladderMl, Is.EqualTo(40f));
        }

        [Test]
        public void Restart_BringsBackTheGasHeHadAtTheDoor()
        {
            Journey.EnterScene("City", 500f);
            Journey.GasFill = 0.85f;
            Journey.EnterScene("City", 500f);

            Assert.That(Journey.GasFill, Is.EqualTo(0f));
        }

        [Test]
        public void NextScene_KeepsTheGas()
        {
            Journey.EnterScene("City", 500f);
            Journey.GasFill = 0.85f;
            Journey.EnterScene("Theatre", 500f);

            Assert.That(Journey.GasFill, Is.EqualTo(0.85f));
        }

        [Test]
        public void NextScene_KeepsWhatHeHasNow()
        {
            Journey.EnterScene("PostOffice", 500f);
            Journey.Payday(1400);
            Journey.EnterScene("City", 500f);

            Assert.That(Journey.Wallet.Dinars, Is.EqualTo(1400));
            Assert.That(Journey.HasBeenPaid, Is.True);
        }

        [Test]
        public void Reset_StartsTheStoryAgain()
        {
            Journey.Current = Journey.Leg.ToRaft;
            Journey.Payday(400);
            Journey.GasFill = 0.5f;

            Journey.Reset();

            Assert.That(Journey.Current, Is.EqualTo(Journey.Leg.ToPostOffice));
            Assert.That(Journey.Wallet.Dinars, Is.EqualTo(0));
            Assert.That(Journey.GasFill, Is.EqualTo(0f));
        }
    }
}

using Etru.Mission;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class CheckpointTests
    {
        [SetUp]
        public void SetUp() => Journey.Reset();

        [TearDown]
        public void TearDown() => Journey.Reset();

        [Test]
        public void Text_RoundTrips()
        {
            var saved = new Checkpoint("City", Journey.Leg.ToRaft, 1350, 287.5f, 0.85f, true);

            Assert.That(Checkpoint.TryParse(saved.ToText(), out Checkpoint loaded), Is.True);
            Assert.That(loaded, Is.EqualTo(saved));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("rubbish")]
        [TestCase("2|City|0|0|0|0|0")]
        [TestCase("1||0|0|0|0|0")]
        [TestCase("1|City|9|0|0|0|0")]
        [TestCase("1|City|0|-5|0|0|0")]
        [TestCase("1|City|0|0|abc|0|0")]
        [TestCase("1|City|0|0|0|0|yes")]
        public void BrokenText_IsNoSave(string text)
        {
            Assert.That(Checkpoint.TryParse(text, out _), Is.False);
        }

        [Test]
        public void EnterScene_SaysWhenHeWalkedInFromElsewhere()
        {
            Assert.That(Journey.EnterScene("Office", 500f), Is.True);
            Assert.That(Journey.EnterScene("Office", 500f), Is.False, "a restart is no new checkpoint");
            Assert.That(Journey.EnterScene("City", 500f), Is.True);
        }

        [Test]
        public void Resume_BringsBackTheSavedDoor_AndDoesNotRefillTheBladder()
        {
            Journey.EnterScene("Office", 500f);
            Journey.Current = Journey.Leg.ToPub;
            Journey.Payday(900);
            Journey.BladderMl = 60f;
            Journey.GasFill = 0.4f;
            Checkpoint saved = Journey.Snapshot("City");

            Journey.Reset();
            Journey.Resume(saved);
            Journey.EnterScene("City", 500f);

            Assert.That(Journey.Current, Is.EqualTo(Journey.Leg.ToPub));
            Assert.That(Journey.Wallet.Dinars, Is.EqualTo(900));
            Assert.That(Journey.BladderMl, Is.EqualTo(60f));
            Assert.That(Journey.GasFill, Is.EqualTo(0.4f));
            Assert.That(Journey.HasBeenPaid, Is.True);
        }
    }
}

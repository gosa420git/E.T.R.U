using Etru.Tutorial;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class TutorialLogTests
    {
        [Test]
        public void Tip_IsShownOnlyTheFirstTime()
        {
            var log = new TutorialLog();

            Assert.That(log.Raise("walk"), Is.True);
            Assert.That(log.Raise("walk"), Is.False);
            Assert.That(log.WaitingCount, Is.EqualTo(1));
        }

        [Test]
        public void Tips_ComeOutInTheOrderTheyHappened()
        {
            var log = new TutorialLog();
            log.Raise("walk");
            log.Raise("bladder");

            Assert.That(log.TryNext(out string first), Is.True);
            Assert.That(log.TryNext(out string second), Is.True);
            Assert.That(log.TryNext(out _), Is.False);
            Assert.That(first, Is.EqualTo("walk"));
            Assert.That(second, Is.EqualTo("bladder"));
        }

        [Test]
        public void SavedText_RemembersTheTipsAlreadyMet()
        {
            var log = new TutorialLog();
            log.Raise("walk");
            log.Raise("squeeze");

            TutorialLog loaded = TutorialLog.FromText(log.ToText());

            Assert.That(loaded.HasSeen("squeeze"), Is.True);
            Assert.That(loaded.Raise("walk"), Is.False);
            Assert.That(loaded.WaitingCount, Is.EqualTo(0));
        }

        [Test]
        public void Clear_MakesEveryTipNewAgain()
        {
            var log = TutorialLog.FromText("walk,van");
            log.Clear();

            Assert.That(log.HasSeen("van"), Is.False);
            Assert.That(log.Raise("van"), Is.True);
        }
    }
}

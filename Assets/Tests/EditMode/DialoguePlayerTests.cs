using Etru.Dialogues;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class DialoguePlayerTests
    {
        private static readonly DialogueLine[] TwoLines =
        {
            new() { speakerKey = "a", textKey = "short" },
            new() { speakerKey = "b", textKey = "a much longer line" }
        };

        private static DialoguePlayer Player() =>
            new(new ReadingPace { secondsPerCharacter = 0.1f, minSeconds = 1f }, key => key);

        [Test]
        public void Nothing_IsPlaying_AtFirst()
        {
            DialoguePlayer player = Player();
            player.Tick(1f);

            Assert.That(player.IsPlaying, Is.False);
            Assert.That(player.Current, Is.Null);
        }

        [Test]
        public void Lines_FollowEachOther_AndLongOnesStayLonger()
        {
            DialoguePlayer player = Player();
            player.Play(TwoLines);
            Assert.That(player.Current?.textKey, Is.EqualTo("short"));

            player.Tick(1.01f);
            Assert.That(player.Current?.textKey, Is.EqualTo("a much longer line"));

            player.Tick(1.5f);
            Assert.That(player.IsPlaying, Is.True);

            player.Tick(0.5f);
            Assert.That(player.IsPlaying, Is.False);
        }

        [Test]
        public void Skip_GoesToTheNextLine_AndGivesItFullTime()
        {
            DialoguePlayer player = Player();
            player.Play(TwoLines);
            player.Tick(0.9f);

            player.Skip();
            player.Tick(1.5f);

            Assert.That(player.Current?.textKey, Is.EqualTo("a much longer line"));
            player.Skip();
            Assert.That(player.IsPlaying, Is.False);
        }
    }
}

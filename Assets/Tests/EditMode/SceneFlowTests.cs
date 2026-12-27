using Etru.Core;
using Etru.Mission;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class SceneFlowTests
    {
        [Test]
        public void Fade_StartsBlack_AndClearsUp()
        {
            var fade = new Fade(seconds: 0.5f);
            Assert.That(fade.Darkness, Is.EqualTo(1f));
            Assert.That(fade.IsDark, Is.False);

            fade.Tick(0.25f);
            Assert.That(fade.Darkness, Is.EqualTo(0.5f).Within(0.001f));
        }

        [Test]
        public void Fade_IsDark_OnlyAfterGoingDark()
        {
            var fade = new Fade(seconds: 0.5f);
            fade.Tick(1f);

            fade.GoDark();
            fade.Tick(0.25f);
            Assert.That(fade.IsDark, Is.False);

            fade.Tick(0.25f);
            Assert.That(fade.IsDark, Is.True);
        }

        [Test]
        public void Phone_RingsAndPauses()
        {
            var pattern = new RingPattern { ringSeconds = 1f, quietSeconds = 2f };

            Assert.That(pattern.IsRingingAt(0.5f), Is.True);
            Assert.That(pattern.IsRingingAt(1.5f), Is.False);
            Assert.That(pattern.IsRingingAt(3.5f), Is.True);
        }
    }
}

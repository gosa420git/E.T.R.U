using Etru.Core;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class RestartPointTests
    {
        [TearDown]
        public void Forget() => RestartPoint.Forget();

        [Test]
        public void Toilet_IsRemembered_OnlyForItsScene()
        {
            RestartPoint.ReachToilet("BossToilet");

            Assert.That(RestartPoint.IsAtToilet("BossToilet"), Is.True);
            Assert.That(RestartPoint.IsAtToilet("PostOffice"), Is.False);
        }

        [Test]
        public void Forget_StartsTheNextSceneAtItsDoor()
        {
            RestartPoint.ReachToilet("PostOffice");
            RestartPoint.Forget();

            Assert.That(RestartPoint.IsAtToilet("PostOffice"), Is.False);
        }
    }
}

using System;
using Etru.Money;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class WalletTests
    {
        [Test]
        public void TrySpend_PaysWhenThereIsEnough()
        {
            var wallet = new Wallet(500);

            Assert.That(wallet.TrySpend(300), Is.True);
            Assert.That(wallet.Dinars, Is.EqualTo(200));
        }

        [Test]
        public void TrySpend_TakesNothingWhenItIsTooDear()
        {
            var wallet = new Wallet(200);

            Assert.That(wallet.TrySpend(250), Is.False);
            Assert.That(wallet.Dinars, Is.EqualTo(200));
        }

        [Test]
        public void Earn_AddsUp()
        {
            var wallet = new Wallet();
            wallet.Earn(900);
            wallet.Earn(100);

            Assert.That(wallet.Dinars, Is.EqualTo(1000));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Earn(-1));
        }
    }
}

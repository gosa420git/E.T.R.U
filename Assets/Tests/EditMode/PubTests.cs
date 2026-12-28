using Etru.Mission.Report;
using Etru.Pub;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class PubTests
    {
        private static readonly Beer Light = new() { nameKey = "beer.light", price = 200, fillMl = 90f };
        private static readonly Beer Dark = new() { nameKey = "beer.dark", price = 450, fillMl = 230f };

        [Test]
        public void Order_IsServedWhenHeCanPay()
        {
            Assert.That(BarRules.Check(Light, 200, 0.2f, 0.97f), Is.EqualTo(OrderResult.Served));
        }

        [Test]
        public void Order_NeedsEnoughMoney()
        {
            Assert.That(BarRules.Check(Dark, 400, 0.2f, 0.97f), Is.EqualTo(OrderResult.NotEnoughMoney));
        }

        [Test]
        public void Order_StopsAtAFullBladder_EvenWithMoney()
        {
            Assert.That(BarRules.Check(Light, 5000, 0.98f, 0.97f), Is.EqualTo(OrderResult.BladderFull));
        }

        [Test]
        public void CanAffordAny_LooksAtTheCheapestBeer()
        {
            Beer[] beers = { Dark, Light };

            Assert.That(BarRules.CanAffordAny(beers, 200), Is.True);
            Assert.That(BarRules.CanAffordAny(beers, 199), Is.False);
        }

        [Test]
        public void Drinking_PoursTheWholeBeerEvenly()
        {
            var drinking = new Drinking(Dark, seconds: 2f);

            Assert.That(drinking.Tick(1f), Is.EqualTo(115f).Within(0.001f));
            Assert.That(drinking.IsDone, Is.False);
            Assert.That(drinking.Tick(5f), Is.EqualTo(115f).Within(0.001f));
            Assert.That(drinking.IsDone, Is.True);
            Assert.That(drinking.Tick(1f), Is.EqualTo(0f));
        }

        [Test]
        public void DearerBeer_FillsTheBladderInFewerRounds()
        {
            const float target = 400f;
            int Rounds(Beer beer) => (int)System.Math.Ceiling(target / beer.fillMl);

            Assert.That(Rounds(Dark), Is.LessThan(Rounds(Light)));
        }

        [Test]
        public void Wages_FollowTheVerdict()
        {
            WageRules wages = WageRules.Default;

            Assert.That(wages.PayFor(Verdict.Failed), Is.LessThan(wages.PayFor(Verdict.Passed)));
            Assert.That(wages.PayFor(Verdict.Passed), Is.LessThan(wages.PayFor(Verdict.Excellent)));
            Assert.That(default(WageRules).PayFor(Verdict.Excellent), Is.EqualTo(0));
        }
    }
}

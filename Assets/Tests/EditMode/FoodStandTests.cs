using Etru.Food;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class FoodStandTests
    {
        private static readonly Dish Burrito = new() { nameKey = "dish.beanBurrito", price = 350, gas = 0.85f, eatSeconds = 5f };

        [Test]
        public void Order_IsPaidWhenHeHasTheMoney()
        {
            Assert.That(StandRules.Check(Burrito, 350, 0f, 0.97f, givesOnTab: true), Is.EqualTo(StandOrder.Paid));
        }

        [Test]
        public void Order_GoesOnTabWhenTheMoneyIsShort()
        {
            Assert.That(StandRules.Check(Burrito, 100, 0f, 0.97f, givesOnTab: true), Is.EqualTo(StandOrder.OnTab));
        }

        [Test]
        public void Order_NeedsMoney_WhenTheVendorGivesNothingOnTab()
        {
            Assert.That(StandRules.Check(Burrito, 100, 0f, 0.97f, givesOnTab: false), Is.EqualTo(StandOrder.NotEnoughMoney));
        }

        [Test]
        public void Order_StopsAtAFullBelly_EvenWithMoney()
        {
            Assert.That(StandRules.Check(Burrito, 5000, 0.98f, 0.97f, givesOnTab: true), Is.EqualTo(StandOrder.Full));
        }

        [Test]
        public void Burrito_BringsAnEmptyBellyToWhereTheTheatreStarts()
        {
            Assert.That(StandRules.GasAfter(0f, Burrito), Is.EqualTo(0.85f).Within(0.0001f));
        }

        [Test]
        public void Gas_NeverGoesAboveAFullBelly()
        {
            Assert.That(StandRules.GasAfter(0.5f, Burrito), Is.EqualTo(1f));
        }

        [Test]
        public void Eating_FillsTheGasEvenly()
        {
            var eating = new Eating(Burrito, 0.1f);

            Assert.That(eating.Tick(2.5f), Is.EqualTo(0.525f).Within(0.0001f));
            Assert.That(eating.IsDone, Is.False);
            Assert.That(eating.Tick(10f), Is.EqualTo(0.95f).Within(0.0001f));
            Assert.That(eating.IsDone, Is.True);
            Assert.That(eating.Progress, Is.EqualTo(1f));
        }
    }
}

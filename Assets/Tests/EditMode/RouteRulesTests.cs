using Etru.Route;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class RouteRulesTests
    {
        [TestCase(false, false, ExpectedResult = Goal.GetIn)]
        [TestCase(true, false, ExpectedResult = Goal.Drive)]
        [TestCase(true, true, ExpectedResult = Goal.GetOut)]
        [TestCase(false, true, ExpectedResult = Goal.Enter)]
        public Goal Next_FollowsFromWhereTheVanIs(bool isInVan, bool isVanThere) =>
            RouteRules.Next(isInVan, isVanThere);

        [Test]
        public void Bearing_IsPositiveToTheRight()
        {
            Assert.That(RouteRules.Bearing(Vector3.zero, 0f, Vector3.right), Is.EqualTo(90f).Within(0.01f));
            Assert.That(RouteRules.Bearing(Vector3.zero, 90f, Vector3.forward), Is.EqualTo(-90f).Within(0.01f));
            Assert.That(RouteRules.Bearing(Vector3.zero, 350f, Vector3.forward), Is.EqualTo(10f).Within(0.01f));
        }

        [Test]
        public void Distance_IgnoresHeight()
        {
            Assert.That(
                RouteRules.Distance(Vector3.zero, new Vector3(3f, 50f, 4f)), Is.EqualTo(5f).Within(0.001f));
        }
    }
}

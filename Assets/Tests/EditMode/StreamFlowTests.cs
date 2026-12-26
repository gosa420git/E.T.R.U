using Etru.Cleaning;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class StreamFlowTests
    {
        private const float Step = 0.05f;
        private const float FullBladder = 500f;

        // A circle that never moves makes the result depend only on the mouse.
        private static StartHoldRules StillCircle => new()
        {
            seconds = 1f, requiredShare = 0.5f, circleRadius = 0.1f, cursorPerPixel = 0.01f
        };

        private static StreamFlow CreateFlow() => new(FlowRules.Default, StillCircle, new System.Random(1));

        private static void Run(StreamFlow flow, bool wants, float seconds, float ml = FullBladder)
        {
            for (float time = 0f; time < seconds; time += Step)
            {
                flow.Tick(wants, ml, Vector2.zero, Step);
            }
        }

        private static StartHoldResult Follow(float outsideFrom, float outsideTo)
        {
            var hold = new StartHold(StillCircle);
            hold.Begin(Vector2.zero);
            bool isOut = false;
            var result = StartHoldResult.Running;
            for (int i = 0; i < 100 && result == StartHoldResult.Running; i++)
            {
                float time = i * Step;
                bool shouldBeOut = time >= outsideFrom && time < outsideTo;
                float move = shouldBeOut == isOut ? 0f : shouldBeOut ? 30f : -30f;
                isOut = shouldBeOut;
                result = hold.Tick(new Vector2(move, 0f), Step);
            }

            return result;
        }

        [Test]
        public void Start_Passes_WhenInsideMostOfTheTimeAndAtTheEnd() =>
            Assert.That(Follow(0.2f, 0.5f), Is.EqualTo(StartHoldResult.Passed));

        [Test]
        public void Start_Fails_WhenOutsideTooLong() =>
            Assert.That(Follow(0.1f, 0.8f), Is.EqualTo(StartHoldResult.Failed));

        [Test]
        public void Start_Fails_WhenOutsideInTheLastMoment() =>
            Assert.That(Follow(0.85f, 5f), Is.EqualTo(StartHoldResult.Failed));

        [Test]
        public void GoodStart_FlowsWithoutBurst()
        {
            StreamFlow flow = CreateFlow();

            Run(flow, wants: true, seconds: 2f);

            Assert.That(flow.Phase, Is.EqualTo(StreamPhase.Flowing));
            Assert.That(flow.IsBursting, Is.False);
            Assert.That(flow.Power, Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void BadStart_KicksTheStreamAside_ThenCalmsDown()
        {
            StreamFlow flow = CreateFlow();

            flow.Tick(true, FullBladder, Vector2.zero, Step);
            while (flow.Phase != StreamPhase.Flowing)
            {
                flow.Tick(true, FullBladder, new Vector2(100f, 0f), Step);
            }

            Assert.That(flow.IsBursting, Is.True);
            Assert.That(Mathf.Abs(flow.Kick.x), Is.GreaterThanOrEqualTo(FlowRules.Default.burstYaw.x));

            Run(flow, wants: true, seconds: 2f);

            Assert.That(flow.IsBursting, Is.False);
            Assert.That(flow.Kick, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void ReleasingEarly_CancelsTheStart()
        {
            StreamFlow flow = CreateFlow();

            Run(flow, wants: true, seconds: 0.5f);
            Run(flow, wants: false, seconds: Step);

            Assert.That(flow.Phase, Is.EqualTo(StreamPhase.Off));
            Assert.That(flow.Strength, Is.Zero);
        }

        [Test]
        public void Release_LetsTheStreamDieDownSlowly()
        {
            StreamFlow flow = CreateFlow();
            Run(flow, wants: true, seconds: 2f);

            Run(flow, wants: false, seconds: 1f);

            Assert.That(flow.Phase, Is.EqualTo(StreamPhase.Closing));
            Assert.That(flow.Strength, Is.InRange(0.3f, 0.7f));

            Run(flow, wants: false, seconds: 1.5f);

            Assert.That(flow.Phase, Is.EqualTo(StreamPhase.Off));
        }

        [Test]
        public void HoldingAgain_WhileDyingDown_NeedsNoNewStart()
        {
            StreamFlow flow = CreateFlow();
            Run(flow, wants: true, seconds: 2f);
            Run(flow, wants: false, seconds: 0.5f);

            Run(flow, wants: true, seconds: Step);

            Assert.That(flow.Phase, Is.EqualTo(StreamPhase.Flowing));
        }

        [Test]
        public void AlmostEmptyBladder_ClosesTheStreamByItself()
        {
            StreamFlow flow = CreateFlow();
            Run(flow, wants: true, seconds: 2f);

            Run(flow, wants: true, seconds: 2.5f, ml: 5f);

            Assert.That(flow.Phase, Is.EqualTo(StreamPhase.Off));
        }
    }
}

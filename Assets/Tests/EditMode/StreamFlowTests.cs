using Etru.Cleaning;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class StreamFlowTests
    {
        private const float Step = 0.05f;

        // A circle that never moves makes the result depend only on the mouse.
        private static StartHoldRules StillCircle => new()
        {
            seconds = 1f, orangeShare = 0.3f, greenShare = 0.65f, outsidePenalty = 1,
            circleRadius = 0.1f, cursorPerPixel = 0.01f
        };

        private static readonly FirstShot Miss = new(new Vector2(30f, 10f), 1.2f);

        private sealed class FakeShots : IFirstShotFinder
        {
            public StartGrade? Asked { get; private set; }

            public FirstShot Find(StartGrade grade)
            {
                Asked = grade;
                return grade == StartGrade.Green ? FirstShot.Straight : Miss;
            }
        }

        private static StreamFlow CreateFlow(FakeShots shots = null) =>
            new(FlowRules.Default, StillCircle, shots ?? new FakeShots(), new System.Random(1));

        private static void Run(StreamFlow flow, bool wants, float seconds, bool hasLiquid = true)
        {
            for (float time = 0f; time < seconds; time += Step)
            {
                flow.Tick(wants, hasLiquid, Vector2.zero, Step);
            }
        }

        /// <summary>Plays the whole challenge with the cursor outside between two moments.</summary>
        private static StartGrade Follow(float outsideFrom, float outsideTo)
        {
            var hold = new StartHold(StillCircle);
            hold.Begin(Vector2.zero);
            bool isOut = false;
            bool isDone = false;
            for (int i = 0; i < 100 && !isDone; i++)
            {
                float time = i * Step;
                bool shouldBeOut = time >= outsideFrom && time < outsideTo;
                float move = shouldBeOut == isOut ? 0f : shouldBeOut ? 30f : -30f;
                isOut = shouldBeOut;
                isDone = hold.Tick(new Vector2(move, 0f), Step);
            }

            return hold.Grade;
        }

        [TestCase(5f, 5f, StartGrade.Green)]
        [TestCase(0.2f, 0.4f, StartGrade.Green)]
        [TestCase(0.1f, 0.6f, StartGrade.Orange)]
        [TestCase(0f, 0.85f, StartGrade.Red)]
        public void Start_ColourGrowsWithTotalTimeInside(float outsideFrom, float outsideTo, StartGrade expected) =>
            Assert.That(Follow(outsideFrom, outsideTo), Is.EqualTo(expected));

        [TestCase(0.85f, StartGrade.Orange)]
        [TestCase(0.45f, StartGrade.Red)]
        [TestCase(0.1f, StartGrade.Red)]
        public void Start_LosesOneColour_WhenOutsideAtTheEnd(float outsideFrom, StartGrade expected) =>
            Assert.That(Follow(outsideFrom, 5f), Is.EqualTo(expected));

        [Test]
        public void Start_IsRedAtFirst()
        {
            var hold = new StartHold(StillCircle);
            hold.Begin(Vector2.zero);

            Assert.That(hold.Grade, Is.EqualTo(StartGrade.Red));
        }

        [Test]
        public void GoodStart_FlowsWithoutBurst()
        {
            var shots = new FakeShots();
            StreamFlow flow = CreateFlow(shots);

            while (flow.Phase != StreamPhase.Flowing)
            {
                flow.Tick(true, true, Vector2.zero, Step);
            }

            Assert.That(shots.Asked, Is.EqualTo(StartGrade.Green));
            Assert.That(flow.IsBursting, Is.False);
            Assert.That(flow.Power, Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void BadStart_KicksTheStreamAside_ThenCalmsDown()
        {
            StreamFlow flow = CreateFlow();

            flow.Tick(true, true, Vector2.zero, Step);
            while (flow.Phase != StreamPhase.Flowing)
            {
                flow.Tick(true, true, new Vector2(100f, 0f), Step);
            }

            Assert.That(flow.IsBursting, Is.True);
            Assert.That(flow.Kick, Is.EqualTo(Miss.Turn));
            Assert.That(flow.Power, Is.EqualTo(Miss.Power).Within(0.0001f));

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
        public void EmptyBladder_EndsTheStream()
        {
            StreamFlow flow = CreateFlow();
            Run(flow, wants: true, seconds: 2f);

            Run(flow, wants: true, seconds: Step, hasLiquid: false);

            Assert.That(flow.Phase, Is.EqualTo(StreamPhase.Off));
            Assert.That(flow.Power, Is.Zero);
        }
    }
}

using Etru.Cleaning;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class CleaningRulesTests
    {
        private static readonly ScoreRules Rules = new()
        {
            pointsForFullClean = 100,
            tilePenaltyPerMl = 0.5f,
            rimPenaltyPerMl = 0.2f
        };

        [Test]
        public void Score_SubtractsTilesAndRim()
        {
            var score = new CleaningScore(Rules, cleanedFraction: 1f, tileMl: 20f, rimMl: 50f);

            Assert.That(score.TilePenalty, Is.EqualTo(10));
            Assert.That(score.RimPenalty, Is.EqualTo(10));
            Assert.That(score.Total, Is.EqualTo(80));
        }

        [Test]
        public void Score_IsFullOnlyWhenNothingIsLeft()
        {
            Assert.That(new CleaningScore(Rules, 0.999f, 0f, 0f).Total, Is.EqualTo(99));
            Assert.That(new CleaningScore(Rules, 1f, 0f, 0f).Total, Is.EqualTo(100));
        }

        [TestCase(true, true, false, false, FinishReason.None)]
        [TestCase(true, true, true, false, FinishReason.None)]
        [TestCase(true, false, false, false, FinishReason.Clean)]
        [TestCase(true, false, true, true, FinishReason.Clean)]
        [TestCase(false, true, true, false, FinishReason.OutOfTime)]
        [TestCase(false, true, false, true, FinishReason.BladderEmpty)]
        [TestCase(false, true, false, false, FinishReason.None)]
        [TestCase(false, false, false, false, FinishReason.None)]
        public void Job_WaitsForTheLastDropsOnlyWhenClean(
            bool clean, bool streamRuns, bool timeOver, bool empty, FinishReason expected)
        {
            Assert.That(FinishCheck.Evaluate(clean, streamRuns, timeOver, empty), Is.EqualTo(expected));
        }

        [Test]
        public void Score_LosesAPointForEvenASmallMiss()
        {
            Assert.That(new CleaningScore(Rules, 1f, 0f, 0.3f).Total, Is.EqualTo(99));
            Assert.That(new CleaningScore(Rules, 1f, 0.3f, 0f).Total, Is.EqualTo(99));
        }

        [Test]
        public void Score_NeverDropsBelowZero()
        {
            Assert.That(new CleaningScore(Rules, 0.1f, 500f, 0f).Total, Is.Zero);
        }

        [Test]
        public void Misses_OnBowlAndNeutral_AreFree()
        {
            var misses = new MissTracker();

            misses.Add(SurfaceKind.Bowl, 10f);
            misses.Add(SurfaceKind.Neutral, 10f);
            misses.Add(SurfaceKind.Tiles, 3f);
            misses.Add(SurfaceKind.Rim, 2f);

            Assert.That(misses.TilesMl, Is.EqualTo(3f));
            Assert.That(misses.RimMl, Is.EqualTo(2f));
        }

        [Test]
        public void Squeeze_CountsTimeAndPull_AndResetsOnRelease()
        {
            var squeeze = new SqueezeTracker();

            squeeze.Tick(true, -30f, 0.5f);
            squeeze.Tick(true, 10f, 0.5f);

            Assert.That(squeeze.IsSqueezing, Is.True);
            Assert.That(squeeze.HeldSeconds, Is.EqualTo(1f).Within(0.0001f));
            Assert.That(squeeze.PullPixels, Is.EqualTo(20f));

            squeeze.Tick(false, 0f, 0.1f);

            Assert.That(squeeze.IsSqueezing, Is.False);
            Assert.That(squeeze.PullPixels, Is.Zero);
        }
    }
}

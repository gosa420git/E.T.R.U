using System.Linq;
using Etru.Cleaning;
using Etru.Mission.Report;
using Etru.Theatre;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class TheatreTests
    {
        private const float Frame = 1f / 60f;

        private static GasRules Gas => GasRules.Default;

        private static ShowRules TwoParts => new()
        {
            segments = new[] { new ShowSegment(HallSound.Applause, 2f, 40f), new ShowSegment(HallSound.Talking, 3f, 10f) },
            fadeSeconds = 0f,
            wobbleDecibels = 0f,
            announceSeconds = 1f
        };

        private static void Run(Gas gas, float seconds, bool spaceHeld = false, bool squeezing = false)
        {
            for (float t = 0f; t < seconds; t += Frame)
            {
                gas.Tick(false, spaceHeld, squeezing, Frame);
            }
        }

        [Test]
        public void ThePlay_StartsWithApplause_AndGoesOnToTheNextPart()
        {
            var hall = new HallNoise(TwoParts);
            hall.Tick(0.5f);
            Assert.That(hall.Sound, Is.EqualTo(HallSound.Applause));
            Assert.That(hall.Decibels, Is.EqualTo(40f).Within(1e-3));

            hall.Tick(2f);
            Assert.That(hall.Sound, Is.EqualTo(HallSound.Talking));
            Assert.That(hall.Decibels, Is.EqualTo(10f).Within(1e-3));
        }

        [Test]
        public void ThePlay_StartsAgainAfterTheLastPart_AndAnnouncesTheNext()
        {
            var hall = new HallNoise(TwoParts);
            hall.Tick(4.5f);
            Assert.That(hall.Sound, Is.EqualTo(HallSound.Talking));
            Assert.That(hall.IsNextAnnounced, Is.True);
            Assert.That(hall.NextSound, Is.EqualTo(HallSound.Applause));

            hall.Tick(1f);
            Assert.That(hall.Sound, Is.EqualTo(HallSound.Applause));
        }

        [Test]
        public void ATap_IsAShortFart_ThatLetsOutALittleGas()
        {
            var gas = new Gas(Gas, 0.85f);
            gas.Tick(true, true, false, Frame);
            Assert.That(gas.IsFarting, Is.True);
            Assert.That(gas.Decibels, Is.EqualTo(Gas.shortDecibels));
            Assert.That(gas.Fill, Is.EqualTo(0.85f - Gas.shortGas).Within(0.01f));

            Run(gas, Gas.shortSeconds + 0.1f);
            Assert.That(gas.IsFarting, Is.False);
            Assert.That(gas.FartCount, Is.EqualTo(1));
        }

        [Test]
        public void HoldingSpace_MakesItLongerAndLouder()
        {
            var gas = new Gas(Gas, 0.85f);
            gas.Tick(true, true, false, Frame);
            Run(gas, 1.5f, spaceHeld: true);

            Assert.That(gas.IsFarting, Is.True);
            Assert.That(gas.Decibels, Is.GreaterThan(Gas.shortDecibels + 5f));
            Assert.That(gas.Fill, Is.LessThan(0.85f - Gas.shortGas - 0.1f));
        }

        [Test]
        public void AFullBelly_LetsItOutByItself()
        {
            var gas = new Gas(Gas, 1f);
            gas.Tick(false, false, false, Frame);

            Assert.That(gas.IsFarting, Is.True);
            Assert.That(gas.Decibels, Is.EqualTo(Gas.forcedDecibels));
        }

        [Test]
        public void Squeezing_HoldsIt_AndTheLongerTheLouder()
        {
            var gas = new Gas(Gas, 1f);
            Run(gas, 4f, squeezing: true);
            Assert.That(gas.IsFarting, Is.False);
            Assert.That(gas.IsHolding, Is.True);
            float later = gas.HeldDecibels;
            Assert.That(later, Is.GreaterThan(Gas.heldStartDecibels + 10f));

            gas.Tick(false, false, false, Frame);
            Assert.That(gas.IsFarting, Is.True);
            Assert.That(gas.Decibels, Is.EqualTo(later).Within(0.2f));
        }

        [Test]
        public void ASqueeze_SlipsOutAfterTheLongestHold()
        {
            var gas = new Gas(Gas, 1f);
            Run(gas, Gas.slippingFromSeconds + 0.1f, squeezing: true);
            Assert.That(gas.IsSlipping, Is.True);

            Run(gas, Gas.maxHoldSeconds - Gas.slippingFromSeconds, squeezing: true);
            Assert.That(gas.IsFarting, Is.True);
            Assert.That(gas.IsHolding, Is.False);
        }

        [Test]
        public void AFart_UnderTheHallNoise_IsNotHeard()
        {
            var audience = new Audience(HearingRules.Default);
            AudienceReaction reaction = audience.Tick(20f, 1, 0f, 30f, Frame);

            Assert.That(reaction, Is.EqualTo(AudienceReaction.None));
            Assert.That(audience.CanHear, Is.False);
        }

        [Test]
        public void EachHeardFart_CostsOneWarning_AndTheFourthBringsTheUsher()
        {
            var rules = HearingRules.Default;
            var audience = new Audience(rules);
            for (int fart = 1; fart <= rules.warnings; fart++)
            {
                Assert.That(audience.Tick(30f, fart, 0f, 10f, Frame), Is.EqualTo(AudienceReaction.Warning));
                // The same fart is heard only once, and nobody complains again right away.
                Assert.That(audience.Tick(30f, fart, 0f, 10f, Frame), Is.EqualTo(AudienceReaction.None));
                audience.Tick(0f, fart, 0f, 10f, rules.calmSeconds);
            }

            Assert.That(audience.Tick(30f, rules.warnings + 1, 0f, 10f, Frame), Is.EqualTo(AudienceReaction.Ejection));
            Assert.That(audience.HasEjected, Is.True);
            Assert.That(audience.Warnings, Is.EqualTo(rules.warnings));
        }

        [Test]
        public void TheStream_IsHeardOnlyAfterAWhile()
        {
            var rules = HearingRules.Default;
            var audience = new Audience(rules);
            Assert.That(audience.Tick(0f, 0, 26f, 10f, rules.streamSeconds * 0.5f), Is.EqualTo(AudienceReaction.None));
            Assert.That(audience.Tick(0f, 0, 26f, 10f, rules.streamSeconds * 0.6f), Is.EqualTo(AudienceReaction.Warning));
        }

        [Test]
        public void TheStream_IsLoudInTheWater_AndQuietOnThePorcelain()
        {
            var rules = HearingRules.Default;
            float water = StreamLoudness.Of(rules, true, SurfaceKind.Bowl, 0.05f, 1f);
            float porcelain = StreamLoudness.Of(rules, true, SurfaceKind.Bowl, 0.2f, 1f);

            Assert.That(water, Is.EqualTo(rules.waterDecibels));
            Assert.That(porcelain, Is.EqualTo(rules.porcelainDecibels));
            Assert.That(StreamLoudness.Of(rules, false, SurfaceKind.Bowl, 0.05f, 1f), Is.Zero);
        }

        [Test]
        public void ThePaper_CountsTheWarnings_AndTheUsher()
        {
            ScoreRules rules = ScoreRules.Default;
            rules.warningPenalty = 5;
            rules.ejectPenalty = 30;
            var score = new CleaningScore(rules, 0.8f, new MissTracker(), noise: new NoiseRecord(3, true));

            InspectionReport report = InspectionReport.Create(score, FinishReason.Ejected, ReportRules.Default);

            ReportRow quiet = report.Rows.Single(row => row.LabelKey == "report.quiet");
            ReportRow stayed = report.Rows.Single(row => row.LabelKey == "report.stayed");
            Assert.That(quiet.Points, Is.EqualTo(-15));
            Assert.That(stayed.IsPassed, Is.False);
            Assert.That(stayed.Points, Is.EqualTo(-30));
            Assert.That(report.Total, Is.EqualTo(80 - 15 - 30));
        }

        [Test]
        public void AJobWithoutAnAudience_HasNoLinesForIt()
        {
            var score = new CleaningScore(ScoreRules.Default, 1f, new MissTracker());
            InspectionReport report = InspectionReport.Create(score, FinishReason.Clean, ReportRules.Default);

            Assert.That(report.Rows.Any(row => row.LabelKey == "report.quiet"), Is.False);
        }
    }
}

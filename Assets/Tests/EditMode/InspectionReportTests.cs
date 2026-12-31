using System.Linq;
using Etru.Cleaning;
using Etru.Mission.Report;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class InspectionReportTests
    {
        private static readonly ReportRules Rules = new() { passFrom = 60, excellentFrom = 90 };

        private static InspectionReport Report(float cleaned, float tilesMl, FinishReason reason)
        {
            var misses = new MissTracker();
            misses.Add(SurfaceKind.Tiles, tilesMl);
            return InspectionReport.Create(new CleaningScore(ScoreRules.Default, cleaned, misses), reason, Rules);
        }

        [Test]
        public void PerfectJob_TicksEverything()
        {
            InspectionReport report = Report(1f, 0f, FinishReason.Clean);

            Assert.That(report.Rows.All(row => row.IsPassed), Is.True);
            Assert.That(report.Total, Is.EqualTo(100));
            Assert.That(report.Verdict, Is.EqualTo(Verdict.Excellent));
        }

        [Test]
        public void Rows_AddUpToTheTotal()
        {
            InspectionReport report = Report(1f, 50f, FinishReason.Clean);

            Assert.That(report.Rows.Sum(row => row.Points), Is.EqualTo(report.Total));
            Assert.That(report.Total, Is.EqualTo(80));
            Assert.That(report.Verdict, Is.EqualTo(Verdict.Passed));
            Assert.That(report.Rows.Single(row => row.LabelKey == "report.tiles").IsPassed, Is.False);
        }

        [Test]
        public void Pay_FollowsTheVerdict()
        {
            var misses = new MissTracker();
            InspectionReport report = InspectionReport.Create(
                new CleaningScore(ScoreRules.Default, 1f, misses), FinishReason.Clean, Rules, WageRules.Default);

            Assert.That(report.Pay, Is.EqualTo(WageRules.Default.excellent));
        }

        [Test]
        public void BeerBonus_ComesOnTopOfAPaidJob_AndNotWithoutPay()
        {
            WageRules wages = WageRules.Default;
            wages.beerBonus = 250;
            var score = new CleaningScore(ScoreRules.Default, 1f, new MissTracker());

            Assert.That(InspectionReport.Create(score, FinishReason.Clean, Rules, wages).BeerBonus, Is.EqualTo(250));
            Assert.That(InspectionReport.Create(score, FinishReason.Clean, Rules).BeerBonus, Is.EqualTo(0));
        }

        [Test]
        public void Late_CrossesOutTimeAndTakesThePoints()
        {
            ScoreRules rules = ScoreRules.Default;
            rules.latePenalty = 20;
            InspectionReport report = InspectionReport.Create(
                new CleaningScore(rules, 1f, new MissTracker(), isLate: true), FinishReason.Clean, Rules);

            ReportRow time = report.Rows.Single(row => row.LabelKey == "report.time");
            Assert.That(time.IsPassed, Is.False);
            Assert.That(time.Points, Is.EqualTo(-20));
            Assert.That(report.Rows.Sum(row => row.Points), Is.EqualTo(report.Total));
            Assert.That(report.Verdict, Is.EqualTo(Verdict.Passed));
        }

        [Test]
        public void OutOfTime_CrossesOutTimeAndCleaning()
        {
            InspectionReport report = Report(0.4f, 0f, FinishReason.OutOfTime);

            Assert.That(report.Rows.Single(row => row.LabelKey == "report.time").IsPassed, Is.False);
            Assert.That(report.Rows.Single(row => row.LabelKey == "report.clean").IsPassed, Is.False);
            Assert.That(report.Verdict, Is.EqualTo(Verdict.Failed));
        }
    }
}

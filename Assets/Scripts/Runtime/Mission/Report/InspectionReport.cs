using System.Collections.Generic;
using Etru.Cleaning;

namespace Etru.Mission.Report
{
    /// <summary>What the outside inspector writes down after a job.</summary>
    public sealed class InspectionReport
    {
        private InspectionReport(IReadOnlyList<ReportRow> rows, int total, Verdict verdict, int pay, int beerBonus)
        {
            BeerBonus = beerBonus;
            Rows = rows;
            Total = total;
            Verdict = verdict;
            Pay = pay;
        }

        public IReadOnlyList<ReportRow> Rows { get; }
        public int Total { get; }
        public Verdict Verdict { get; }

        /// <summary>Dinars that Gordan gets for the job.</summary>
        public int Pay { get; }

        /// <summary>The boss's beer money on top of the pay. Zero for a job that pays nothing.</summary>
        public int BeerBonus { get; }

        public static InspectionReport Create(
            CleaningScore score, FinishReason reason, ReportRules rules, WageRules wages = default)
        {
            var rows = new List<ReportRow>
            {
                new("report.clean", reason == FinishReason.Clean, score.Cleaned),
                new("report.tiles", score.TilePenalty == 0, -score.TilePenalty),
                new("report.rim", score.RimPenalty == 0, -score.RimPenalty),
                new("report.cover", score.CoverPenalty == 0, -score.CoverPenalty),
                new("report.time", reason != FinishReason.OutOfTime && score.LatePenalty == 0, -score.LatePenalty)
            };
            // A job with an audience: was he quiet, and did he stay to the end?
            if (score.TracksNoise)
            {
                rows.Add(new ReportRow("report.quiet", score.WarningPenalty == 0, -score.WarningPenalty));
                rows.Add(new ReportRow("report.stayed", reason != FinishReason.Ejected, -score.EjectPenalty));
            }

            Verdict verdict = VerdictFor(score.Total, rules);
            return new InspectionReport(rows, score.Total, verdict, wages.PayFor(verdict), wages.beerBonus);
        }

        private static Verdict VerdictFor(int total, ReportRules rules)
        {
            if (total >= rules.excellentFrom)
            {
                return Verdict.Excellent;
            }

            return total >= rules.passFrom ? Verdict.Passed : Verdict.Failed;
        }
    }
}

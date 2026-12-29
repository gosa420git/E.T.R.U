using System.Collections.Generic;
using Etru.Cleaning;

namespace Etru.Mission.Report
{
    /// <summary>What the outside inspector writes down after a job.</summary>
    public sealed class InspectionReport
    {
        private InspectionReport(IReadOnlyList<ReportRow> rows, int total, Verdict verdict, int pay)
        {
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

        public static InspectionReport Create(
            CleaningScore score, FinishReason reason, ReportRules rules, WageRules wages = default)
        {
            var rows = new[]
            {
                new ReportRow("report.clean", reason == FinishReason.Clean, score.Cleaned),
                new ReportRow("report.tiles", score.TilePenalty == 0, -score.TilePenalty),
                new ReportRow("report.rim", score.RimPenalty == 0, -score.RimPenalty),
                new ReportRow("report.cover", score.CoverPenalty == 0, -score.CoverPenalty),
                new ReportRow("report.time", reason != FinishReason.OutOfTime && score.LatePenalty == 0, -score.LatePenalty)
            };
            Verdict verdict = VerdictFor(score.Total, rules);
            return new InspectionReport(rows, score.Total, verdict, wages.PayFor(verdict));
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

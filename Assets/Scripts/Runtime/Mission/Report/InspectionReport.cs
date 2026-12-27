using System.Collections.Generic;
using Etru.Cleaning;

namespace Etru.Mission.Report
{
    /// <summary>What the outside inspector writes down after a job.</summary>
    public sealed class InspectionReport
    {
        private InspectionReport(IReadOnlyList<ReportRow> rows, int total, Verdict verdict)
        {
            Rows = rows;
            Total = total;
            Verdict = verdict;
        }

        public IReadOnlyList<ReportRow> Rows { get; }
        public int Total { get; }
        public Verdict Verdict { get; }

        public static InspectionReport Create(CleaningScore score, FinishReason reason, ReportRules rules)
        {
            var rows = new[]
            {
                new ReportRow("report.clean", reason == FinishReason.Clean, score.Cleaned),
                new ReportRow("report.tiles", score.TilePenalty == 0, -score.TilePenalty),
                new ReportRow("report.rim", score.RimPenalty == 0, -score.RimPenalty),
                new ReportRow("report.cover", score.CoverPenalty == 0, -score.CoverPenalty),
                new ReportRow("report.time", reason != FinishReason.OutOfTime, 0)
            };
            return new InspectionReport(rows, score.Total, VerdictFor(score.Total, rules));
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

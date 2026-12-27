namespace Etru.Mission.Report
{
    /// <summary>One line of the inspector's paper.</summary>
    public readonly struct ReportRow
    {
        public ReportRow(string labelKey, bool isPassed, int points)
        {
            LabelKey = labelKey;
            IsPassed = isPassed;
            Points = points;
        }

        public string LabelKey { get; }

        /// <summary>Ticked or crossed out.</summary>
        public bool IsPassed { get; }

        /// <summary>Points won (positive) or lost (negative). Zero if the line brings none.</summary>
        public int Points { get; }
    }
}

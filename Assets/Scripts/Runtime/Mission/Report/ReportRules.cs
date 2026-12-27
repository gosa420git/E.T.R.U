using System;
using UnityEngine;

namespace Etru.Mission.Report
{
    /// <summary>Points from which the inspector is satisfied.</summary>
    [Serializable]
    public struct ReportRules
    {
        [Min(0)] public int passFrom;
        [Min(0)] public int excellentFrom;

        public static ReportRules Default => new() { passFrom = 60, excellentFrom = 90 };
    }
}

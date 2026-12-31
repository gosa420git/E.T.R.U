using System;
using UnityEngine;

namespace Etru.Mission.Report
{
    /// <summary>
    /// Dinars that a job pays, by the inspector's verdict. Even a bad job pays something. In the prologue the boss
    /// also gives a little for beer, never enough to fill the bladder to the top.
    /// </summary>
    [Serializable]
    public struct WageRules
    {
        [Min(0)] public int failed;
        [Min(0)] public int passed;
        [Min(0)] public int excellent;
        [Tooltip("Paid on top of every paid job, for beer.")]
        [Min(0)] public int beerBonus;

        public static WageRules Default => new() { failed = 400, passed = 900, excellent = 1400 };

        public int PayFor(Verdict verdict) => verdict switch
        {
            Verdict.Excellent => excellent,
            Verdict.Passed => passed,
            _ => failed
        };
    }
}

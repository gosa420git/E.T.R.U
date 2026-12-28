using UnityEngine;

namespace Etru.Mission.Report
{
    [CreateAssetMenu(menuName = "E.T.R.U/Mission/Report Settings", fileName = "ReportSettings")]
    public sealed class ReportSettings : ScriptableObject
    {
        [SerializeField] private ReportRules rules = ReportRules.Default;
        [Tooltip("Dinars the job pays by the verdict.")]
        [SerializeField] private WageRules wages = WageRules.Default;

        public ReportRules Rules => rules;
        public WageRules Wages => wages;
    }
}

using UnityEngine;

namespace Etru.Mission.Report
{
    [CreateAssetMenu(menuName = "E.T.R.U/Mission/Report Settings", fileName = "ReportSettings")]
    public sealed class ReportSettings : ScriptableObject
    {
        [SerializeField] private ReportRules rules = ReportRules.Default;

        public ReportRules Rules => rules;
    }
}

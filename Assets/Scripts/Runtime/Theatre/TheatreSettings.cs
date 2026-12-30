using UnityEngine;

namespace Etru.Theatre
{
    [CreateAssetMenu(menuName = "E.T.R.U/Theatre/Theatre Settings", fileName = "TheatreSettings")]
    public sealed class TheatreSettings : ScriptableObject
    {
        [SerializeField] private ShowRules show = ShowRules.Default;
        [SerializeField] private GasRules gas = GasRules.Default;
        [SerializeField] private HearingRules hearing = HearingRules.Default;
        [Tooltip("Gas meter (0-1) when the theatre is played on its own, without the burrito before it.")]
        [SerializeField, Range(0f, 1f)] private float aloneGasFill = 0.85f;

        public ShowRules Show => show;
        public GasRules Gas => gas;
        public HearingRules Hearing => hearing;
        public float AloneGasFill => aloneGasFill;
    }
}

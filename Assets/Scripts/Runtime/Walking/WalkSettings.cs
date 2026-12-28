using UnityEngine;

namespace Etru.Walking
{
    [CreateAssetMenu(menuName = "E.T.R.U/Walking/Walk Settings", fileName = "WalkSettings")]
    public sealed class WalkSettings : ScriptableObject
    {
        [SerializeField] private WalkRules rules = WalkRules.Default;
        [SerializeField] private InteractionRules interaction = InteractionRules.Default;
        [Tooltip("Seconds to step up to the toilet and look down before the cleaning starts.")]
        [SerializeField, Min(0.01f)] private float stepUpSeconds = 0.9f;

        public WalkRules Rules => rules;
        public InteractionRules Interaction => interaction;
        public float StepUpSeconds => stepUpSeconds;
    }
}

using UnityEngine;

namespace Etru.Walking
{
    [CreateAssetMenu(menuName = "E.T.R.U/Walking/Walk Settings", fileName = "WalkSettings")]
    public sealed class WalkSettings : ScriptableObject
    {
        [SerializeField] private WalkRules rules = WalkRules.Default;
        [Tooltip("How far away he can reach things, in metres from his eyes.")]
        [SerializeField, Min(0.1f)] private float reach = 2.1f;
        [Tooltip("Seconds to step up to the toilet and look down before the cleaning starts.")]
        [SerializeField, Min(0.01f)] private float stepUpSeconds = 0.9f;

        public WalkRules Rules => rules;
        public float Reach => reach;
        public float StepUpSeconds => stepUpSeconds;
    }
}

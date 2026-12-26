using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Flow Settings", fileName = "FlowSettings")]
    public sealed class FlowSettings : ScriptableObject
    {
        [SerializeField] private StartHoldRules start = StartHoldRules.Default;
        [SerializeField] private FlowRules flow = FlowRules.Default;

        [Header("Walking to and from the toilet while the button is not held")]
        [Tooltip("Metres Gordan moves per pixel of mouse movement.")]
        [SerializeField, Min(0f)] private float approachPerPixel = 0.0012f;
        [Tooltip("How far he can go towards the toilet from his starting place, in metres.")]
        [SerializeField, Min(0f)] private float maxApproach = 0.42f;
        [Tooltip("How far he can back away from his starting place, in metres.")]
        [SerializeField, Min(0f)] private float maxRetreat = 0.35f;

        public StartHoldRules Start => start;
        public FlowRules Flow => flow;
        public float ApproachPerPixel => approachPerPixel;
        public float MaxApproach => maxApproach;
        public float MaxRetreat => maxRetreat;
    }
}

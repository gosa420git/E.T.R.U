using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Flow Settings", fileName = "FlowSettings")]
    public sealed class FlowSettings : ScriptableObject
    {
        [SerializeField] private StartHoldRules start = StartHoldRules.Default;
        [SerializeField] private FlowRules flow = FlowRules.Default;

        [Header("Stepping up to the toilet while the stream dies down")]
        [Tooltip("Metres Gordan moves per pixel of pulling the mouse back.")]
        [SerializeField, Min(0f)] private float approachPerPixel = 0.0012f;
        [SerializeField, Min(0f)] private float maxApproach = 0.42f;
        [Tooltip("Metres per second when he steps back to his place.")]
        [SerializeField, Min(0.01f)] private float returnSpeed = 0.6f;

        public StartHoldRules Start => start;
        public FlowRules Flow => flow;
        public float ApproachPerPixel => approachPerPixel;
        public float MaxApproach => maxApproach;
        public float ReturnSpeed => returnSpeed;
    }
}

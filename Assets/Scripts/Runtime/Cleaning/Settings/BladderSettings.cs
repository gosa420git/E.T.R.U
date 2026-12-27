using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Bladder Settings", fileName = "BladderSettings")]
    public sealed class BladderSettings : ScriptableObject
    {
        [Tooltip("How much the bladder holds, in millilitres.")]
        [SerializeField, Min(1f)] private float capacityMl = 500f;

        [Tooltip("How full the bladder is when cleaning starts (0-1).")]
        [SerializeField, Range(0f, 1f)] private float startFill = 1f;

        [Tooltip("Millilitres used per second at full pressure.")]
        [SerializeField, Min(0.1f)] private float flowMlPerSecond = 22f;

        [Tooltip("Pressure (0-1) by fill level (0-1). A nearly empty bladder gives a weak stream.")]
        [SerializeField] private AnimationCurve pressureByFill = new(
            new Keyframe(0f, 0.85f), new Keyframe(0.12f, 1f), new Keyframe(1f, 1f));

        [Tooltip("The low pressure warning shows below this fill level (0-1).")]
        [SerializeField, Range(0f, 1f)] private float lowFill = 0.15f;

        public float CapacityMl => capacityMl;
        public float StartMl => capacityMl * startFill;
        public float FlowMlPerSecond => flowMlPerSecond;

        public float LowFill => lowFill;

        public float PressureAt(float fill) => pressureByFill.Evaluate(fill);
    }
}

using UnityEngine;

namespace Etru.Mission
{
    [CreateAssetMenu(menuName = "E.T.R.U/Mission/Hold Settings", fileName = "HoldSettings")]
    public sealed class HoldSettings : ScriptableObject
    {
        [Tooltip("Seconds that Gordan can hold it, from the start of the drive.")]
        [SerializeField, Min(0f)] private float holdSeconds = 50f;
        [Tooltip("Millilitres that leak per second once the time is up.")]
        [SerializeField, Min(0f)] private float leakMlPerSecond = 5f;
        [Tooltip("It never leaks below this many millilitres, so he can still clean when he arrives.")]
        [SerializeField, Min(0f)] private float keptMl = 150f;

        public BladderHold Start() => new(holdSeconds, leakMlPerSecond, keptMl);
    }
}

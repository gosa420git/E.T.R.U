using UnityEngine;

namespace Etru.Mission
{
    [CreateAssetMenu(menuName = "E.T.R.U/Mission/Barge In Settings", fileName = "BargeInSettings")]
    public sealed class BargeInSettings : ScriptableObject
    {
        [Tooltip("Seconds that Gordan takes to turn his head to the door, and back again.")]
        [SerializeField, Min(0.05f)] private float turnSeconds = 0.45f;
        [Tooltip("Seconds that he looks at the door before the first line, while she is coming in.")]
        [SerializeField, Min(0f)] private float doorSeconds = 0.35f;

        public float TurnSeconds => turnSeconds;
        public float DoorSeconds => doorSeconds;
    }
}

using UnityEngine;

namespace Etru.Walking
{
    [CreateAssetMenu(menuName = "E.T.R.U/Walking/Door Settings", fileName = "DoorSettings")]
    public sealed class DoorSettings : ScriptableObject
    {
        [Tooltip("Degrees around the hinge. The sign decides to which side it opens.")]
        [SerializeField, Range(-170f, 170f)] private float openAngle = -95f;
        [Tooltip("Seconds to open or close.")]
        [SerializeField, Min(0.01f)] private float seconds = 0.6f;

        public float OpenAngle => openAngle;
        public float Seconds => seconds;
    }
}

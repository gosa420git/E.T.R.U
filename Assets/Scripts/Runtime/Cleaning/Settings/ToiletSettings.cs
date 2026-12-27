using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>How the toilet is found at the start of a level.</summary>
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Toilet Settings", fileName = "ToiletSettings")]
    public sealed class ToiletSettings : ScriptableObject
    {
        [Tooltip("A closed lid also means that the seat is down.")]
        [SerializeField] private bool lidStartsDown = true;
        [SerializeField] private bool seatStartsDown = true;
        [Tooltip("Seconds to lift the lid or the seat.")]
        [SerializeField, Min(0.01f)] private float liftSeconds = 0.45f;
        [Tooltip("Degrees from lying on the seat to leaning on the tank.")]
        [SerializeField, Range(0f, 120f)] private float lidOpenAngle = 86f;
        [Tooltip("Degrees from lying on the bowl to leaning on the lid.")]
        [SerializeField, Range(0f, 120f)] private float seatOpenAngle = 83f;

        public bool LidStartsDown => lidStartsDown;
        public bool SeatStartsDown => seatStartsDown;
        public float LiftSeconds => liftSeconds;
        public float LidOpenAngle => lidOpenAngle;
        public float SeatOpenAngle => seatOpenAngle;
    }
}

using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Turns the lid and the seat around their hinge. In the scene both parts lie closed.</summary>
    public sealed class ToiletCovers : MonoBehaviour
    {
        [SerializeField] private ToiletSettings settings;
        [SerializeField] private DripPainter drips;
        [SerializeField] private Transform lid;
        [SerializeField] private Transform seat;

        private CoverStack _stack;
        private Quaternion _lidClosed;
        private Quaternion _seatClosed;

        public bool IsLidDown => _stack.IsLidDown;

        private void Awake()
        {
            _stack = new CoverStack(settings.LidStartsDown, settings.SeatStartsDown, settings.LiftSeconds);
            _lidClosed = lid.rotation;
            _seatClosed = seat.rotation;
            Pose();
        }

        public void LiftNext() => _stack.LiftNext();

        public void Tick(float deltaTime)
        {
            if (_stack.Tick(deltaTime))
            {
                Pose();
            }
        }

        private void Pose()
        {
            Turn(lid, _lidClosed, settings.LidOpenAngle * _stack.LidOpenness);
            Turn(seat, _seatClosed, settings.SeatOpenAngle * _stack.SeatOpenness);
            // The stream is traced in the same frame and has to meet the parts where they are now.
            Physics.SyncTransforms();
        }

        /// <summary>The hinge runs from left to right, because the toilet always faces -Z.</summary>
        private void Turn(Transform part, Quaternion closed, float angle)
        {
            Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.right) * closed;
            if (part.rotation == rotation)
            {
                return;
            }

            part.rotation = rotation;
            drips.RemoveFrom(part);
        }
    }
}

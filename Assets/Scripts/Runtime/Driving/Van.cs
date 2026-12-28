using UnityEngine;

namespace Etru.Driving
{
    /// <summary>
    /// The van as a solid body. The rules decide how fast it goes, the physics engine stops it at walls.
    /// While it does not run it cannot be pushed.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Van : MonoBehaviour
    {
        [SerializeField] private VanSettings settings;

        private Rigidbody _body;
        private Vector2 _control;
        private Vector3 _heldVelocity;

        public VanMotion Motion { get; private set; }

        /// <summary>It moves. It does not while it is parked or the game is paused.</summary>
        public bool IsRunning { get; private set; }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
            Motion = new VanMotion(settings.Rules);
        }

        /// <param name="control">X steers to the right, Y is the pedal.</param>
        public void Drive(Vector2 control)
        {
            _control = control;
            if (!IsRunning)
            {
                IsRunning = true;
                _body.isKinematic = false;
                _body.linearVelocity = _heldVelocity;
            }
        }

        /// <summary>Freezes it. The next call to <see cref="Drive"/> goes on with the same speed.</summary>
        public void Hold()
        {
            if (IsRunning)
            {
                IsRunning = false;
                _heldVelocity = _body.linearVelocity;
                _body.isKinematic = true;
            }
        }

        /// <summary>Puts the parked van somewhere else, for example in front of the place where the story goes on.</summary>
        public void PlaceAt(Vector3 position, Quaternion rotation)
        {
            Park();
            transform.SetPositionAndRotation(position, rotation);
            _body.position = position;
            _body.rotation = rotation;
        }

        public void Park()
        {
            Hold();
            _heldVelocity = Vector3.zero;
            Motion.Stop();
        }

        private void FixedUpdate()
        {
            if (!IsRunning)
            {
                return;
            }

            Quaternion rotation = _body.rotation;
            Vector3 velocity = Quaternion.Inverse(rotation) * _body.linearVelocity;
            Motion.Step(_control, velocity.z, velocity.x, Time.fixedDeltaTime);
            _body.linearVelocity = rotation * new Vector3(Motion.SideSpeed, 0f, Motion.ForwardSpeed);
            _body.angularVelocity = Vector3.up * Motion.TurnRate;
        }
    }
}

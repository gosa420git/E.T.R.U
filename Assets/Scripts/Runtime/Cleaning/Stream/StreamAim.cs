using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Turns mouse movement into the direction of the nozzle, with a small wobble.</summary>
    public sealed class StreamAim : MonoBehaviour
    {
        [SerializeField] private StreamSettings settings;
        [SerializeField] private Transform nozzle;
        [SerializeField] private Transform cameraRig;

        private Quaternion _cameraRest;
        private float _yaw;
        private float _pitch;

        private void Awake()
        {
            _cameraRest = cameraRig.localRotation;
            _pitch = settings.StartPitch;
            Apply(Vector2.zero);
        }

        /// <summary>Turn that brings the aim back to straight ahead at its starting pitch.</summary>
        public Vector2 ToCentre => new(-_yaw, settings.StartPitch - _pitch);

        public bool CanTurn(Vector2 turn) =>
            Mathf.Abs(_yaw + turn.x) <= settings.MaxYaw
            && _pitch + turn.y >= settings.MinPitch
            && _pitch + turn.y <= settings.MaxPitch;

        /// <summary>Moves the aim by yaw (X) and pitch (Y) in degrees.</summary>
        public void Turn(Vector2 turn)
        {
            _yaw = Mathf.Clamp(_yaw + turn.x, -settings.MaxYaw, settings.MaxYaw);
            _pitch = Mathf.Clamp(_pitch + turn.y, settings.MinPitch, settings.MaxPitch);
        }

        /// <summary>World direction of the stream if it left the aim by this turn.</summary>
        public Vector3 DirectionAt(Vector2 turn) =>
            nozzle.parent.rotation * RotationAt(turn) * Vector3.forward;

        /// <param name="kick">Extra yaw (X) and pitch (Y) in degrees that the player did not ask for.</param>
        public void Tick(Vector2 mouseDelta, Vector2 kick)
        {
            Turn(mouseDelta * settings.DegreesPerPixel);

            float time = Time.time * settings.WobbleFrequency;
            var wobble = new Vector2(Mathf.PerlinNoise(time, 0f) - 0.5f, Mathf.PerlinNoise(0f, time) - 0.5f);
            Apply(wobble * (2f * settings.WobbleDegrees) + kick);
        }

        private void Apply(Vector2 offset)
        {
            nozzle.localRotation = RotationAt(offset);

            float follow = settings.CameraFollow;
            cameraRig.localRotation = Quaternion.Euler(0f, _yaw * follow, 0f)
                * _cameraRest
                * Quaternion.Euler(-(_pitch - settings.StartPitch) * follow, 0f, 0f);
        }

        private Quaternion RotationAt(Vector2 turn) => Quaternion.Euler(-(_pitch + turn.y), _yaw + turn.x, 0f);
    }
}

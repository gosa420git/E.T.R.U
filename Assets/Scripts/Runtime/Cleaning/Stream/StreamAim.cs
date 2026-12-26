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

        /// <param name="kick">Extra yaw (X) and pitch (Y) in degrees that the player did not ask for.</param>
        public void Tick(Vector2 mouseDelta, Vector2 kick)
        {
            _yaw = Mathf.Clamp(
                _yaw + mouseDelta.x * settings.DegreesPerPixel, -settings.MaxYaw, settings.MaxYaw);
            _pitch = Mathf.Clamp(
                _pitch + mouseDelta.y * settings.DegreesPerPixel, settings.MinPitch, settings.MaxPitch);

            float time = Time.time * settings.WobbleFrequency;
            var wobble = new Vector2(Mathf.PerlinNoise(time, 0f) - 0.5f, Mathf.PerlinNoise(0f, time) - 0.5f);
            Apply(wobble * (2f * settings.WobbleDegrees) + kick);
        }

        private void Apply(Vector2 offset)
        {
            nozzle.localRotation = Quaternion.Euler(-(_pitch + offset.y), _yaw + offset.x, 0f);

            float follow = settings.CameraFollow;
            cameraRig.localRotation = Quaternion.Euler(0f, _yaw * follow, 0f)
                * _cameraRest
                * Quaternion.Euler(-(_pitch - settings.StartPitch) * follow, 0f, 0f);
        }
    }
}

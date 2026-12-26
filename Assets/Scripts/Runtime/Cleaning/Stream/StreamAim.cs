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

        public void Tick(Vector2 mouseDelta)
        {
            _yaw = Mathf.Clamp(
                _yaw + mouseDelta.x * settings.DegreesPerPixel, -settings.MaxYaw, settings.MaxYaw);
            _pitch = Mathf.Clamp(
                _pitch + mouseDelta.y * settings.DegreesPerPixel, settings.MinPitch, settings.MaxPitch);

            float time = Time.time * settings.WobbleFrequency;
            var wobble = new Vector2(Mathf.PerlinNoise(time, 0f) - 0.5f, Mathf.PerlinNoise(0f, time) - 0.5f);
            Apply(wobble * (2f * settings.WobbleDegrees));
        }

        private void Apply(Vector2 wobble)
        {
            nozzle.localRotation = Quaternion.Euler(-(_pitch + wobble.y), _yaw + wobble.x, 0f);

            float follow = settings.CameraFollow;
            cameraRig.localRotation = Quaternion.Euler(0f, _yaw * follow, 0f)
                * _cameraRest
                * Quaternion.Euler(-(_pitch - settings.StartPitch) * follow, 0f, 0f);
        }
    }
}

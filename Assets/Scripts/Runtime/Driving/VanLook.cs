using UnityEngine;

namespace Etru.Driving
{
    /// <summary>Turns the wheels and leans the body. It changes nothing about how the van drives.</summary>
    public sealed class VanLook : MonoBehaviour
    {
        [SerializeField] private VanSettings settings;
        [SerializeField] private Van van;
        [SerializeField] private Transform[] frontWheels;
        [SerializeField] private Transform[] rearWheels;
        [Tooltip("The parts above the wheels. They share the origin of the van.")]
        [SerializeField] private Transform[] shell;
        [Tooltip("In metres. The scene builder measures it.")]
        [SerializeField, Min(0.01f)] private float wheelRadius = 0.38f;

        private float _spin;
        private float _roll;
        private float _pitch;

        private void LateUpdate()
        {
            if (!van.IsRunning)
            {
                return;
            }

            VanMotion motion = van.Motion;
            float metres = motion.ForwardSpeed * Time.deltaTime;
            _spin = Mathf.Repeat(_spin + metres / wheelRadius * Mathf.Rad2Deg, 360f);
            Quaternion rolling = Quaternion.Euler(_spin, 0f, 0f);
            Turn(rearWheels, rolling);
            Turn(frontWheels, Quaternion.Euler(0f, motion.Steer, 0f) * rolling);

            float share = 1f - Mathf.Exp(-settings.LeanSharpness * Time.deltaTime);
            _roll = Mathf.Lerp(_roll, motion.Cornering * settings.RollDegrees, share);
            _pitch = Mathf.Lerp(_pitch, -motion.Push * settings.PitchDegrees, share);
            Turn(shell, Quaternion.Euler(_pitch, 0f, _roll));
        }

        private static void Turn(Transform[] parts, Quaternion rotation)
        {
            foreach (Transform part in parts)
            {
                part.localRotation = rotation;
            }
        }
    }
}

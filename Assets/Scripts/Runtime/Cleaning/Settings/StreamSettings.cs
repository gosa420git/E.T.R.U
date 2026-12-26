using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Stream Settings", fileName = "StreamSettings")]
    public sealed class StreamSettings : ScriptableObject
    {
        [Header("Aiming (degrees)")]
        [Tooltip("Degrees the stream turns per pixel of mouse movement.")]
        [SerializeField, Min(0.001f)] private float degreesPerPixel = 0.07f;
        [SerializeField] private float startPitch = -20f;
        [SerializeField] private float minPitch = -75f;
        [SerializeField] private float maxPitch = 20f;
        [SerializeField, Range(1f, 90f)] private float maxYaw = 50f;
        [Tooltip("How much of the aim movement the camera follows (0-1).")]
        [SerializeField, Range(0f, 1f)] private float cameraFollow = 0.15f;

        [Header("Flight")]
        [Tooltip("Speed at full pressure, in metres per second.")]
        [SerializeField, Min(0.1f)] private float exitSpeed = 2.2f;
        [SerializeField, Min(0f)] private float gravity = 9.81f;
        [Tooltip("Length of one simulation step in seconds. Smaller is smoother and slower.")]
        [SerializeField, Range(0.005f, 0.05f)] private float stepSeconds = 0.015f;
        [SerializeField, Range(8, 128)] private int maxSteps = 64;
        [SerializeField] private LayerMask hitMask = Physics.DefaultRaycastLayers;

        [Header("Wobble")]
        [Tooltip("How far the stream drifts from the aim, in degrees.")]
        [SerializeField, Min(0f)] private float wobbleDegrees = 1.2f;
        [SerializeField, Min(0f)] private float wobbleFrequency = 1.6f;

        public float DegreesPerPixel => degreesPerPixel;
        public float StartPitch => startPitch;
        public float MinPitch => minPitch;
        public float MaxPitch => maxPitch;
        public float MaxYaw => maxYaw;
        public float CameraFollow => cameraFollow;
        public float ExitSpeed => exitSpeed;
        public float Gravity => gravity;
        public float StepSeconds => stepSeconds;
        public int MaxSteps => maxSteps;
        public LayerMask HitMask => hitMask;
        public float WobbleDegrees => wobbleDegrees;
        public float WobbleFrequency => wobbleFrequency;
    }
}

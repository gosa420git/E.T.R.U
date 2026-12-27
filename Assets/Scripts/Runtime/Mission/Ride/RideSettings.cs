using UnityEngine;

namespace Etru.Mission.Ride
{
    [CreateAssetMenu(menuName = "E.T.R.U/Driving/Ride Settings", fileName = "RideSettings")]
    public sealed class RideSettings : ScriptableObject
    {
        [Tooltip("Seconds the camera needs from his eyes to the place behind the van, and back.")]
        [SerializeField, Min(0f)] private float glideSeconds = 1.2f;
        [Tooltip("The camera curves around this point, in metres from the van: to the side, up, forward.")]
        [SerializeField] private Vector3 glideBend = new(4.5f, 3.5f, -2f);
        [Tooltip("He gets out only below this speed, in metres per second.")]
        [SerializeField, Min(0f)] private float getOutSpeed = 1.5f;
        [Tooltip("Room he needs to stand next to the van, as a radius in metres.")]
        [SerializeField, Min(0.05f)] private float standingRadius = 0.3f;
        [Tooltip("Room he needs above the ground, in metres.")]
        [SerializeField, Min(0.7f)] private float standingHeight = 1.75f;

        public float GlideSeconds => glideSeconds;
        public Vector3 GlideBend => glideBend;
        public float GetOutSpeed => getOutSpeed;
        public float StandingRadius => standingRadius;
        public float StandingHeight => standingHeight;
    }
}

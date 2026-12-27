using UnityEngine;

namespace Etru.Route
{
    [CreateAssetMenu(menuName = "E.T.R.U/Driving/Route Settings", fileName = "RouteSettings")]
    public sealed class RouteSettings : ScriptableObject
    {
        [Tooltip("The van has arrived within this distance of the parking place, in metres.")]
        [SerializeField, Min(0.5f)] private float parkingRadius = 6f;

        [Header("Marker")]
        [Tooltip("Metres it floats up and down.")]
        [SerializeField, Min(0f)] private float bobHeight = 0.25f;
        [Tooltip("Times per second.")]
        [SerializeField, Min(0f)] private float bobFrequency = 0.7f;
        [Tooltip("Degrees per second.")]
        [SerializeField] private float spinSpeed = 90f;

        public float ParkingRadius => parkingRadius;
        public float BobHeight => bobHeight;
        public float BobFrequency => bobFrequency;
        public float SpinSpeed => spinSpeed;
    }
}

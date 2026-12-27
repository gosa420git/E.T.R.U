using UnityEngine;

namespace Etru.Driving
{
    [CreateAssetMenu(menuName = "E.T.R.U/Driving/Chase Camera Settings", fileName = "ChaseSettings")]
    public sealed class ChaseSettings : ScriptableObject
    {
        [SerializeField] private ChaseRules rules = ChaseRules.Default;
        [Tooltip("Metres between the camera and the van.")]
        [SerializeField, Min(0.5f)] private float distance = 7.5f;
        [Tooltip("The camera looks at a point this high above the ground, in metres.")]
        [SerializeField, Min(0f)] private float lookHeight = 2.2f;
        [Tooltip("Room the camera needs between itself and a wall, in metres.")]
        [SerializeField, Min(0.01f)] private float wallRadius = 0.35f;
        [Tooltip("How quickly it moves back out after a wall, in metres per second.")]
        [SerializeField, Min(0.1f)] private float returnSpeed = 6f;
        [Tooltip("The van counts as moving above this speed, in metres per second.")]
        [SerializeField, Min(0f)] private float movingSpeed = 1f;

        public ChaseRules Rules => rules;
        public float Distance => distance;
        public float LookHeight => lookHeight;
        public float WallRadius => wallRadius;
        public float ReturnSpeed => returnSpeed;
        public float MovingSpeed => movingSpeed;
    }
}

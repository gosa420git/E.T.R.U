using UnityEngine;

namespace Etru.Core
{
    [CreateAssetMenu(menuName = "E.T.R.U/Shadow Settings", fileName = "ShadowSettings")]
    public sealed class ShadowSettings : ScriptableObject
    {
        [Tooltip("Shadows are drawn up to this distance from the camera, in metres. Farther means less sharp.")]
        [SerializeField, Min(1f)] private float distance = 45f;

        [Tooltip("Moves shadows away from what casts them. Too low draws stripes on walls, too high lets things float.")]
        [SerializeField, Min(0f)] private float depthBias = 0.5f;
        [Tooltip("Makes the shape that casts the shadow thinner. Same trade-off.")]
        [SerializeField, Min(0f)] private float normalBias = 0.25f;

        public float Distance => distance;
        public float DepthBias => depthBias;
        public float NormalBias => normalBias;
    }
}

using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Splat Settings", fileName = "SplatSettings")]
    public sealed class SplatSettings : ScriptableObject
    {
        [Tooltip("Oldest splats are reused once this many are on screen.")]
        [SerializeField, Range(8, 512)] private int maxSplats = 160;
        [Tooltip("A new hit closer than this to an existing splat makes that splat bigger.")]
        [SerializeField, Min(0.001f)] private float mergeDistance = 0.03f;
        [SerializeField, Min(0.001f)] private float startRadius = 0.022f;
        [SerializeField, Min(0.001f)] private float maxRadius = 0.075f;
        [SerializeField, Min(0f)] private float growthPerMl = 0.0025f;

        [Tooltip("Surfaces a splat can lie on.")]
        [SerializeField] private LayerMask surfaceMask = Physics.DefaultRaycastLayers;

        public int MaxSplats => maxSplats;
        public float MergeDistance => mergeDistance;
        public float StartRadius => startRadius;
        public float MaxRadius => maxRadius;
        public float GrowthPerMl => growthPerMl;
        public LayerMask SurfaceMask => surfaceMask;
    }
}

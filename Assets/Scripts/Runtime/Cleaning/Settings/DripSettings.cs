using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Drip Settings", fileName = "DripSettings")]
    public sealed class DripSettings : ScriptableObject
    {
        [Tooltip("A new drip starts after this many millilitres on the rim.")]
        [SerializeField, Min(0.1f)] private float mlPerDrip = 1.5f;
        [Tooltip("Oldest drips are reused once this many are on screen.")]
        [SerializeField, Range(1, 128)] private int maxDrips = 40;
        [Tooltip("Share of drips that run into the bowl. The others run down the outside.")]
        [SerializeField, Range(0f, 1f)] private float intoBowlShare = 0.6f;
        [Tooltip("Shortest and longest drip, in metres.")]
        [SerializeField] private Vector2 length = new(0.08f, 0.28f);
        [Tooltip("Metres per second at the start. It slows down towards the end.")]
        [SerializeField, Min(0.01f)] private float speed = 0.16f;
        [SerializeField, Min(0.001f)] private float width = 0.016f;
        [SerializeField] private LayerMask surfaceMask = Physics.DefaultRaycastLayers;

        public float MlPerDrip => mlPerDrip;
        public int MaxDrips => maxDrips;
        public float IntoBowlShare => intoBowlShare;
        public Vector2 Length => length;
        public float Speed => speed;
        public float Width => width;
        public LayerMask SurfaceMask => surfaceMask;
    }
}

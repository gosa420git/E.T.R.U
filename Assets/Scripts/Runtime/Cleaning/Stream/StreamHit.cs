using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Where the stream landed this frame and how much liquid arrived.</summary>
    public readonly struct StreamHit
    {
        public StreamHit(Vector3 point, Vector3 normal, SurfaceKind kind, float ml)
        {
            Point = point;
            Normal = normal;
            Kind = kind;
            Ml = ml;
        }

        public Vector3 Point { get; }
        public Vector3 Normal { get; }
        public SurfaceKind Kind { get; }
        public float Ml { get; }
    }
}

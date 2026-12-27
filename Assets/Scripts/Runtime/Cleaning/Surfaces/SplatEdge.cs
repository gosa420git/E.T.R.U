using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>A place where a splat reaches the edge of its surface, so the liquid runs over it.</summary>
    public readonly struct SplatEdge
    {
        public SplatEdge(Vector3 point, Vector3 normal, Vector3 outward)
        {
            Point = point;
            Normal = normal;
            Outward = outward;
        }

        public Vector3 Point { get; }
        public Vector3 Normal { get; }

        /// <summary>Direction along the surface that leads over the edge.</summary>
        public Vector3 Outward { get; }
    }
}

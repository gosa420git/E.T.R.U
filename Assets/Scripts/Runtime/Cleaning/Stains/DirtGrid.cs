using System;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// Dirt values (0-1) at points on a surface. Only dirt above the visible threshold counts,
    /// so the player is never asked to clean something that cannot be seen.
    /// </summary>
    public sealed class DirtGrid
    {
        private readonly Vector3[] _points;
        private readonly float[] _dirt;
        private readonly float _visibleThreshold;

        public DirtGrid(Vector3[] points, float[] dirt, float visibleThreshold)
        {
            if (points.Length != dirt.Length)
            {
                throw new ArgumentException("Every point needs exactly one dirt value.");
            }

            _points = points;
            _dirt = dirt;
            _visibleThreshold = visibleThreshold;

            foreach (float value in dirt)
            {
                InitialAmount += Visible(value);
            }

            RemainingAmount = InitialAmount;
        }

        public float InitialAmount { get; }
        public float RemainingAmount { get; private set; }
        public int Count => _dirt.Length;
        public float this[int index] => _dirt[index];

        /// <summary>Removes dirt around a point, strongest in the middle. Returns true if anything changed.</summary>
        public bool Clean(Vector3 centre, float radius, float amount)
        {
            float sqrRadius = radius * radius;
            float remaining = 0f;
            bool changed = false;

            for (int i = 0; i < _dirt.Length; i++)
            {
                float dirt = _dirt[i];
                if (dirt <= 0f)
                {
                    continue;
                }

                float sqrDistance = (_points[i] - centre).sqrMagnitude;
                if (sqrDistance < sqrRadius)
                {
                    float falloff = 1f - sqrDistance / sqrRadius;
                    dirt = Math.Max(0f, dirt - amount * falloff);
                    _dirt[i] = dirt;
                    changed = true;
                }

                remaining += Visible(dirt);
            }

            RemainingAmount = remaining;
            return changed;
        }

        public void Clear()
        {
            Array.Clear(_dirt, 0, _dirt.Length);
            RemainingAmount = 0f;
        }

        private float Visible(float dirt) => Math.Max(0f, dirt - _visibleThreshold);
    }
}

using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>All stains of one toilet, seen as a single job.</summary>
    public sealed class StainGroup : MonoBehaviour
    {
        private Stain[] _stains;

        /// <summary>Share of the starting stain area that can no longer be seen (0-1).</summary>
        public float CleanedFraction { get; private set; }

        /// <summary>True only when not a single visible spot is left.</summary>
        public bool IsClean { get; private set; }

        private void Awake() => _stains = GetComponentsInChildren<Stain>();

        public void Clean(Vector3 worldPoint, float ml)
        {
            int initial = 0;
            int remaining = 0;
            foreach (Stain stain in _stains)
            {
                stain.Clean(worldPoint, ml);
                initial += stain.InitialArea;
                remaining += stain.RemainingArea;
            }

            IsClean = remaining == 0;
            CleanedFraction = IsClean ? 1f : 1f - remaining / (float)initial;
        }
    }
}

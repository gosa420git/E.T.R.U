using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>All stains of one toilet, seen as a single job.</summary>
    public sealed class StainGroup : MonoBehaviour
    {
        private Stain[] _stains;

        /// <summary>Share of the starting stain area that can no longer be seen (0-1).</summary>
        public float CleanedFraction { get; private set; }

        /// <summary>True when nothing is left that a player could find.</summary>
        public bool IsClean { get; private set; }

        private void Awake() => _stains = GetComponentsInChildren<Stain>();

        /// <param name="doneAt">Cleaned share (0-1) at which the last specks go by themselves.</param>
        public void Clean(Vector3 worldPoint, float ml, float doneAt)
        {
            int initial = 0;
            int remaining = 0;
            foreach (Stain stain in _stains)
            {
                stain.Clean(worldPoint, ml);
                initial += stain.InitialArea;
                remaining += stain.RemainingArea;
            }

            CleanedFraction = initial == 0 ? 1f : 1f - remaining / (float)initial;
            if (!IsClean && CleanedFraction >= doneAt)
            {
                ClearRemains();
            }
        }

        private void ClearRemains()
        {
            foreach (Stain stain in _stains)
            {
                stain.Clear();
            }

            CleanedFraction = 1f;
            IsClean = true;
        }
    }
}

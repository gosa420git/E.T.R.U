using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>All stains of one toilet, seen as a single job.</summary>
    public sealed class StainGroup : MonoBehaviour
    {
        private Stain[] _stains;

        /// <summary>Share of the starting dirt that is gone (0-1).</summary>
        public float CleanedFraction { get; private set; }

        private void Awake() => _stains = GetComponentsInChildren<Stain>();

        public void Clean(Vector3 worldPoint, float ml)
        {
            float initial = 0f;
            float remaining = 0f;
            foreach (Stain stain in _stains)
            {
                stain.Clean(worldPoint, ml);
                initial += stain.InitialAmount;
                remaining += stain.RemainingAmount;
            }

            CleanedFraction = initial > 0f ? 1f - remaining / initial : 1f;
        }

        public void ClearRemains()
        {
            foreach (Stain stain in _stains)
            {
                stain.ClearRemains();
            }

            CleanedFraction = 1f;
        }
    }
}

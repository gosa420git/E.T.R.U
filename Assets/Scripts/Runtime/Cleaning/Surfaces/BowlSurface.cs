using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>The bowl is one mesh, so its top band is told apart as the rim by height.</summary>
    public sealed class BowlSurface : SpraySurface
    {
        [Tooltip("Height of the band at the top of the bowl that counts as the rim, in metres.")]
        [SerializeField, Min(0f)] private float rimHeight = 0.035f;

        private float _rimStartY;

        private void Awake()
        {
            _rimStartY = GetComponent<Collider>().bounds.max.y - rimHeight;
        }

        public override SurfaceKind KindAt(Vector3 worldPoint) =>
            worldPoint.y >= _rimStartY ? SurfaceKind.Rim : base.KindAt(worldPoint);
    }
}

using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// The bowl is one mesh, so its parts are told apart by shape: the top band and
    /// the outside count as the rim, and only the inside is free to hit.
    /// </summary>
    public sealed class BowlSurface : SpraySurface
    {
        [Tooltip("Height of the band at the top of the bowl that counts as the rim, in metres.")]
        [SerializeField, Min(0f)] private float rimHeight = 0.035f;

        [Tooltip("Middle of the drain in world space. Walls that face away from it are the outside.")]
        [SerializeField] private Vector3 drain;
        [Tooltip("Everything this close to the drain is inside, in metres.")]
        [SerializeField, Min(0f)] private float drainRadius = 0.1f;

        private float _rimStartY;

        private void Awake() => _rimStartY = GetComponent<Collider>().bounds.max.y - rimHeight;

        public override SurfaceKind KindAt(Vector3 worldPoint, Vector3 normal)
        {
            return worldPoint.y >= _rimStartY || FacesOutward(worldPoint, normal) ? SurfaceKind.Rim : base.KindAt(worldPoint, normal);
        }

        private bool FacesOutward(Vector3 worldPoint, Vector3 normal)
        {
            var fromDrain = new Vector2(worldPoint.x - drain.x, worldPoint.z - drain.z);
            return fromDrain.sqrMagnitude > drainRadius * drainRadius
                && Vector2.Dot(fromDrain, new Vector2(normal.x, normal.z)) > 0f;
        }
    }
}

using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Tells the stream what kind of thing a collider is.</summary>
    [RequireComponent(typeof(Collider))]
    public class SpraySurface : MonoBehaviour
    {
        [SerializeField] private SurfaceKind kind = SurfaceKind.Tiles;

        public virtual SurfaceKind KindAt(Vector3 worldPoint, Vector3 normal) => kind;
    }
}

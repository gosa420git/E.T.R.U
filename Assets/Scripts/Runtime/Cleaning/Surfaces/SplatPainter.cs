using System.Collections.Generic;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Leaves yellow marks where the stream missed. Marks are pooled and grow in place.</summary>
    public sealed class SplatPainter : MonoBehaviour
    {
        private const float SurfaceOffset = 0.002f;
        private const float MinNormalDot = 0.9f;

        [SerializeField] private SplatSettings settings;
        [SerializeField] private Material material;

        private readonly List<Transform> _splats = new();
        private Mesh _mesh;
        private int _nextToReuse;

        public void Paint(Vector3 point, Vector3 normal, float ml)
        {
            Transform splat = FindNearby(point, normal);
            if (splat == null)
            {
                splat = TakeSplat();
                splat.SetPositionAndRotation(
                    point + normal * SurfaceOffset,
                    Quaternion.FromToRotation(Vector3.up, normal)
                        * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
                SetRadius(splat, settings.StartRadius);
                return;
            }

            SetRadius(splat, Mathf.Min(settings.MaxRadius, splat.localScale.x + settings.GrowthPerMl * ml));
        }

        private Transform FindNearby(Vector3 point, Vector3 normal)
        {
            float maxSqrDistance = settings.MergeDistance * settings.MergeDistance;
            foreach (Transform splat in _splats)
            {
                if ((splat.position - point).sqrMagnitude <= maxSqrDistance
                    && Vector3.Dot(splat.up, normal) >= MinNormalDot)
                {
                    return splat;
                }
            }

            return null;
        }

        private Transform TakeSplat()
        {
            if (_splats.Count >= settings.MaxSplats)
            {
                Transform reused = _splats[_nextToReuse];
                _nextToReuse = (_nextToReuse + 1) % _splats.Count;
                return reused;
            }

            if (_mesh == null)
            {
                _mesh = SplatMesh.Create();
            }

            var splat = new GameObject("Splat", typeof(MeshFilter), typeof(MeshRenderer));
            splat.transform.SetParent(transform, worldPositionStays: false);
            splat.GetComponent<MeshFilter>().sharedMesh = _mesh;
            var meshRenderer = splat.GetComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _splats.Add(splat.transform);
            return splat.transform;
        }

        private static void SetRadius(Transform splat, float radius) =>
            splat.localScale = new Vector3(radius, 1f, radius);

        private void OnDestroy()
        {
            if (_mesh != null)
            {
                Destroy(_mesh);
            }
        }
    }
}

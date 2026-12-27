using System.Collections.Generic;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Leaves yellow marks where the stream missed. Marks are pooled and grow in place.</summary>
    public sealed class SplatPainter : MonoBehaviour
    {
        private const float MinNormalDot = 0.9f;

        [SerializeField] private SplatSettings settings;
        [SerializeField] private Material material;

        private readonly List<Splat> _splats = new();
        private readonly List<Mesh> _meshes = new();
        private int _nextToReuse;

        /// <summary>Adds liquid. Returns true if the mark starts to run over the edge of its surface.</summary>
        public bool Paint(Vector3 point, Vector3 normal, float ml, out SplatEdge edge)
        {
            Splat splat = FindNearby(point, normal);
            return splat != null
                ? splat.Grow(settings.GrowthPerMl * ml, settings.MaxRadius, out edge)
                : TakeSplat().Begin(
                    point, normal, settings.StartRadius, Random.Range(0f, Mathf.PI * 2f), out edge);
        }

        private Splat FindNearby(Vector3 point, Vector3 normal)
        {
            float maxSqrDistance = settings.MergeDistance * settings.MergeDistance;
            foreach (Splat splat in _splats)
            {
                if ((splat.Point - point).sqrMagnitude <= maxSqrDistance
                    && Vector3.Dot(splat.Normal, normal) >= MinNormalDot)
                {
                    return splat;
                }
            }

            return null;
        }

        private Splat TakeSplat()
        {
            if (_splats.Count >= settings.MaxSplats)
            {
                Splat reused = _splats[_nextToReuse];
                _nextToReuse = (_nextToReuse + 1) % _splats.Count;
                return reused;
            }

            var mesh = new Mesh { name = "Splat" };
            var splatObject = new GameObject("Splat", typeof(MeshFilter), typeof(MeshRenderer));
            splatObject.transform.SetParent(transform, worldPositionStays: false);
            splatObject.GetComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = splatObject.GetComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var splat = new Splat(mesh, settings.SurfaceMask);
            _meshes.Add(mesh);
            _splats.Add(splat);
            return splat;
        }

        private void OnDestroy()
        {
            foreach (Mesh mesh in _meshes)
            {
                Destroy(mesh);
            }
        }
    }
}

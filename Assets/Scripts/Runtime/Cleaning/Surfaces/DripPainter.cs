using System.Collections.Generic;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Makes liquid on the toilet run down. Drips are pooled and stay visible when they stop.</summary>
    public sealed class DripPainter : MonoBehaviour
    {
        [SerializeField] private DripSettings settings;
        [SerializeField] private SplatPainter splats;
        [SerializeField] private Material material;
        [Tooltip("Middle of the drain in world space.")]
        [SerializeField] private Vector3 drain;

        private const float DirectionSpread = 25f;

        private readonly List<Drip> _drips = new();
        private readonly List<Mesh> _meshes = new();
        private float _pendingMl;
        private int _nextToReuse;

        public void Add(StreamHit hit)
        {
            _pendingMl += hit.Ml;
            if (_pendingMl < settings.MlPerDrip)
            {
                return;
            }

            _pendingMl = 0f;
            float length = Random.Range(settings.Length.x, settings.Length.y);
            TakeDrip().Begin(
                hit.Surface.transform, hit.Point, hit.Normal, DirectionFrom(hit.Point), length, settings.Width);
        }

        /// <summary>Lets liquid run over an edge: down the side below it, or straight to the floor.</summary>
        public void Spill(Transform source, SplatEdge edge) =>
            TakeDrip().Begin(source, edge.Point, edge.Normal, edge.Outward, settings.Length.y, settings.Width);

        /// <summary>A part that moves shakes off its drips. They reach other parts, so they cannot move along.</summary>
        public void RemoveFrom(Transform source)
        {
            foreach (Drip drip in _drips)
            {
                drip.RemoveFrom(source);
            }
        }

        /// <summary>Across the rim, either into the bowl or over its outer edge.</summary>
        private Vector3 DirectionFrom(Vector3 point)
        {
            Vector3 inward = Vector3.ProjectOnPlane(drain - point, Vector3.up);
            float side = Random.value < settings.IntoBowlShare ? 1f : -1f;
            float turn = Random.Range(-DirectionSpread, DirectionSpread);
            return Quaternion.Euler(0f, turn, 0f) * inward.normalized * side;
        }

        private void Update()
        {
            foreach (Drip drip in _drips)
            {
                if (drip.IsMoving && drip.Tick(settings.Speed, Time.deltaTime, out RaycastHit landing)
                    && LeavesMark(landing))
                {
                    splats.Paint(landing.collider, landing.point, landing.normal, 0f, out _);
                }
            }
        }

        private static bool LeavesMark(RaycastHit landing) =>
            landing.collider.TryGetComponent(out SpraySurface surface)
            && surface.KindAt(landing.point, landing.normal) != SurfaceKind.Bowl;

        private Drip TakeDrip()
        {
            if (_drips.Count >= settings.MaxDrips)
            {
                Drip reused = _drips[_nextToReuse];
                _nextToReuse = (_nextToReuse + 1) % _drips.Count;
                return reused;
            }

            var mesh = new Mesh { name = "Drip" };
            var dripObject = new GameObject("Drip", typeof(MeshFilter), typeof(MeshRenderer));
            dripObject.transform.SetParent(transform, worldPositionStays: false);
            dripObject.GetComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = dripObject.GetComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var drip = new Drip(mesh, settings.SurfaceMask);
            _meshes.Add(mesh);
            _drips.Add(drip);
            return drip;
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

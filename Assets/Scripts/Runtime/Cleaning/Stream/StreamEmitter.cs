using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Flies the stream along a ballistic arc from the nozzle and finds what it hits.</summary>
    public sealed class StreamEmitter : MonoBehaviour
    {
        [SerializeField] private StreamSettings settings;
        [SerializeField] private StreamView view;

        private Vector3[] _path;

        private void Awake() => _path = new Vector3[settings.MaxSteps + 1];

        /// <summary>Fires for one frame. Returns true if the stream reached a surface.</summary>
        public bool Fire(float pressure, float ml, out StreamHit streamHit)
        {
            bool hasHit = Trace(transform.forward, settings.ExitSpeed * pressure, out int pointCount, out RaycastHit hit);
            view.Show(_path, pointCount, pressure, hasHit, hit.normal);

            if (!hasHit)
            {
                streamHit = default;
                return false;
            }

            streamHit = new StreamHit(hit.collider, hit.point, hit.normal, KindOf(hit), ml);
            return true;
        }

        /// <summary>What a stream in this direction would hit. Nothing is drawn.</summary>
        public bool TryPredict(Vector3 direction, float pressure, out SurfaceKind kind)
        {
            bool hasHit = Trace(direction, settings.ExitSpeed * pressure, out _, out RaycastHit hit);
            kind = hasHit ? KindOf(hit) : SurfaceKind.Neutral;
            return hasHit;
        }

        public void Stop() => view.Hide();

        private static SurfaceKind KindOf(RaycastHit hit) =>
            hit.collider.TryGetComponent(out SpraySurface surface)
                ? surface.KindAt(hit.point, hit.normal)
                : SurfaceKind.Neutral;

        private bool Trace(Vector3 direction, float speed, out int pointCount, out RaycastHit hit)
        {
            Vector3 position = transform.position;
            Vector3 velocity = direction * speed;
            _path[0] = position;

            for (int step = 1; step < _path.Length; step++)
            {
                velocity += Vector3.down * (settings.Gravity * settings.StepSeconds);
                Vector3 next = position + velocity * settings.StepSeconds;

                if (Physics.Linecast(position, next, out hit, settings.HitMask, QueryTriggerInteraction.Ignore))
                {
                    _path[step] = hit.point;
                    pointCount = step + 1;
                    return true;
                }

                _path[step] = next;
                position = next;
            }

            hit = default;
            pointCount = _path.Length;
            return false;
        }
    }
}

using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Draws the stream as a stylised yellow line with droplets where it lands.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public sealed class StreamView : MonoBehaviour
    {
        [SerializeField] private ParticleSystem droplets;
        [SerializeField, Min(0.001f)] private float width = 0.014f;
        [Tooltip("The dying stream never gets thinner than this share of its width.")]
        [SerializeField, Range(0f, 1f)] private float thinnest = 0.3f;

        private LineRenderer _line;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.useWorldSpace = true;
            Hide();
        }

        public void Show(Vector3[] path, int pointCount, float pressure, bool hasHit, Vector3 hitNormal)
        {
            _line.enabled = true;
            _line.widthMultiplier = width * Mathf.Max(thinnest, pressure);
            _line.positionCount = pointCount;
            _line.SetPositions(path);

            if (!hasHit)
            {
                StopDroplets();
                return;
            }

            droplets.transform.SetPositionAndRotation(
                path[pointCount - 1], Quaternion.LookRotation(hitNormal));
            if (!droplets.isEmitting)
            {
                droplets.Play();
            }
        }

        public void Hide()
        {
            _line.enabled = false;
            StopDroplets();
        }

        private void StopDroplets()
        {
            if (droplets.isEmitting)
            {
                droplets.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}

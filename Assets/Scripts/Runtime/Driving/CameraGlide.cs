using UnityEngine;

namespace Etru.Driving
{
    /// <summary>Moves a camera from one view to another in a curve, so it goes around the van and not through it.</summary>
    public sealed class CameraGlide
    {
        private readonly float _seconds;
        private float _progress;

        public CameraGlide(float seconds) => _seconds = seconds;

        public bool IsDone => _progress >= 1f;

        public void Tick(float deltaTime) =>
            _progress = _seconds > 0f ? Mathf.Clamp01(_progress + deltaTime / _seconds) : 1f;

        /// <param name="bend">The curve is pulled towards this point.</param>
        public Pose Between(Pose from, Pose to, Vector3 bend)
        {
            float t = Mathf.SmoothStep(0f, 1f, _progress);
            Vector3 position = Vector3.Lerp(
                Vector3.Lerp(from.position, bend, t), Vector3.Lerp(bend, to.position, t), t);
            return new Pose(position, Quaternion.Slerp(from.rotation, to.rotation, t));
        }
    }
}

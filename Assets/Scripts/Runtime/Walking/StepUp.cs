using UnityEngine;

namespace Etru.Walking
{
    /// <summary>Slides the body and the eyes to another player object, so the switch to it cannot be seen.</summary>
    public sealed class StepUp
    {
        private readonly Transform _body;
        private readonly Camera _eyes;
        private readonly Transform _place;
        private readonly Camera _view;
        private readonly float _seconds;
        private readonly Vector3 _startPosition;
        private readonly Quaternion _startRotation;
        private readonly Quaternion _startLook;
        private readonly float _startFieldOfView;
        private float _progress;

        public StepUp(Transform body, Camera eyes, Transform place, Camera view, float seconds)
        {
            _body = body;
            _eyes = eyes;
            _place = place;
            _view = view;
            _seconds = seconds;
            _startPosition = body.position;
            _startRotation = body.rotation;
            _startLook = eyes.transform.localRotation;
            _startFieldOfView = eyes.fieldOfView;
        }

        /// <summary>Returns true when he has arrived.</summary>
        public bool Tick(float deltaTime)
        {
            _progress = Mathf.Clamp01(_progress + deltaTime / _seconds);
            float t = Mathf.SmoothStep(0f, 1f, _progress);
            _body.SetPositionAndRotation(
                Vector3.Lerp(_startPosition, _place.position, t),
                Quaternion.Slerp(_startRotation, _place.rotation, t));
            _eyes.transform.localRotation = Quaternion.Slerp(_startLook, _view.transform.localRotation, t);
            _eyes.fieldOfView = Mathf.Lerp(_startFieldOfView, _view.fieldOfView, t);
            return _progress >= 1f;
        }
    }
}

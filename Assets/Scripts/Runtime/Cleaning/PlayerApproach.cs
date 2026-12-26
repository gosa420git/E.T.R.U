using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Lets Gordan step up to the toilet while the stream dies down, then steps back.</summary>
    public sealed class PlayerApproach : MonoBehaviour
    {
        [SerializeField] private FlowSettings settings;

        private Vector3 _restPosition;
        private float _distance;

        private void Awake() => _restPosition = transform.position;

        /// <summary>Pulling the mouse back moves him forward, as if pulling the toilet closer.</summary>
        public void StepUp(float mouseDeltaY) =>
            MoveTo(Mathf.Clamp(_distance - mouseDeltaY * settings.ApproachPerPixel, 0f, settings.MaxApproach));

        public void StepBack(float deltaTime) =>
            MoveTo(Mathf.MoveTowards(_distance, 0f, settings.ReturnSpeed * deltaTime));

        private void MoveTo(float distance)
        {
            _distance = distance;
            transform.position = _restPosition + transform.forward * distance;
        }
    }
}

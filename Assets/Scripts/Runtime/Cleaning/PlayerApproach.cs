using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Walks Gordan closer to the toilet or away from it. He stays where the player leaves him.</summary>
    public sealed class PlayerApproach : MonoBehaviour
    {
        [SerializeField] private FlowSettings settings;

        private Vector3 _startPosition;
        private float _distance;

        private void Awake() => _startPosition = transform.position;

        /// <summary>Pushing the mouse forward brings him closer to the toilet, pulling it back moves him away.</summary>
        public void Move(float mouseDeltaY)
        {
            _distance = Mathf.Clamp(
                _distance + mouseDeltaY * settings.ApproachPerPixel, -settings.MaxRetreat, settings.MaxApproach);
            transform.position = _startPosition + transform.forward * _distance;
        }
    }
}

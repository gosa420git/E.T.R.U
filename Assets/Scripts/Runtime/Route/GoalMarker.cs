using UnityEngine;

namespace Etru.Route
{
    /// <summary>The yellow sign in the world that shows where to go. The beam is seen above the roofs.</summary>
    public sealed class GoalMarker : MonoBehaviour
    {
        [SerializeField] private RouteSettings settings;
        [Tooltip("The part that spins and floats up and down.")]
        [SerializeField] private Transform sign;

        private Vector3 _signPosition;
        private float _time;

        public Vector3 Position => transform.position;

        private void Awake() => _signPosition = sign.localPosition;

        public void MoveTo(Transform target) => transform.position = target.position;

        private void Update()
        {
            _time += Time.deltaTime;
            float height = Mathf.Sin(_time * settings.BobFrequency * Mathf.PI * 2f) * settings.BobHeight;
            sign.localPosition = _signPosition + Vector3.up * height;
            sign.localRotation = Quaternion.Euler(0f, _time * settings.SpinSpeed, 0f);
        }
    }
}

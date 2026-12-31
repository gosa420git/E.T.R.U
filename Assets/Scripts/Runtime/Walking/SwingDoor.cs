using UnityEngine;

namespace Etru.Walking
{
    /// <summary>A door that turns around its own origin. In the scene it is closed.</summary>
    public sealed class SwingDoor : MonoBehaviour
    {
        [SerializeField] private DoorSettings settings;

        private Quaternion _closed;
        private float _angle;
        private float _targetAngle;

        private void Awake() => _closed = transform.localRotation;

        public void Open() => _targetAngle = settings.OpenAngle;

        public void Close() => _targetAngle = 0f;

        public bool IsOpen => !Mathf.Approximately(_targetAngle, 0f);

        public void Toggle()
        {
            if (IsOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        private void Update()
        {
            if (Mathf.Approximately(_angle, _targetAngle))
            {
                return;
            }

            float speed = Mathf.Abs(settings.OpenAngle) / settings.Seconds;
            _angle = Mathf.MoveTowards(_angle, _targetAngle, speed * Time.deltaTime);
            transform.localRotation = _closed * Quaternion.Euler(0f, _angle, 0f);
        }
    }
}

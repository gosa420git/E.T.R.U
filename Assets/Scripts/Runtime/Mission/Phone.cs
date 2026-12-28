using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>The desk phone. The handset shakes while it rings and is off the hook during a call.</summary>
    [RequireComponent(typeof(Interactable))]
    public sealed class Phone : MonoBehaviour
    {
        [SerializeField] private PhoneSettings settings;
        [SerializeField] private Transform handset;

        private Interactable _interactable;
        private Vector3 _hookPosition;
        private bool _isWaiting;
        private float _time;

        /// <summary>When it rings and when it is quiet. A mobile phone rings in the same rhythm.</summary>
        public RingPattern Pattern => settings.Pattern;

        /// <summary>It makes noise in this moment. Between two rings it is quiet.</summary>
        public bool IsRinging => _isWaiting && settings.Pattern.IsRingingAt(_time);

        private void Awake()
        {
            _interactable = GetComponent<Interactable>();
            _hookPosition = handset.localPosition;
        }

        public void StartRinging()
        {
            _isWaiting = true;
            _time = 0f;
            _interactable.IsAvailable = true;
        }

        public void PickUp()
        {
            _isWaiting = false;
            _interactable.IsAvailable = false;
            handset.localPosition = _hookPosition + Vector3.up * settings.LiftHeight;
            handset.localRotation = Quaternion.identity;
        }

        /// <summary>Another phone on the same line was answered, so this one goes quiet.</summary>
        public void StopRinging()
        {
            _isWaiting = false;
            _interactable.IsAvailable = false;
            handset.localRotation = Quaternion.identity;
        }

        public void HangUp() => handset.localPosition = _hookPosition;

        public void Tick(float deltaTime)
        {
            if (!_isWaiting)
            {
                return;
            }

            _time += deltaTime;
            float angle = IsRinging
                ? Mathf.Sin(_time * settings.ShakeFrequency * Mathf.PI * 2f) * settings.ShakeDegrees
                : 0f;
            handset.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}

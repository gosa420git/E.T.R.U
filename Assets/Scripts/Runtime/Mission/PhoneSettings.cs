using UnityEngine;

namespace Etru.Mission
{
    [CreateAssetMenu(menuName = "E.T.R.U/Mission/Phone Settings", fileName = "PhoneSettings")]
    public sealed class PhoneSettings : ScriptableObject
    {
        [SerializeField] private RingPattern pattern = RingPattern.Default;
        [Tooltip("Degrees the handset shakes while it rings.")]
        [SerializeField, Min(0f)] private float shakeDegrees = 7f;
        [Tooltip("Shakes per second.")]
        [SerializeField, Min(0f)] private float shakeFrequency = 13f;
        [Tooltip("Metres the handset is lifted during the call.")]
        [SerializeField, Min(0f)] private float liftHeight = 0.25f;

        public RingPattern Pattern => pattern;
        public float ShakeDegrees => shakeDegrees;
        public float ShakeFrequency => shakeFrequency;
        public float LiftHeight => liftHeight;
    }
}

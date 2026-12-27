using UnityEngine;

namespace Etru.Driving
{
    [CreateAssetMenu(menuName = "E.T.R.U/Driving/Van Settings", fileName = "VanSettings")]
    public sealed class VanSettings : ScriptableObject
    {
        [SerializeField] private VanRules rules = VanRules.Default;

        [Header("Look")]
        [Tooltip("Degrees the body leans to the side in the sharpest turn.")]
        [SerializeField, Min(0f)] private float rollDegrees = 5f;
        [Tooltip("Degrees the nose dips under full braking.")]
        [SerializeField, Min(0f)] private float pitchDegrees = 3f;
        [Tooltip("How quickly the body follows. Higher is stiffer.")]
        [SerializeField, Min(0.1f)] private float leanSharpness = 7f;

        public VanRules Rules => rules;
        public float RollDegrees => rollDegrees;
        public float PitchDegrees => pitchDegrees;
        public float LeanSharpness => leanSharpness;
    }
}

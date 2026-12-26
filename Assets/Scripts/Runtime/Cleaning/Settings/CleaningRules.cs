using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Cleaning Rules", fileName = "CleaningRules")]
    public sealed class CleaningRules : ScriptableObject
    {
        [Tooltip("Time limit of this level in seconds. 0 means no limit.")]
        [SerializeField, Min(0f)] private float timeLimitSeconds = 120f;
        [SerializeField] private ScoreRules score = ScoreRules.Default;

        public float TimeLimitSeconds => timeLimitSeconds;
        public ScoreRules Score => score;
    }
}

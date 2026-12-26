using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Cleaning Rules", fileName = "CleaningRules")]
    public sealed class CleaningRules : ScriptableObject
    {
        [Tooltip("Time limit of this level in seconds. 0 means no limit.")]
        [SerializeField, Min(0f)] private float timeLimitSeconds = 120f;
        [Tooltip("The job is done once this share of the dirt is gone (0-1). The rest is then wiped and counts as clean.")]
        [SerializeField, Range(0.5f, 1f)] private float doneAtCleaned = 0.97f;
        [SerializeField] private ScoreRules score = ScoreRules.Default;

        public float TimeLimitSeconds => timeLimitSeconds;
        public float DoneAtCleaned => doneAtCleaned;
        public ScoreRules Score => score;
    }
}

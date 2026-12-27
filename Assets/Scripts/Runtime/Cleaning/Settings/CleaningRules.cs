using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Cleaning Rules", fileName = "CleaningRules")]
    public sealed class CleaningRules : ScriptableObject
    {
        [Tooltip("Time limit of this level in seconds. 0 means no limit.")]
        [SerializeField, Min(0f)] private float timeLimitSeconds = 120f;
        [Tooltip("Share of the dirt that has to be washed off (0-1). The tiny rest then goes by itself, "
            + "so nobody has to hunt for the last speck.")]
        [SerializeField, Range(0.9f, 1f)] private float doneAtCleaned = 0.995f;
        [SerializeField] private ScoreRules score = ScoreRules.Default;

        public float TimeLimitSeconds => timeLimitSeconds;
        public float DoneAtCleaned => doneAtCleaned;
        public ScoreRules Score => score;
    }
}

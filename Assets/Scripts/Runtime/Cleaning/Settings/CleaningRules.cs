using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Cleaning Rules", fileName = "CleaningRules")]
    public sealed class CleaningRules : ScriptableObject
    {
        [Tooltip("The job is done once this share of the dirt is gone (0-1).")]
        [SerializeField, Range(0.5f, 1f)] private float doneAtCleaned = 0.97f;
        [SerializeField] private ScoreRules score = ScoreRules.Default;

        public float DoneAtCleaned => doneAtCleaned;
        public ScoreRules Score => score;
    }
}

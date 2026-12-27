using UnityEngine;

namespace Etru.Dialogues
{
    [CreateAssetMenu(menuName = "E.T.R.U/Dialogue/Settings", fileName = "DialogueSettings")]
    public sealed class DialogueSettings : ScriptableObject
    {
        [SerializeField] private ReadingPace pace = ReadingPace.Default;

        public ReadingPace Pace => pace;
    }
}

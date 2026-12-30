using Etru.Dialogues;
using Etru.Localization;
using Etru.Mission;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>The lines and the lost points while somebody stands in the door of the toilet.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class BargeInHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";

        [SerializeField] private BargeIn bargeIn;
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private Localizer localizer;
        [Tooltip("Text of the lost points, with {0} for the number.")]
        [SerializeField] private string penaltyKey = "raft.late";

        private VisualElement _screen;
        private VisualElement _subtitle;
        private Label _late;
        private Label _speaker;
        private Label _line;
        private bool? _shown;
        private string _shownLine;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _screen = root.Q("barge-in");
            _subtitle = root.Q("subtitle");
            _late = root.Q<Label>("late");
            _speaker = root.Q<Label>("speaker");
            _line = root.Q<Label>("line");
            localizer.LanguageChanged += Refresh;
        }

        private void OnDisable() => localizer.LanguageChanged -= Refresh;

        private void LateUpdate()
        {
            bool isShown = bargeIn.IsShowing;
            if (isShown != _shown || play.Dialogue.Current?.textKey != _shownLine)
            {
                Refresh();
            }
        }

        private void Refresh()
        {
            _shown = bargeIn.IsShowing;
            _screen.EnableInClassList(HiddenClass, _shown != true);
            _late.text = localizer.Format(penaltyKey, bargeIn.PenaltyPoints);

            DialogueLine? line = play.Dialogue.Current;
            _shownLine = line?.textKey;
            _subtitle.EnableInClassList(HiddenClass, line == null);
            if (line is { } spoken)
            {
                _speaker.text = localizer.Get(spoken.speakerKey);
                _line.text = localizer.Get(spoken.textKey);
            }
        }
    }
}

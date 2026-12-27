using Etru.Cleaning;
using Etru.Dialogues;
using Etru.Localization;
using Etru.Mission;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// Objective, prompts, subtitles, start and pause screens and fades of a scene on foot.
    /// It only reads the game state and rebuilds a text when what it shows has changed.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class MissionHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";
        private const string FocusClass = "crosshair--focus";

        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private CleaningInput input;
        [SerializeField] private Localizer localizer;
        [Tooltip("Localization keys of the screen before the first click.")]
        [SerializeField] private string startTitleKey;
        [SerializeField] private string startBodyKey;

        private VisualElement _walking;
        private VisualElement _crosshair;
        private VisualElement _overlay;
        private VisualElement _subtitle;
        private VisualElement _fade;
        private Label _objective;
        private Label _prompt;
        private Label _speaker;
        private Label _line;
        private Label _overlayTitle;
        private Label _overlayBody;

        private PlayState? _shownState;
        private string _shownObjective;
        private string _shownPrompt;
        private string _shownLine;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _walking = root.Q("walking");
            _crosshair = root.Q("crosshair");
            _overlay = root.Q("overlay");
            _subtitle = root.Q("subtitle");
            _fade = root.Q("fade");
            _objective = root.Q<Label>("objective");
            _prompt = root.Q<Label>("prompt");
            _speaker = root.Q<Label>("speaker");
            _line = root.Q<Label>("line");
            _overlayTitle = root.Q<Label>("overlay-title");
            _overlayBody = root.Q<Label>("overlay-body");
            localizer.LanguageChanged += RefreshAll;
        }

        private void Start() => RefreshAll();

        private void OnDisable() => localizer.LanguageChanged -= RefreshAll;

        private void LateUpdate()
        {
            // During the cleaning its own display listens for this key.
            if (play.State != PlayState.HandedOver && input.LanguagePressed)
            {
                localizer.Toggle();
            }

            _fade.style.opacity = play.Fade.Darkness;
            if (play.State != _shownState)
            {
                RefreshState();
            }

            if (play.ObjectiveKey != _shownObjective)
            {
                RefreshObjective();
            }

            if (play.PromptKey != _shownPrompt)
            {
                RefreshPrompt();
            }

            _crosshair.EnableInClassList(HiddenClass, !play.IsOnFoot);

            if (play.Dialogue.Current?.textKey != _shownLine)
            {
                RefreshLine();
            }
        }

        private void RefreshAll()
        {
            RefreshState();
            RefreshObjective();
            RefreshPrompt();
            RefreshLine();
        }

        private void RefreshState()
        {
            _shownState = play.State;
            _walking.EnableInClassList(HiddenClass, play.State != PlayState.Playing);
            bool isWaiting = play.State == PlayState.WaitingForClick;
            _overlay.EnableInClassList(HiddenClass, !isWaiting && play.State != PlayState.Paused);
            _overlayTitle.text = localizer.Get(isWaiting ? startTitleKey : "pause.title");
            _overlayBody.text = localizer.Get(isWaiting ? startBodyKey : "pause.body");
        }

        private void RefreshObjective()
        {
            _shownObjective = play.ObjectiveKey;
            Show(_objective, _shownObjective, "objective.format");
        }

        private void RefreshPrompt()
        {
            _shownPrompt = play.PromptKey;
            _crosshair.EnableInClassList(FocusClass, play.Focus != null);
            Show(_prompt, _shownPrompt, "use.format");
        }

        private void RefreshLine()
        {
            DialogueLine? line = play.Dialogue.Current;
            _shownLine = line?.textKey;
            _subtitle.EnableInClassList(HiddenClass, line == null);
            if (line is { } spoken)
            {
                _speaker.text = localizer.Get(spoken.speakerKey);
                _line.text = localizer.Get(spoken.textKey);
            }
        }

        private void Show(Label label, string key, string formatKey)
        {
            label.EnableInClassList(HiddenClass, key == null);
            label.text = key == null ? string.Empty : localizer.Format(formatKey, localizer.Get(key));
        }
    }
}

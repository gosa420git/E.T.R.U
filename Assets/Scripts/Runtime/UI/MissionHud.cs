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
        private const string DoneClass = "task--done";
        private const string DrivingClass = "subtitle--driving";

        /// <summary>The paper shows the task of now and the last ones that are done.</summary>
        private const int TaskRows = 3;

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
        private VisualElement _tasks;
        private Label _tasksTitle;
        private readonly VisualElement[] _taskRows = new VisualElement[TaskRows];
        private readonly Label[] _taskTexts = new Label[TaskRows];
        private readonly string[] _doneKeys = new string[TaskRows - 1];
        private string _currentTask;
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
            _tasks = root.Q("tasks");
            _tasksTitle = root.Q<Label>("tasks-title");
            BuildTaskRows(root.Q("task-list"));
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
            _subtitle.EnableInClassList(DrivingClass, !play.IsOnFoot);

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
            // The pause has its own menu (PauseMenu) above this display.
            _overlay.EnableInClassList(HiddenClass, !isWaiting);
            _overlayTitle.text = localizer.Get(play.IsBackFromJob ? "backFromJob.title" : startTitleKey);
            _overlayBody.text = localizer.Get(play.IsBackFromJob ? "backFromJob.body" : startBodyKey);
        }

        private void RefreshObjective()
        {
            // A task that is replaced by the next one counts as done, also when there was a moment without one.
            string next = play.ObjectiveKey;
            if (next != null && _currentTask != null && next != _currentTask && System.Array.IndexOf(_doneKeys, next) < 0)
            {
                for (int i = _doneKeys.Length - 1; i > 0; i--)
                {
                    _doneKeys[i] = _doneKeys[i - 1];
                }

                _doneKeys[0] = _currentTask;
            }

            _shownObjective = next;
            _currentTask = next ?? _currentTask;
            _tasks.EnableInClassList(HiddenClass, _shownObjective == null);
            _tasksTitle.text = localizer.Get("tasks.title");
            ShowTask(0, _shownObjective, isDone: false);
            for (int i = 0; i < _doneKeys.Length; i++)
            {
                ShowTask(i + 1, _doneKeys[i], isDone: true);
            }
        }

        private void ShowTask(int row, string key, bool isDone)
        {
            _taskRows[row].EnableInClassList(HiddenClass, key == null);
            _taskRows[row].EnableInClassList(DoneClass, isDone);
            _taskTexts[row].text = key == null ? string.Empty : localizer.Get(key);
        }

        private void BuildTaskRows(VisualElement list)
        {
            list.Clear();
            for (int i = 0; i < TaskRows; i++)
            {
                var row = new VisualElement { pickingMode = PickingMode.Ignore };
                row.AddToClassList("task");
                row.AddToClassList(HiddenClass);
                var box = new VisualElement { pickingMode = PickingMode.Ignore };
                box.AddToClassList("task-box");
                var text = new Label { pickingMode = PickingMode.Ignore };
                text.AddToClassList("task-text");
                row.Add(box);
                row.Add(text);
                list.Add(row);
                _taskRows[i] = row;
                _taskTexts[i] = text;
            }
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

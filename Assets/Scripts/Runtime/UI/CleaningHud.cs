using Etru.Cleaning;
using Etru.Localization;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>Shows the state of a cleaning session. It only reads the session and never changes it.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class CleaningHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";
        private const string ActiveClass = "squeeze--active";

        [SerializeField] private CleaningSession session;
        [SerializeField] private CleaningInput input;
        [SerializeField] private Localizer localizer;

        private Label _bladderLabel;
        private Label _cleanedLabel;
        private Label _penaltyLabel;
        private Label _squeezeLabel;
        private Label _hintLabel;
        private Label _title;
        private Label _body;
        private VisualElement _bladderFill;
        private VisualElement _cleanedFill;
        private VisualElement _overlay;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _bladderLabel = root.Q<Label>("bladder-label");
            _cleanedLabel = root.Q<Label>("cleaned-label");
            _penaltyLabel = root.Q<Label>("penalty-label");
            _squeezeLabel = root.Q<Label>("squeeze-label");
            _hintLabel = root.Q<Label>("hint-label");
            _title = root.Q<Label>("overlay-title");
            _body = root.Q<Label>("overlay-body");
            _bladderFill = root.Q("bladder-fill");
            _cleanedFill = root.Q("cleaned-fill");
            _overlay = root.Q("overlay");

            session.StateChanged += OnStateChanged;
            localizer.LanguageChanged += RefreshStaticText;
        }

        private void Start() => RefreshStaticText();

        private void OnDisable()
        {
            session.StateChanged -= OnStateChanged;
            localizer.LanguageChanged -= RefreshStaticText;
        }

        private void LateUpdate()
        {
            if (input.LanguagePressed)
            {
                localizer.Toggle();
            }

            Bladder bladder = session.Bladder;
            CleaningScore score = session.Score;
            float cleaned = session.CleanedFraction;

            _bladderFill.style.width = Length.Percent(bladder.Fill * 100f);
            _cleanedFill.style.width = Length.Percent(cleaned * 100f);
            _bladderLabel.text = localizer.Format("hud.bladder", Mathf.CeilToInt(bladder.CurrentMl));
            _cleanedLabel.text = localizer.Format("hud.cleaned", Mathf.FloorToInt(cleaned * 100f));
            _penaltyLabel.text = localizer.Format("hud.penalty", score.TilePenalty, score.RimPenalty);
            RefreshSqueeze(session.Squeeze);
        }

        private void RefreshSqueeze(SqueezeTracker squeeze)
        {
            _squeezeLabel.EnableInClassList(ActiveClass, squeeze.IsSqueezing);
            _squeezeLabel.text = squeeze.IsSqueezing
                ? localizer.Format("hud.squeeze.active", squeeze.HeldSeconds, Mathf.RoundToInt(squeeze.PullPixels))
                : localizer.Get("hud.squeeze.idle");
        }

        private void OnStateChanged(CleaningState state) => RefreshStaticText();

        private void RefreshStaticText()
        {
            _hintLabel.text = localizer.Get("hud.hint");
            _overlay.EnableInClassList(HiddenClass, session.State == CleaningState.Playing);

            switch (session.State)
            {
                case CleaningState.WaitingForClick:
                    _title.text = localizer.Get("start.title");
                    _body.text = localizer.Get("start.body");
                    break;
                case CleaningState.Paused:
                    _title.text = localizer.Get("pause.title");
                    _body.text = localizer.Get("pause.body");
                    break;
                case CleaningState.Finished:
                    CleaningScore score = session.Score;
                    _title.text = localizer.Format("finish.title", score.Total);
                    _body.text = localizer.Format(
                        "finish.body", score.Cleaned, score.TilePenalty, score.RimPenalty);
                    break;
            }
        }
    }
}

using Etru.Cleaning;
using Etru.Localization;
using Etru.Tutorial;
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
        private const string LowTimeClass = "time--low";
        private const int LowTimeSeconds = 15;

        [SerializeField] private CleaningSession session;
        [SerializeField] private CleaningInput input;
        [SerializeField] private Localizer localizer;

        private Label _bladderLabel;
        private Label _cleanedLabel;
        private Label _tilesPenalty;
        private Label _rimPenalty;
        private Label _seatPenalty;
        private int _shownPenalties = -1;
        private Label _squeezeLabel;
        private Label _hintLabel;
        private Label _title;
        private Label _body;
        private VisualElement _bladderFill;
        private VisualElement _cleanedFill;
        private VisualElement _overlay;
        private Label _timeLabel;
        private Label _promptLabel;
        private Label _pressureLabel;
        private StartHoldView _startHold;
        private int _shownSeconds;
        private string _shownPrompt;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _bladderLabel = root.Q<Label>("bladder-label");
            _cleanedLabel = root.Q<Label>("cleaned-label");
            _tilesPenalty = root.Q<Label>("penalty-tiles");
            _rimPenalty = root.Q<Label>("penalty-rim");
            _seatPenalty = root.Q<Label>("penalty-seat");
            _squeezeLabel = root.Q<Label>("squeeze-label");
            _hintLabel = root.Q<Label>("hint-label");
            _title = root.Q<Label>("overlay-title");
            _body = root.Q<Label>("overlay-body");
            _bladderFill = root.Q("bladder-fill");
            _cleanedFill = root.Q("cleaned-fill");
            _overlay = root.Q("overlay");
            _timeLabel = root.Q<Label>("time-label");
            _promptLabel = root.Q<Label>("prompt-label");
            _pressureLabel = root.Q<Label>("pressure-label");
            _startHold = new StartHoldView(root);

            session.StateChanged += OnStateChanged;
            localizer.LanguageChanged += RefreshStaticText;
        }

        private void Start()
        {
            _timeLabel.EnableInClassList(HiddenClass, !session.Countdown.HasLimit);
            RefreshStaticText();
        }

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
            RefreshPenalties(score);
            RefreshSqueeze(session.Squeeze);
            RefreshTime(session.Countdown);
            RefreshPrompt();
            _pressureLabel.EnableInClassList(
                HiddenClass, session.State != CleaningState.Playing || !session.IsPressureLow);
            _startHold.Refresh(
                session.State == CleaningState.Playing && session.Flow.Phase == StreamPhase.Starting,
                session.Flow.Start);
        }

        private void RefreshTime(Countdown countdown)
        {
            int seconds = Mathf.CeilToInt(countdown.RemainingSeconds);
            if (seconds == _shownSeconds)
            {
                return;
            }

            _shownSeconds = seconds;
            _timeLabel.text = $"{seconds / 60}:{seconds % 60:00}";
            _timeLabel.EnableInClassList(LowTimeClass, seconds <= LowTimeSeconds);
        }

        /// <summary>Tells the player what to do right now.</summary>
        private void RefreshPrompt()
        {
            string key = session.State == CleaningState.Playing ? PromptKey(session.Flow) : null;
            if (key == _shownPrompt)
            {
                return;
            }

            _shownPrompt = key;
            _promptLabel.EnableInClassList(HiddenClass, key == null);
            _promptLabel.text = key == null ? string.Empty : localizer.Get(key);
        }

        private string PromptKey(StreamFlow flow) => flow.Phase switch
        {
            StreamPhase.Off => "prompt.start",
            StreamPhase.Starting => "prompt.circle",
            _ when session.IsClean => "prompt.clean",
            _ when session.IsSprayingClosedLid => "prompt.lid",
            StreamPhase.Closing => "prompt.closing",
            _ when flow.IsBursting => "prompt.burst",
            _ => null
        };

        /// <summary>Points lost on the tiles, the rim and the seat. Numbers only, the icons say which is which.</summary>
        private void RefreshPenalties(CleaningScore score)
        {
            int total = score.TilePenalty + score.RimPenalty + score.CoverPenalty;
            if (total == _shownPenalties)
            {
                return;
            }

            _shownPenalties = total;
            _tilesPenalty.text = $"-{score.TilePenalty}";
            _rimPenalty.text = $"-{score.RimPenalty}";
            _seatPenalty.text = $"-{score.CoverPenalty}";
            if (total > 0)
            {
                Tips.Raise(Tips.Penalties);
            }
        }

        private void RefreshSqueeze(SqueezeTracker squeeze)
        {
            // Squeezing is learnt with the burrito, so it stays hidden until its tip has been shown.
            bool isKnown = Tips.HasSeen(Tips.Squeeze);
            _squeezeLabel.EnableInClassList(HiddenClass, !isKnown);
            if (!isKnown)
            {
                return;
            }

            _squeezeLabel.EnableInClassList(ActiveClass, squeeze.IsSqueezing);
            _squeezeLabel.text = squeeze.IsSqueezing
                ? localizer.Format("hud.squeeze.active", squeeze.HeldSeconds, Mathf.RoundToInt(squeeze.PullPixels))
                : localizer.Get("hud.squeeze.idle");
        }

        private void OnStateChanged(CleaningState state)
        {
            if (state == CleaningState.Playing)
            {
                Tips.Raise(Tips.Clean);
                if (session.Countdown.HasLimit)
                {
                    Tips.Raise(Tips.Time);
                }
            }

            RefreshStaticText();
        }

        private void RefreshStaticText()
        {
            _shownPrompt = null;
            _promptLabel.AddToClassList(HiddenClass);
            _hintLabel.text = localizer.Get("hud.hint");
            _pressureLabel.text = localizer.Get("hud.pressure.low");
            // The pause has its own menu (PauseMenu) above this display.
            _overlay.EnableInClassList(HiddenClass,
                session.State is CleaningState.Playing or CleaningState.Paused);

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
                    _body.text = localizer.Get(FinishKey(session.FinishReason)) + "\n\n" + localizer.Format(
                        "finish.body", score.Cleaned, score.TilePenalty, score.RimPenalty, score.CoverPenalty);
                    break;
            }
        }

        private static string FinishKey(FinishReason reason) => reason switch
        {
            FinishReason.OutOfTime => "finish.time",
            FinishReason.BladderEmpty => "finish.empty",
            FinishReason.Ejected => "finish.ejected",
            _ => "finish.clean"
        };
    }
}

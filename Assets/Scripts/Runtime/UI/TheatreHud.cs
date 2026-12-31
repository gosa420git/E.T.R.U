using Etru.Cleaning;
using Etru.Localization;
using Etru.Mission;
using Etru.Theatre;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// The noise of the theatre while Gordan cleans: what the hall is doing, its wave and loudness, his own sound
    /// on the same meter, the squeeze, the warnings and the "Psssst!" of the audience.
    /// Texts are rebuilt only when what they show has changed.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class TheatreHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";
        private const string HeardClass = "meter-you--heard";
        private const string SlippingClass = "squeeze--slipping";
        private const string LastWarningClass = "warnings--last";

        [SerializeField] private TheatreNoise noise;
        [SerializeField] private TheatreSettings settings;
        [SerializeField] private BargeIn usher;
        [SerializeField] private Localizer localizer;
        [Tooltip("The noise panel that stands in the room right of the toilet, drawn into a texture.")]
        [SerializeField] private UIDocument noisePanel;
        [Tooltip("Decibels at the right end of the meter and at the top of the wave.")]
        [SerializeField, Min(10f)] private float scaleDecibels = 50f;
        [Tooltip("Seconds that a \"Psssst!\" stays on the screen.")]
        [SerializeField, Min(0.2f)] private float psstSeconds = 1.8f;
        [Tooltip("Number of different \"Psssst!\" lines in the texts (theatre.psst.1, .2, ...).")]
        [SerializeField, Min(1)] private int psstLines = 3;

        private VisualElement _screen;
        private VisualElement _psst;
        private Label _psstSpeaker;
        private Label _psstLine;
        private Label _psstPoints;
        private Label _hall;
        private Label _next;
        private Label _warnings;
        private VisualElement[] _bars;
        private VisualElement _hallFill;
        private VisualElement _youMark;
        private Label _hallDb;
        private Label _youDb;
        private Label _heard;
        private VisualElement _squeeze;
        private Label _squeezeText;
        private VisualElement _squeezeFill;
        private Label _keys;

        private bool? _shown;
        private HallSound? _shownSound;
        private bool? _shownNext;
        private int _shownHallDb = -1;
        private int _shownYouDb = -1;
        private bool? _shownHeard;
        private int _shownWarnings = -1;
        private bool? _shownPsst;
        private int _shownSqueeze = -1;
        private bool? _shownSlipping;

        /// <summary>
        /// "Psssst!" stays on the screen; the noise panel is its own document, ready only once every document has
        /// been switched on.
        /// </summary>
        private void Start()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _screen = root.Q("theatre");
            _psst = root.Q("psst");
            _psstSpeaker = root.Q<Label>("psst-speaker");
            _psstLine = root.Q<Label>("psst-line");
            _psstPoints = root.Q<Label>("psst-points");
            root = noisePanel.rootVisualElement;
            _hall = root.Q<Label>("hall");
            _next = root.Q<Label>("next");
            _warnings = root.Q<Label>("warnings");
            _hallFill = root.Q("hall-fill");
            _youMark = root.Q("you-mark");
            _hallDb = root.Q<Label>("hall-db");
            _youDb = root.Q<Label>("you-db");
            _heard = root.Q<Label>("heard");
            _squeeze = root.Q("squeeze");
            _squeezeText = root.Q<Label>("squeeze-text");
            _squeezeFill = root.Q("squeeze-fill");
            _keys = root.Q<Label>("keys");
            BuildWave(root.Q("wave"));
            localizer.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDisable() => localizer.LanguageChanged -= Refresh;

        /// <summary>One bar per sample of the hall noise. Made once, so a frame only sets heights.</summary>
        private void BuildWave(VisualElement wave)
        {
            wave.Clear();
            _bars = new VisualElement[noise.History.Length];
            for (int i = 0; i < _bars.Length; i++)
            {
                _bars[i] = new VisualElement { pickingMode = PickingMode.Ignore };
                _bars[i].AddToClassList("wave-bar");
                wave.Add(_bars[i]);
            }
        }

        private void LateUpdate()
        {
            if (_bars == null)
            {
                return;
            }

            bool isShown = noise.IsAtToilet && !usher.IsShowing;
            if (isShown != _shown)
            {
                _shown = isShown;
                _screen.EnableInClassList(HiddenClass, !isShown);
            }

            if (!isShown)
            {
                return;
            }

            ShowHall();
            ShowGordan();
            ShowWarnings();
            ShowSqueeze();
        }

        private void ShowHall()
        {
            HallNoise hall = noise.Hall;
            if (hall.Sound != _shownSound)
            {
                _shownSound = hall.Sound;
                _hall.text = localizer.Format("theatre.hall", SoundName(hall.Sound));
                _shownNext = null;
            }

            if (hall.IsNextAnnounced != _shownNext)
            {
                _shownNext = hall.IsNextAnnounced;
                _next.text = hall.IsNextAnnounced ? localizer.Format("theatre.next", SoundName(hall.NextSound)) : string.Empty;
            }

            int db = Mathf.RoundToInt(hall.Decibels);
            if (db != _shownHallDb)
            {
                _shownHallDb = db;
                _hallDb.text = localizer.Format("theatre.hallDb", db);
            }

            _hallFill.style.width = Length.Percent(Share(hall.Decibels));
            float[] history = noise.History;
            for (int i = 0; i < _bars.Length; i++)
            {
                float sample = history[(noise.HistoryStart + i) % history.Length];
                _bars[i].style.height = Length.Percent(Mathf.Max(2f, Share(sample)));
            }
        }

        private void ShowGordan()
        {
            float decibels = noise.GordanDecibels;
            int db = Mathf.RoundToInt(decibels);
            if (db != _shownYouDb)
            {
                _shownYouDb = db;
                _youDb.text = localizer.Format("theatre.youDb", db);
            }

            _youMark.style.left = Length.Percent(Share(decibels));
            bool heard = noise.Audience.CanHear;
            if (heard != _shownHeard)
            {
                _shownHeard = heard;
                _heard.EnableInClassList(HiddenClass, !heard);
                _youMark.EnableInClassList(HeardClass, heard);
            }
        }

        private void ShowWarnings()
        {
            Audience audience = noise.Audience;
            if (audience.Warnings != _shownWarnings)
            {
                _shownWarnings = audience.Warnings;
                _warnings.text = localizer.Format("theatre.warnings", audience.Warnings, settings.Hearing.warnings);
                _warnings.EnableInClassList(LastWarningClass, audience.WarningsLeft == 0);
                int line = (audience.Warnings - 1 + psstLines) % psstLines + 1;
                _psstSpeaker.text = localizer.Get("speaker.audience");
                _psstLine.text = localizer.Get("theatre.psst." + line);
                _psstPoints.text = localizer.Format("theatre.warningPenalty", noise.PointsPerWarning);
            }

            bool psst = noise.SecondsSinceWarning < psstSeconds;
            if (psst != _shownPsst)
            {
                _shownPsst = psst;
                _psst.EnableInClassList(HiddenClass, !psst);
            }
        }

        private void ShowSqueeze()
        {
            Gas gas = noise.Gas;
            bool isHolding = gas.IsHolding;
            // Tenths of a second, so the text changes ten times a second at most.
            int tenths = isHolding ? Mathf.FloorToInt(gas.HeldSeconds * 10f) : -1;
            if (tenths != _shownSqueeze)
            {
                _shownSqueeze = tenths;
                _squeeze.EnableInClassList(HiddenClass, !isHolding);
                if (isHolding)
                {
                    _squeezeText.text = localizer.Format("theatre.squeeze",
                        tenths / 10f, settings.Gas.maxHoldSeconds, Mathf.RoundToInt(gas.HeldDecibels));
                    _squeezeFill.style.width = Length.Percent(Mathf.Clamp01(gas.HeldSeconds / settings.Gas.maxHoldSeconds) * 100f);
                }
            }

            if (gas.IsSlipping != _shownSlipping)
            {
                _shownSlipping = gas.IsSlipping;
                _squeeze.EnableInClassList(SlippingClass, gas.IsSlipping);
            }
        }

        private float Share(float decibels) => Mathf.Clamp01(decibels / scaleDecibels) * 100f;

        private string SoundName(HallSound sound) => localizer.Get("hall.sound." + sound.ToString().ToLowerInvariant());

        private void Refresh()
        {
            _shownSound = null;
            _shownNext = null;
            _shownHallDb = -1;
            _shownYouDb = -1;
            _shownWarnings = -1;
            _shownSqueeze = -1;
            _keys.text = localizer.Get("theatre.keys");
            _heard.text = localizer.Get("theatre.heard");
        }
    }
}

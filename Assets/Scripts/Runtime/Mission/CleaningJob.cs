using System;
using Etru.Cleaning;
using Etru.Core;
using Etru.Mission.Report;
using Etru.Tutorial;
using Etru.Walking;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Etru.Mission
{
    /// <summary>
    /// One toilet job inside a scene on foot: stepping up to the toilet, the cleaning, and the inspector's paper with
    /// the pay, which Gordan signs with the mouse (or throws in the bin to clean again). After the signature he walks
    /// out of the toilet and the place on his own; the door out ends the job. The mission of the scene decides when
    /// it starts and where Gordan goes after it.
    /// </summary>
    public sealed class CleaningJob : MonoBehaviour
    {
        private enum Stage
        {
            Waiting,
            SteppingUp,
            Cleaning,
            Report,
            WalkingOut,
            Leaving,
            Card,
            Done
        }

        [Header("Settings")]
        [SerializeField] private MissionSettings missionSettings;
        [SerializeField] private ReportSettings reportSettings;
        [SerializeField] private BladderSettings bladderSettings;
        [Tooltip("Gordan gets money for this job. Cleaning up after the boss pays nothing.")]
        [SerializeField] private bool isPaid = true;
        [Tooltip("He cleans with what he brought from the last scene (Journey), not with a full bladder.")]
        [SerializeField] private bool usesCarriedBladder;
        [Tooltip("A card closes the job after the door out. Only the theatre has one: the end of the prologue.")]
        [SerializeField] private bool endsWithCard;
        [Tooltip("Tips of the prologue that are shown when this cleaning begins.")]
        [SerializeField] private string[] cleaningTips = Array.Empty<string>();

        [Header("Texts")]
        [Tooltip("Localization key of the place written on the inspector's paper.")]
        [SerializeField] private string placeKey;
        [Tooltip("Localization keys of the card after the door out, if the job ends with one.")]
        [SerializeField] private string cardTitleKey;
        [SerializeField] private string cardBodyKey;

        [Header("Walking")]
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private CleaningInput input;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private Walker walker;
        [SerializeField] private Interactable toilet;
        [Tooltip("The door he came in through. After the signature it takes him out.")]
        [SerializeField] private Interactable exit;

        [Header("Cleaning (inactive until he stands at the toilet)")]
        [SerializeField] private GameObject cleaningRoot;
        [SerializeField] private GameObject cleaningHud;
        [SerializeField] private CleaningSession session;
        [SerializeField] private Transform cleaningPlace;
        [SerializeField] private Camera cleaningView;

        private Stage _stage;
        private StepUp _stepUp;
        private float _reportSeconds;

        /// <summary>The inspector has filled in his paper.</summary>
        public event Action<InspectionReport> ReportReady;

        /// <summary>The player has signed the paper.</summary>
        public event Action ReportClosed;

        /// <summary>The mission makes it available when Gordan may start.</summary>
        public Interactable Toilet => toilet;

        public CleaningSession Session => session;

        public string PlaceKey => placeKey;
        public string CardTitleKey => cardTitleKey;
        public string CardBodyKey => cardBodyKey;

        /// <summary>How long a signature has to be before the paper counts as signed.</summary>
        public float SignaturePixels => missionSettings.SignaturePixels;

        /// <summary>The paper may be signed now: it has been on the screen long enough to be read.</summary>
        public bool CanSign => _stage == Stage.Report && _reportSeconds >= missionSettings.ReportMinSeconds;

        /// <summary>The closing card of the job is on the screen.</summary>
        public bool IsEndCardShown => endsWithCard && _stage is Stage.Card or Stage.Done;

        /// <summary>He went out through the door (and clicked the card away). The mission moves on.</summary>
        public bool IsDone => _stage == Stage.Done;

        /// <summary>The scene was restarted during this job, so it begins at the toilet again.</summary>
        public bool WasRestartedAtToilet => RestartPoint.IsAtToilet(gameObject.scene.name);

        private void OnEnable()
        {
            session.StateChanged += OnCleaningStateChanged;
            play.Used += OnUsed;
        }

        private void OnDisable()
        {
            session.StateChanged -= OnCleaningStateChanged;
            play.Used -= OnUsed;
        }

        /// <summary>
        /// He used the toilet: he glides in front of it and the cleaning begins. With a bladder that is far from
        /// full he is asked first, because the stream may not last; the pub is the place to fill up.
        /// </summary>
        public void WalkUp()
        {
            if (_stage != Stage.Waiting)
            {
                return;
            }

            bool isLow = usesCarriedBladder
                && Journey.BladderMl < bladderSettings.CapacityMl * missionSettings.LowBladderFill;
            if (isLow && ModalScreen.Current != null)
            {
                ModalScreen.Current.Ask("lowBladder.title", "lowBladder.body", "lowBladder.yes", "lowBladder.no",
                    yes =>
                    {
                        if (yes)
                        {
                            StepUp();
                        }
                    });
                return;
            }

            StepUp();
        }

        /// <summary>Skips the walk after a restart.</summary>
        public void StartAtToilet()
        {
            play.HandOver();
            BeginCleaning();
        }

        /// <summary>The signature is done: he takes the paper and walks out on his own.</summary>
        public void Sign()
        {
            if (!CanSign)
            {
                return;
            }

            ReportClosed?.Invoke();
            toilet.IsAvailable = false;
            session.enabled = false;
            cleaningView.enabled = false;
            if (cleaningView.TryGetComponent(out AudioListener listener))
            {
                listener.enabled = false;
            }

            // The body of the walker only follows a new position while it is switched off.
            walker.StandAt(cleaningPlace.position, cleaningPlace.eulerAngles.y);
            walker.gameObject.SetActive(true);
            exit.IsAvailable = true;
            play.TakeBack();
            play.ObjectiveKey = "objective.goOut";
            _stage = Stage.WalkingOut;
        }

        /// <summary>The paper goes in the bin: the same as R, the job again from the toilet.</summary>
        public void Reject()
        {
            if (_stage == Stage.Report)
            {
                SceneManager.LoadScene(gameObject.scene.buildIndex);
            }
        }

        /// <summary>Call it once per frame, after <see cref="FirstPersonPlay.Tick"/> has let the mission go on.</summary>
        public void Tick(float deltaTime)
        {
            switch (_stage)
            {
                case Stage.SteppingUp when _stepUp.Tick(deltaTime):
                    BeginCleaning();
                    break;
                case Stage.Report:
                    _reportSeconds += deltaTime;
                    break;
                case Stage.Leaving when play.Fade.IsDark:
                    _stage = endsWithCard ? Stage.Card : Stage.Done;
                    break;
                case Stage.Card when input.ClickPressed:
                    // The click gives us the mouse again, so the next scene does not have to ask for one more.
                    pointerLock.Request();
                    _stage = Stage.Done;
                    break;
            }
        }

        private void StepUp()
        {
            play.HandOver();
            _stepUp = walker.StepUpTo(cleaningPlace, cleaningView);
            _stage = Stage.SteppingUp;
        }

        private void BeginCleaning()
        {
            RestartPoint.ReachToilet(gameObject.scene.name);
            walker.gameObject.SetActive(false);
            if (usesCarriedBladder)
            {
                session.StartWith(Journey.BladderMl);
            }

            cleaningRoot.SetActive(true);
            foreach (string tip in cleaningTips)
            {
                Tips.Raise(tip);
            }

            _stage = Stage.Cleaning;
        }

        private void OnUsed(Interactable thing)
        {
            if (thing == exit && _stage == Stage.WalkingOut)
            {
                exit.IsAvailable = false;
                play.CanWalk = false;
                play.Fade.GoDark();
                _stage = Stage.Leaving;
            }
        }

        private void OnCleaningStateChanged(CleaningState state)
        {
            if (state != CleaningState.Finished)
            {
                return;
            }

            cleaningHud.SetActive(false);
            _stage = Stage.Report;
            _reportSeconds = 0f;
            InspectionReport report = InspectionReport.Create(
                session.Score, session.FinishReason, reportSettings.Rules, isPaid ? reportSettings.Wages : default);
            Journey.Payday(report.Pay + report.BeerBonus);
            Journey.BladderMl = session.Bladder.CurrentMl;
            ReportReady?.Invoke(report);
        }
    }
}

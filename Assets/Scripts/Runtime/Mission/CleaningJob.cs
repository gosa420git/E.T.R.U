using System;
using Etru.Cleaning;
using Etru.Core;
using Etru.Mission.Report;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// One toilet job inside a scene on foot: stepping up to the toilet, the cleaning, the inspector's paper
    /// with the pay, and the card after it. The mission of the scene decides when it starts and where Gordan goes after it.
    /// </summary>
    public sealed class CleaningJob : MonoBehaviour
    {
        private enum Stage
        {
            Waiting,
            SteppingUp,
            Cleaning,
            Report,
            Ending,
            Card,
            Done
        }

        [Header("Settings")]
        [SerializeField] private MissionSettings missionSettings;
        [SerializeField] private ReportSettings reportSettings;
        [Tooltip("Gordan gets money for this job. Cleaning up after the boss pays nothing.")]
        [SerializeField] private bool isPaid = true;
        [Tooltip("He cleans with what he brought from the last scene (Journey), not with a full bladder.")]
        [SerializeField] private bool usesCarriedBladder;

        [Header("Texts")]
        [Tooltip("Localization key of the place written on the inspector's paper.")]
        [SerializeField] private string placeKey;
        [Tooltip("Localization keys of the card after the paper.")]
        [SerializeField] private string cardTitleKey;
        [SerializeField] private string cardBodyKey;

        [Header("Walking")]
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private CleaningInput input;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private Walker walker;
        [SerializeField] private Interactable toilet;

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

        /// <summary>The player has read the paper.</summary>
        public event Action ReportClosed;

        /// <summary>The mission makes it available when Gordan may start.</summary>
        public Interactable Toilet => toilet;

        public CleaningSession Session => session;

        public string PlaceKey => placeKey;
        public string CardTitleKey => cardTitleKey;
        public string CardBodyKey => cardBodyKey;

        /// <summary>The closing card of the job is on the screen.</summary>
        public bool IsEndCardShown => _stage is Stage.Card or Stage.Done;

        /// <summary>The player has clicked the card away. The mission moves on.</summary>
        public bool IsDone => _stage == Stage.Done;

        /// <summary>The scene was restarted during this job, so it begins at the toilet again.</summary>
        public bool WasRestartedAtToilet => RestartPoint.IsAtToilet(gameObject.scene.name);

        private void OnEnable() => session.StateChanged += OnCleaningStateChanged;

        private void OnDisable() => session.StateChanged -= OnCleaningStateChanged;

        /// <summary>He used the toilet: he glides in front of it and the cleaning begins.</summary>
        public void WalkUp()
        {
            if (_stage != Stage.Waiting)
            {
                return;
            }

            play.HandOver();
            _stepUp = walker.StepUpTo(cleaningPlace, cleaningView);
            _stage = Stage.SteppingUp;
        }

        /// <summary>Skips the walk after a restart.</summary>
        public void StartAtToilet()
        {
            play.HandOver();
            BeginCleaning();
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
                    UpdateReport(deltaTime);
                    break;
                case Stage.Ending when play.Fade.IsDark:
                    _stage = Stage.Card;
                    break;
                case Stage.Card when input.ClickPressed:
                    // The click gives us the mouse again, so the next scene does not have to ask for one more.
                    pointerLock.Request();
                    _stage = Stage.Done;
                    break;
            }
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
            _stage = Stage.Cleaning;
        }

        private void OnCleaningStateChanged(CleaningState state)
        {
            if (state != CleaningState.Finished)
            {
                return;
            }

            cleaningHud.SetActive(false);
            _stage = Stage.Report;
            InspectionReport report = InspectionReport.Create(
                session.Score, session.FinishReason, reportSettings.Rules, isPaid ? reportSettings.Wages : default);
            Journey.Payday(report.Pay);
            Journey.BladderMl = session.Bladder.CurrentMl;
            ReportReady?.Invoke(report);
        }

        private void UpdateReport(float deltaTime)
        {
            _reportSeconds += deltaTime;
            if (_reportSeconds >= missionSettings.ReportMinSeconds && input.ClickPressed)
            {
                ReportClosed?.Invoke();
                play.Fade.GoDark();
                _stage = Stage.Ending;
            }
        }
    }
}

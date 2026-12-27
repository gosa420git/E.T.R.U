using System;
using Etru.Cleaning;
using Etru.Core;
using Etru.Dialogues;
using Etru.Mission.Report;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>The first job: find the toilet, clean it and get the inspector's paper.</summary>
    public sealed class PostOfficeMission : MonoBehaviour
    {
        private enum Stage
        {
            Walking,
            SteppingUp,
            Cleaning,
            Report,
            Ending,
            Card,
            Leaving
        }

        [Header("Settings")]
        [SerializeField] private MissionSettings missionSettings;
        [SerializeField] private ReportSettings reportSettings;

        [Header("Walking")]
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private CleaningInput input;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private Walker walker;
        [SerializeField] private Interactable clerk;
        [SerializeField] private Interactable toiletDoor;
        [SerializeField] private SwingDoor toiletDoorHinge;
        [SerializeField] private Interactable toilet;
        [SerializeField] private DialogueScript arrival;
        [SerializeField] private DialogueScript clerkTalk;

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

        /// <summary>The closing card of the mission is on the screen.</summary>
        public bool IsEndCardShown => _stage is Stage.Card or Stage.Leaving;

        private void OnEnable()
        {
            play.Used += OnUsed;
            session.StateChanged += OnCleaningStateChanged;
        }

        private void OnDisable()
        {
            play.Used -= OnUsed;
            session.StateChanged -= OnCleaningStateChanged;
        }

        private void Start()
        {
            if (PostOfficeStart.Current == PostOfficeStart.Place.Toilet)
            {
                play.HandOver();
                BeginCleaning();
                return;
            }

            play.Dialogue.Play(arrival.Lines);
            play.ObjectiveKey = "objective.toilet";
        }

        private void Update()
        {
            if (!play.Tick(Time.deltaTime))
            {
                return;
            }

            switch (_stage)
            {
                case Stage.SteppingUp when _stepUp.Tick(Time.deltaTime):
                    BeginCleaning();
                    break;
                case Stage.Report:
                    UpdateReport(Time.deltaTime);
                    break;
                case Stage.Ending when play.Fade.IsDark:
                    _stage = Stage.Card;
                    break;
                case Stage.Card when input.ClickPressed:
                    // The click gives us the mouse again, so the office does not have to ask for one more.
                    pointerLock.Request();
                    _stage = Stage.Leaving;
                    break;
                case Stage.Leaving:
                    GameScenes.Continue(GameScenes.Office, pointerLock);
                    break;
            }
        }

        private void OnUsed(Interactable thing)
        {
            if (thing == clerk)
            {
                play.Dialogue.Play(clerkTalk.Lines);
            }
            else if (thing == toiletDoor)
            {
                toiletDoorHinge.Open();
                toiletDoor.IsAvailable = false;
                toilet.IsAvailable = true;
            }
            else if (thing == toilet)
            {
                toiletDoorHinge.Close();
                play.HandOver();
                _stepUp = walker.StepUpTo(cleaningPlace, cleaningView);
                _stage = Stage.SteppingUp;
            }
        }

        private void BeginCleaning()
        {
            PostOfficeStart.Current = PostOfficeStart.Place.Toilet;
            walker.gameObject.SetActive(false);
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
            ReportReady?.Invoke(InspectionReport.Create(session.Score, session.FinishReason, reportSettings.Rules));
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

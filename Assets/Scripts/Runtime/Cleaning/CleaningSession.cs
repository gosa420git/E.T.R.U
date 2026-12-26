using System;
using Etru.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Etru.Cleaning
{
    /// <summary>
    /// Runs one cleaning job from the first click to the score. It is the only part that reads
    /// the input, and it drives the other parts in a fixed order.
    /// </summary>
    public sealed class CleaningSession : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private BladderSettings bladderSettings;
        [SerializeField] private FlowSettings flowSettings;
        [SerializeField] private CleaningRules rules;

        [Header("Parts")]
        [SerializeField] private CleaningInput input;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private StreamAim aim;
        [SerializeField] private PlayerApproach approach;
        [SerializeField] private StreamEmitter emitter;
        [SerializeField] private StainGroup stains;
        [SerializeField] private SplatPainter splats;
        [SerializeField] private DripPainter drips;

        private readonly MissTracker _misses = new();
        private bool _waitForSprayRelease;

        public event Action<CleaningState> StateChanged;

        public CleaningState State { get; private set; } = CleaningState.WaitingForClick;
        public FinishReason FinishReason { get; private set; }
        public Bladder Bladder { get; private set; }
        public StreamFlow Flow { get; private set; }
        public Countdown Countdown { get; private set; }
        public SqueezeTracker Squeeze { get; } = new();

        /// <summary>All dirt is gone. The job still lasts until the stream has stopped.</summary>
        public bool IsClean { get; private set; }
        public float CleanedFraction => stains.CleanedFraction;

        public CleaningScore Score =>
            new(rules.Score, stains.CleanedFraction, _misses.TilesMl, _misses.RimMl);

        private void Awake()
        {
            Bladder = new Bladder(bladderSettings.CapacityMl, bladderSettings.StartMl);
            Flow = new StreamFlow(flowSettings.Flow, flowSettings.Start, new System.Random());
            Countdown = new Countdown(rules.TimeLimitSeconds);
        }

        private void OnEnable() => pointerLock.Lost += Pause;

        private void OnDisable() => pointerLock.Lost -= Pause;

        private void Update()
        {
            if (input.RestartPressed)
            {
                SceneManager.LoadScene(gameObject.scene.buildIndex);
                return;
            }

            switch (State)
            {
                case CleaningState.WaitingForClick:
                case CleaningState.Paused:
                    UpdateWaiting();
                    break;
                case CleaningState.Playing:
                    UpdatePlaying(Time.deltaTime);
                    break;
            }
        }

        /// <summary>
        /// A browser can refuse the lock for about a second after Esc, so play only starts
        /// once the mouse is really ours. Until then every click asks again.
        /// </summary>
        private void UpdateWaiting()
        {
            if (pointerLock.IsLocked)
            {
                // The click that started the game must not also start the stream,
                // but after a pause it may keep a running stream going.
                _waitForSprayRelease = !Flow.IsRunning;
                SetState(CleaningState.Playing);
            }
            else if (input.ClickPressed || (State == CleaningState.Paused && input.PausePressed))
            {
                pointerLock.Request();
            }
        }

        private void UpdatePlaying(float deltaTime)
        {
            if (input.PausePressed)
            {
                Pause();
                return;
            }

            Countdown.Tick(deltaTime);
            UpdateStream(deltaTime);

            if (!IsClean && stains.CleanedFraction >= rules.DoneAtCleaned)
            {
                IsClean = true;
                stains.ClearRemains();
            }

            CheckFinish();
        }

        private void UpdateStream(float deltaTime)
        {
            _waitForSprayRelease &= input.SprayHeld;

            Vector2 mouseDelta = input.LookDelta;
            Squeeze.Tick(input.SqueezeHeld, mouseDelta.y, deltaTime);

            bool wantsStream = input.SprayHeld && !Squeeze.IsSqueezing && !_waitForSprayRelease;
            Flow.Tick(wantsStream, Bladder.CurrentMl, mouseDelta, deltaTime);
            MovePlayer(mouseDelta, deltaTime);

            if (Flow.IsRunning)
            {
                Spray(deltaTime);
            }
            else
            {
                emitter.Stop();
            }
        }

        /// <summary>The mouse aims, except when it follows the circle or walks Gordan up to the toilet.</summary>
        private void MovePlayer(Vector2 mouseDelta, float deltaTime)
        {
            switch (Flow.Phase)
            {
                case StreamPhase.Starting:
                    aim.Tick(Vector2.zero, Flow.Kick);
                    approach.StepBack(deltaTime);
                    break;
                case StreamPhase.Closing:
                    aim.Tick(new Vector2(mouseDelta.x, 0f), Flow.Kick);
                    approach.StepUp(mouseDelta.y);
                    break;
                default:
                    aim.Tick(Squeeze.IsSqueezing ? Vector2.zero : mouseDelta, Flow.Kick);
                    approach.StepBack(deltaTime);
                    break;
            }
        }

        private void Spray(float deltaTime)
        {
            float pressure = bladderSettings.PressureAt(Bladder.Fill) * Flow.Power;
            float ml = Bladder.Drain(bladderSettings.FlowMlPerSecond * pressure * deltaTime);
            if (!emitter.Fire(pressure, ml, out StreamHit hit))
            {
                return;
            }

            stains.Clean(hit.Point, hit.Ml);
            _misses.Add(hit.Kind, hit.Ml);
            if (hit.Kind != SurfaceKind.Bowl)
            {
                splats.Paint(hit.Point, hit.Normal, hit.Ml);
            }

            if (hit.Kind == SurfaceKind.Rim)
            {
                drips.Add(hit.Point, hit.Normal, hit.Ml);
            }
        }

        private void CheckFinish()
        {
            if (Countdown.IsOver)
            {
                Finish(IsClean ? FinishReason.Clean : FinishReason.OutOfTime);
            }
            else if (Flow.Phase != StreamPhase.Off)
            {
                // The last drops still count.
            }
            else if (IsClean)
            {
                Finish(FinishReason.Clean);
            }
            else if (!Flow.HasEnough(Bladder.CurrentMl))
            {
                Finish(FinishReason.BladderEmpty);
            }
        }

        private void Pause()
        {
            if (State == CleaningState.Playing)
            {
                StopPlaying(CleaningState.Paused);
            }
        }

        private void Finish(FinishReason reason)
        {
            FinishReason = reason;
            StopPlaying(CleaningState.Finished);
        }

        /// <summary>The flow keeps its state, so pausing is not a way to stop the stream.</summary>
        private void StopPlaying(CleaningState next)
        {
            emitter.Stop();
            Squeeze.Reset();
            pointerLock.Release();
            SetState(next);
        }

        private void SetState(CleaningState next)
        {
            State = next;
            StateChanged?.Invoke(next);
        }
    }
}

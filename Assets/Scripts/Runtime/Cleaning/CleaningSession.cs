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
    public sealed class CleaningSession : MonoBehaviour, IPauseSource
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
        [SerializeField] private ToiletCovers covers;
        [SerializeField] private BowlWater water;

        private readonly MissTracker _misses = new();
        private bool _waitForSprayRelease;
        private float? _startMl;
        private bool _hasTimeRunOut;

        public event Action<CleaningState> StateChanged;

        /// <summary>The time limit has just run out. In a job that goes on after it, the job is late from now on.</summary>
        public event Action TimeRanOut;

        public CleaningState State { get; private set; } = CleaningState.WaitingForClick;
        public FinishReason FinishReason { get; private set; }
        public Bladder Bladder { get; private set; }
        public StreamFlow Flow { get; private set; }
        public Countdown Countdown { get; private set; }
        public SqueezeTracker Squeeze { get; } = new();

        /// <summary>
        /// Something else has the stage for a moment (a woman comes in): the stream dies down, the player's
        /// input is ignored and the job cannot end. Pause still works.
        /// </summary>
        public bool IsInterrupted { get; set; }

        /// <summary>The time ran out and the job went on.</summary>
        public bool IsLate => Countdown.IsOver && !rules.EndsWhenTimeIsUp;

        /// <summary>All dirt is gone. From here on the stream only dies down.</summary>
        public bool IsClean => stains.IsClean;

        /// <summary>The stream is getting weak: the bladder is nearly empty or the job is done.</summary>
        public bool IsPressureLow => IsClean || Bladder.Fill <= bladderSettings.LowFill;

        /// <summary>The stream runs onto a lid that nobody lifted.</summary>
        public bool IsSprayingClosedLid => Flow.IsRunning && covers.IsLidDown;
        public float CleanedFraction => stains.CleanedFraction;

        public CleaningScore Score =>
            new(rules.Score, stains.CleanedFraction, _misses, IsLate, Noise);

        /// <summary>The audience of a job that has to be quiet writes it here. Other jobs leave it alone.</summary>
        public NoiseRecord Noise { get; set; }

        /// <summary>Where the stream lands in this frame. Only meaningful while <see cref="IsLanding"/> is true.</summary>
        public StreamHit Landing { get; private set; }

        /// <summary>The stream reached a surface in this frame.</summary>
        public bool IsLanding { get; private set; }

        /// <summary>Strength of the stream in this frame, 1 for a full bladder.</summary>
        public float Pressure { get; private set; }

        /// <summary>
        /// Starts with what Gordan brings along instead of a full bladder. Call it before the session is switched on.
        /// </summary>
        public void StartWith(float ml) => _startMl = ml;

        /// <summary>Somebody throws him out: the job ends now, with what he has cleaned so far.</summary>
        public void Eject()
        {
            if (State is CleaningState.Finished)
            {
                return;
            }

            FinishReason = FinishReason.Ejected;
            StopPlaying(CleaningState.Finished);
        }

        private void Awake()
        {
            Bladder = new Bladder(bladderSettings.CapacityMl, _startMl ?? bladderSettings.StartMl);
            var random = new System.Random();
            var firstShots = new FirstShotFinder(
                aim, emitter, flowSettings.Flow, () => bladderSettings.PressureAt(Bladder.Fill), random);
            Flow = new StreamFlow(flowSettings.Flow, flowSettings.Start, firstShots, random);
            Countdown = new Countdown(rules.TimeLimitSeconds);

            // Whoever walked up to the toilet already has the mouse and needs no start screen.
            if (pointerLock.IsLocked)
            {
                BeginPlaying();
            }
        }

        public bool IsPaused => State == CleaningState.Paused;

        public bool IsPlaying => State == CleaningState.Playing;

        /// <summary>The pause menu's Continue. Play goes on once the mouse is ours again.</summary>
        public void Resume()
        {
            if (State == CleaningState.Paused)
            {
                pointerLock.Request();
            }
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
                BeginPlaying();
            }
            // During the pause a click belongs to the pause menu, and only P or its Continue button go on.
            else if (State == CleaningState.Paused ? input.PausePressed : input.ClickPressed)
            {
                pointerLock.Request();
            }
        }

        private void BeginPlaying()
        {
            // The click that started the game must not also start the stream,
            // but after a pause it may keep a running stream going.
            _waitForSprayRelease = !Flow.IsRunning;
            SetState(CleaningState.Playing);
        }

        private void UpdatePlaying(float deltaTime)
        {
            IsLanding = false;
            Pressure = 0f;
            if (input.PausePressed || input.BackPressed)
            {
                Pause();
                return;
            }

            if (IsInterrupted)
            {
                UpdateInterrupted(deltaTime);
                return;
            }

            if (input.LiftPressed)
            {
                covers.LiftNext();
            }

            covers.Tick(deltaTime);
            Countdown.Tick(deltaTime);
            if (Countdown.IsOver && !_hasTimeRunOut)
            {
                _hasTimeRunOut = true;
                TimeRanOut?.Invoke();
                // Whoever took the stage starts in this frame, and the job must not end behind its back.
                if (IsInterrupted)
                {
                    return;
                }
            }

            UpdateStream(deltaTime);
            CheckFinish();
        }

        /// <summary>The stream dies down on its own. The button has to be pressed again afterwards.</summary>
        private void UpdateInterrupted(float deltaTime)
        {
            _waitForSprayRelease = true;
            covers.Tick(deltaTime);
            Squeeze.Reset();
            Flow.Tick(false, !Bladder.IsEmpty, Vector2.zero, deltaTime);
            if (Flow.IsRunning)
            {
                Spray(deltaTime);
            }
            else
            {
                emitter.Stop();
            }
        }

        private void UpdateStream(float deltaTime)
        {
            _waitForSprayRelease &= input.SprayHeld;

            Vector2 mouseDelta = input.ReadLook(deltaTime);
            Squeeze.Tick(input.SqueezeHeld, mouseDelta.y, deltaTime);

            bool wantsStream = input.SprayHeld && !Squeeze.IsSqueezing && !_waitForSprayRelease && !IsClean;
            Flow.Tick(wantsStream, !Bladder.IsEmpty, mouseDelta, deltaTime);
            MovePlayer(mouseDelta);

            if (Flow.IsRunning)
            {
                Spray(deltaTime);
            }
            else
            {
                emitter.Stop();
            }
        }

        /// <summary>
        /// While the button is held the mouse aims, or follows the circle before the stream starts.
        /// Without the button it turns Gordan and walks him closer or further away.
        /// </summary>
        private void MovePlayer(Vector2 mouseDelta)
        {
            switch (Flow.Phase)
            {
                case StreamPhase.Starting:
                    aim.Tick(Vector2.zero, Flow.Kick);
                    break;
                case StreamPhase.Flowing:
                    aim.Tick(mouseDelta, Flow.Kick);
                    break;
                default:
                    aim.Tick(new Vector2(mouseDelta.x, 0f), Flow.Kick);
                    // Pulling back while holding it in must not walk him away from the toilet.
                    if (!Squeeze.IsSqueezing)
                    {
                        approach.Move(mouseDelta.y);
                    }

                    break;
            }
        }

        private void Spray(float deltaTime)
        {
            float pressure = bladderSettings.PressureAt(Bladder.Fill) * Flow.Power;
            float ml = Bladder.Drain(bladderSettings.FlowMlPerSecond * pressure * deltaTime);
            Pressure = pressure;
            if (!emitter.Fire(pressure, ml, out StreamHit hit))
            {
                return;
            }

            Landing = hit;
            IsLanding = true;

            stains.Clean(hit.Point, hit.Ml, rules.DoneAtCleaned);
            _misses.Add(hit.Kind, hit.Ml);
            water.Show(_misses.BowlMl, stains.CleanedFraction);
            if (hit.Kind != SurfaceKind.Bowl && splats.Paint(hit.Surface, hit.Point, hit.Normal, hit.Ml, out SplatEdge edge))
            {
                drips.Spill(hit.Surface.transform, edge);
            }

            if (hit.Kind is SurfaceKind.Rim or SurfaceKind.Cover)
            {
                drips.Add(hit);
            }
        }

        private void CheckFinish()
        {
            bool endsNow = Countdown.IsOver && rules.EndsWhenTimeIsUp;
            FinishReason = FinishCheck.Evaluate(IsClean, Flow.IsRunning, endsNow, Bladder.IsEmpty);
            if (FinishReason != FinishReason.None)
            {
                StopPlaying(CleaningState.Finished);
            }
        }

        public void Pause()
        {
            if (State == CleaningState.Playing)
            {
                StopPlaying(CleaningState.Paused);
            }
        }

        /// <summary>The flow keeps its state, so pausing is not a way to stop the stream.</summary>
        private void StopPlaying(CleaningState next)
        {
            IsLanding = false;
            Pressure = 0f;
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

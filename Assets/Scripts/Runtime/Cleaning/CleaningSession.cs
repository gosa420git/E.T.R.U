using System;
using Etru.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Etru.Cleaning
{
    /// <summary>
    /// Runs one cleaning job from the first click to the score. It is the only part with an
    /// Update loop: it reads the input and then drives the other parts in a fixed order.
    /// </summary>
    public sealed class CleaningSession : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private BladderSettings bladderSettings;
        [SerializeField] private CleaningRules rules;

        [Header("Parts")]
        [SerializeField] private CleaningInput input;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private StreamAim aim;
        [SerializeField] private StreamEmitter emitter;
        [SerializeField] private StainGroup stains;
        [SerializeField] private SplatPainter splats;

        private readonly MissTracker _misses = new();
        private bool _waitForSprayRelease;

        public event Action<CleaningState> StateChanged;

        public CleaningState State { get; private set; } = CleaningState.WaitingForClick;
        public Bladder Bladder { get; private set; }
        public SqueezeTracker Squeeze { get; } = new();
        public float CleanedFraction => stains.CleanedFraction;

        public CleaningScore Score =>
            new(rules.Score, stains.CleanedFraction, _misses.TilesMl, _misses.RimMl);

        private void Awake()
        {
            Bladder = new Bladder(bladderSettings.CapacityMl, bladderSettings.StartMl);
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
                // The click that started the game must not also start the stream.
                _waitForSprayRelease = true;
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

            _waitForSprayRelease &= input.SprayHeld;

            Vector2 mouseDelta = input.LookDelta;
            Squeeze.Tick(input.SqueezeHeld, mouseDelta.y, deltaTime);
            aim.Tick(Squeeze.IsSqueezing ? Vector2.zero : mouseDelta);

            if (input.SprayHeld && !Squeeze.IsSqueezing && !_waitForSprayRelease)
            {
                Spray(deltaTime);
            }
            else
            {
                emitter.Stop();
            }

            if (stains.CleanedFraction >= rules.DoneAtCleaned)
            {
                stains.ClearRemains();
                Finish();
            }
            else if (Bladder.IsEmpty)
            {
                Finish();
            }
        }

        private void Spray(float deltaTime)
        {
            float pressure = bladderSettings.PressureAt(Bladder.Fill);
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
        }

        private void Pause()
        {
            if (State == CleaningState.Playing)
            {
                StopPlaying(CleaningState.Paused);
            }
        }

        private void Finish() => StopPlaying(CleaningState.Finished);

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

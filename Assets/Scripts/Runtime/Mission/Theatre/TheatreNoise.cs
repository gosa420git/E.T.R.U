using System;
using Etru.Cleaning;
using Etru.Theatre;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// The play behind the wall and what the audience hears of Gordan while he cleans: his farts and his stream.
    /// The rules are plain classes (<see cref="HallNoise"/>, <see cref="Gas"/>, <see cref="Audience"/>); this part
    /// feeds them with the input and the stream, and calls the usher when the audience has had enough.
    /// </summary>
    public sealed class TheatreNoise : MonoBehaviour
    {
        /// <summary>Seconds between two samples of the wave on the display.</summary>
        private const float SampleSeconds = 0.1f;

        [SerializeField] private TheatreSettings settings;
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private CleaningSession session;
        [SerializeField] private CleaningInput input;
        [Tooltip("Comes in and throws Gordan out once the audience has run out of warnings.")]
        [SerializeField] private BargeIn usher;
        [Tooltip("The drain of the toilet. The water lies around it.")]
        [SerializeField] private Transform drain;
        [Tooltip("Samples of the hall noise that the display draws as a wave.")]
        [SerializeField, Min(8)] private int historyLength = 48;

        private float _sampleTime;

        /// <summary>The audience hissed "Psssst!" or the usher is on his way.</summary>
        public event Action<AudienceReaction> Reacted;

        public HallNoise Hall { get; private set; }
        public Gas Gas { get; private set; }
        public Audience Audience { get; private set; }

        /// <summary>The stream in this frame, in decibels.</summary>
        public float StreamDecibels { get; private set; }

        /// <summary>The louder of Gordan's two sounds in this frame.</summary>
        public float GordanDecibels => Math.Max(Gas.Decibels, StreamDecibels);

        public float SecondsSinceWarning { get; private set; } = float.PositiveInfinity;

        /// <summary>The noise of the hall over the last seconds, oldest at <see cref="HistoryStart"/>.</summary>
        public float[] History { get; private set; }

        public int HistoryStart { get; private set; }

        /// <summary>He stands at the toilet and the job is not over. A pause keeps the display, so it can be read.</summary>
        public bool IsAtToilet => session.isActiveAndEnabled && session.State != CleaningState.Finished;

        /// <summary>What one "Psssst!" has cost, as the inspector will write it down.</summary>
        public int PointsPerWarning =>
            Audience.Warnings > 0 ? session.Score.WarningPenalty / Audience.Warnings : 0;

        /// <summary>He is at the toilet and nothing else has the stage.</summary>
        public bool IsCleaning =>
            session.isActiveAndEnabled && session.State == CleaningState.Playing && !session.IsInterrupted;

        private void Awake()
        {
            Hall = new HallNoise(settings.Show);
            // He brings the burrito's gas from the city; played on its own, the theatre starts with its own.
            float gas = Journey.GasFill > 0f ? Journey.GasFill : settings.AloneGasFill;
            Journey.GasFill = gas;
            Gas = new Gas(settings.Gas, gas);
            Audience = new Audience(settings.Hearing);
            History = new float[historyLength];
        }

        private void Update()
        {
            if (IsPaused())
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            Hall.Tick(deltaTime);
            Sample(deltaTime);
            SecondsSinceWarning += deltaTime;
            if (IsCleaning && !Audience.HasEjected)
            {
                Listen(deltaTime);
            }
            else
            {
                StreamDecibels = 0f;
            }
        }

        /// <summary>The play goes on, but the clock stops while the game is paused.</summary>
        private bool IsPaused() => session.isActiveAndEnabled
            ? session.State != CleaningState.Playing
            : play.State is PlayState.Paused or PlayState.WaitingForClick;

        private void Listen(float deltaTime)
        {
            bool squeezing = session.Squeeze.IsSqueezing && session.Squeeze.PullPixels >= settings.Gas.squeezePullPixels;
            Gas.Tick(input.FartPressed, input.FartHeld, squeezing, deltaTime);
            Journey.GasFill = Gas.Fill;

            StreamHit landing = session.Landing;
            Vector3 fromDrain = landing.Point - drain.position;
            float drainDistance = new Vector2(fromDrain.x, fromDrain.z).magnitude;
            StreamDecibels = StreamLoudness.Of(
                settings.Hearing, session.IsLanding, landing.Kind, drainDistance, session.Pressure);

            AudienceReaction reaction = Audience.Tick(
                Gas.Decibels, Gas.FartCount, StreamDecibels, Hall.Decibels, deltaTime);
            session.Noise = new NoiseRecord(Audience.Warnings, Audience.HasEjected);
            switch (reaction)
            {
                case AudienceReaction.Warning:
                    SecondsSinceWarning = 0f;
                    Reacted?.Invoke(reaction);
                    break;
                case AudienceReaction.Ejection:
                    usher.ComeIn();
                    Reacted?.Invoke(reaction);
                    break;
            }
        }

        private void Sample(float deltaTime)
        {
            _sampleTime += deltaTime;
            while (_sampleTime >= SampleSeconds)
            {
                _sampleTime -= SampleSeconds;
                History[HistoryStart] = Hall.Decibels;
                HistoryStart = (HistoryStart + 1) % History.Length;
            }
        }
    }
}

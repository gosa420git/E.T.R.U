using System;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// Decides whether the stream runs and how strong it is. It cannot be switched like a tap:
    /// the first shot goes where the starting circle sends it, and a released button lets the stream die down slowly.
    /// </summary>
    public sealed class StreamFlow
    {
        private readonly FlowRules _rules;
        private readonly IFirstShotFinder _firstShots;
        private readonly System.Random _random;
        private FirstShot _firstShot = FirstShot.Straight;
        private float _burstLeft;

        public StreamFlow(FlowRules rules, StartHoldRules startRules, IFirstShotFinder firstShots, System.Random random)
        {
            _rules = rules;
            _firstShots = firstShots;
            _random = random;
            Start = new StartHold(startRules);
        }

        public StreamPhase Phase { get; private set; } = StreamPhase.Off;
        public StartHold Start { get; }

        /// <summary>0 when nothing comes out, 1 at full strength.</summary>
        public float Strength { get; private set; }
        public bool IsRunning => Phase is StreamPhase.Flowing or StreamPhase.Closing;
        public bool IsBursting => _burstLeft > 0f;

        /// <summary>Strength including a burst, so it can go above 1.</summary>
        public float Power => Strength * Mathf.Lerp(1f, _firstShot.Power, BurstShare);

        /// <summary>Extra turn of the nozzle during a burst: yaw in X and pitch in Y, in degrees.</summary>
        public Vector2 Kick => _firstShot.Turn * BurstShare;

        private float BurstShare => Mathf.SmoothStep(0f, 1f, _burstLeft / _rules.burstSeconds);

        /// <summary>The player keeps control to the last drop: only an empty bladder ends the stream by force.</summary>
        public void Tick(bool wantsStream, bool hasLiquid, Vector2 mouseDelta, float deltaTime)
        {
            if (!hasLiquid)
            {
                TurnOff();
                return;
            }

            _burstLeft = Math.Max(0f, _burstLeft - deltaTime);

            switch (Phase)
            {
                case StreamPhase.Off when wantsStream:
                    Start.Begin(new Vector2(Between(0f, Mathf.PI * 2f), Between(0f, Mathf.PI * 2f)));
                    Phase = StreamPhase.Starting;
                    break;
                case StreamPhase.Starting:
                    TickStart(wantsStream, mouseDelta, deltaTime);
                    break;
                case StreamPhase.Flowing:
                    Strength = Math.Min(1f, Strength + deltaTime / _rules.riseSeconds);
                    if (!wantsStream)
                    {
                        Phase = StreamPhase.Closing;
                    }

                    break;
                case StreamPhase.Closing:
                    TickClosing(wantsStream, deltaTime);
                    break;
            }
        }

        private void TickStart(bool wantsStream, Vector2 mouseDelta, float deltaTime)
        {
            if (!wantsStream)
            {
                Phase = StreamPhase.Off;
                return;
            }

            if (Start.Tick(mouseDelta, deltaTime))
            {
                Shoot(Start.Grade);
            }
        }

        /// <summary>Starts at full strength, because a rising stream would first wet the floor and the rim.</summary>
        private void Shoot(StartGrade grade)
        {
            _firstShot = _firstShots.Find(grade);
            _burstLeft = grade == StartGrade.Green ? 0f : _rules.burstSeconds;
            Strength = 1f;
            Phase = StreamPhase.Flowing;
        }

        private void TickClosing(bool wantsStream, float deltaTime)
        {
            if (wantsStream)
            {
                // It never stopped, so there is nothing to start again.
                Phase = StreamPhase.Flowing;
                return;
            }

            Strength = Math.Max(0f, Strength - deltaTime / _rules.closingSeconds);
            if (Strength <= 0f)
            {
                TurnOff();
            }
        }

        private void TurnOff()
        {
            Phase = StreamPhase.Off;
            Strength = 0f;
            _burstLeft = 0f;
        }

        private float Between(float min, float max) => Mathf.Lerp(min, max, (float)_random.NextDouble());
    }
}

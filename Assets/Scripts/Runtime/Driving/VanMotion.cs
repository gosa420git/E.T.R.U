using System;
using UnityEngine;

namespace Etru.Driving
{
    /// <summary>
    /// Turns the pedals and the steering wheel into speed and turning. It is told the real speed in
    /// every step, so after a crash the van goes on from the speed that the wall has left it.
    /// </summary>
    public sealed class VanMotion
    {
        private const float StandingSpeed = 0.1f;

        private readonly VanRules _rules;

        public VanMotion(VanRules rules) => _rules = rules;

        /// <summary>Metres per second. Negative is backwards.</summary>
        public float ForwardSpeed { get; private set; }

        /// <summary>Metres per second to the right.</summary>
        public float SideSpeed { get; private set; }

        /// <summary>Angle of the front wheels in degrees. Positive is to the right.</summary>
        public float Steer { get; private set; }

        /// <summary>Radians per second around the vertical axis. Positive is to the right.</summary>
        public float TurnRate { get; private set; }

        /// <summary>How hard it turns, from -1 (left) to 1 (right).</summary>
        public float Cornering { get; private set; }

        /// <summary>How hard it speeds up (positive) or brakes (negative), from -1 to 1.</summary>
        public float Push { get; private set; }

        /// <param name="control">X steers to the right, Y is the pedal: forward or brake and reverse.</param>
        public void Step(Vector2 control, float forwardSpeed, float sideSpeed, float deltaTime)
        {
            (float target, float rate) = Pedal(Mathf.Clamp(control.y, -1f, 1f), forwardSpeed);
            ForwardSpeed = Mathf.MoveTowards(forwardSpeed, target, rate * deltaTime);
            SideSpeed = Mathf.MoveTowards(sideSpeed, 0f, _rules.sideGrip * deltaTime);
            Push = Mathf.Clamp((ForwardSpeed - forwardSpeed) / (deltaTime * _rules.braking), -1f, 1f);

            float wantedSteer = Mathf.Clamp(control.x, -1f, 1f) * _rules.maxSteer;
            Steer = Mathf.MoveTowards(Steer, wantedSteer, _rules.steerSpeed * deltaTime);

            float limit = _rules.corneringGrip / Mathf.Max(Mathf.Abs(ForwardSpeed), StandingSpeed);
            TurnRate = Mathf.Clamp(
                ForwardSpeed * Mathf.Tan(Steer * Mathf.Deg2Rad) / _rules.wheelbase, -limit, limit);
            Cornering = Mathf.Clamp(ForwardSpeed * TurnRate / _rules.corneringGrip, -1f, 1f);
        }

        public void Stop()
        {
            ForwardSpeed = 0f;
            SideSpeed = 0f;
            TurnRate = 0f;
            Cornering = 0f;
            Push = 0f;
        }

        private (float target, float rate) Pedal(float pedal, float speed)
        {
            if (pedal == 0f)
            {
                return (0f, _rules.rolling);
            }

            bool goesTheOtherWay = Math.Abs(speed) > StandingSpeed && pedal > 0f != speed > 0f;
            if (goesTheOtherWay)
            {
                return (0f, _rules.braking);
            }

            return (pedal * (pedal > 0f ? _rules.maxSpeed : _rules.reverseSpeed), _rules.acceleration);
        }
    }
}

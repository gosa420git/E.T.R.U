using UnityEngine;

namespace Etru.Walking
{
    /// <summary>Turns mouse and keys into where Gordan looks and how fast he walks.</summary>
    public sealed class WalkMotion
    {
        private readonly WalkRules _rules;

        public WalkMotion(WalkRules rules, float startYaw)
        {
            _rules = rules;
            Yaw = startYaw;
        }

        /// <summary>Degrees around the vertical axis.</summary>
        public float Yaw { get; private set; }

        /// <summary>Degrees up (positive) or down (negative).</summary>
        public float Pitch { get; private set; }

        /// <summary>World velocity on the floor in metres per second.</summary>
        public Vector3 Velocity { get; private set; }

        public void Look(Vector2 mouseDelta)
        {
            Vector2 turn = mouseDelta * _rules.degreesPerPixel;
            Yaw = Mathf.Repeat(Yaw + turn.x, 360f);
            Pitch = Mathf.Clamp(Pitch + turn.y, _rules.minPitch, _rules.maxPitch);
        }

        /// <param name="move">X is right, Y is forward. Two keys at once are not faster than one.</param>
        public void Walk(Vector2 move, float deltaTime)
        {
            move = Vector2.ClampMagnitude(move, 1f);
            float radians = Yaw * Mathf.Deg2Rad;
            var forward = new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians));
            var right = new Vector3(forward.z, 0f, -forward.x);
            Vector3 target = (right * move.x + forward * move.y) * _rules.speed;
            Velocity = Vector3.MoveTowards(Velocity, target, _rules.acceleration * deltaTime);
        }
    }
}

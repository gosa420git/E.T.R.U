using UnityEngine;

namespace Etru.Driving
{
    /// <summary>From which side the camera sees the van: behind it, unless the player looks around.</summary>
    public sealed class ChaseOrbit
    {
        private readonly ChaseRules _rules;
        private float _followYaw;
        private float _lookYaw;
        private float _quietSeconds;

        public ChaseOrbit(ChaseRules rules, float vanYaw)
        {
            _rules = rules;
            _followYaw = vanYaw;
            Pitch = rules.restPitch;
        }

        /// <summary>Direction the camera looks at, in degrees around the vertical axis.</summary>
        public float Yaw => Mathf.Repeat(_followYaw + _lookYaw, 360f);

        /// <summary>Degrees the camera looks down.</summary>
        public float Pitch { get; private set; }

        public void Tick(float vanYaw, Vector2 mouseDelta, bool isMoving, float deltaTime)
        {
            _followYaw = Mathf.LerpAngle(_followYaw, vanYaw, Share(_rules.followSharpness, deltaTime));

            if (mouseDelta != Vector2.zero)
            {
                _quietSeconds = 0f;
                Vector2 turn = mouseDelta * _rules.degreesPerPixel;
                _lookYaw = Mathf.DeltaAngle(0f, _lookYaw + turn.x);
                Pitch = Mathf.Clamp(Pitch - turn.y, _rules.minPitch, _rules.maxPitch);
                return;
            }

            _quietSeconds += deltaTime;
            if (isMoving && _quietSeconds >= _rules.returnDelay)
            {
                float share = Share(_rules.returnSharpness, deltaTime);
                _lookYaw = Mathf.Lerp(_lookYaw, 0f, share);
                Pitch = Mathf.Lerp(Pitch, _rules.restPitch, share);
            }
        }

        /// <summary>How much higher the camera has to be at this distance, so it stays out of the van.</summary>
        public float Lift(float distance) =>
            _rules.roofLift * Mathf.SmoothStep(0f, 1f, 1f - distance / _rules.clearDistance);

        /// <summary>The same movement at any frame rate.</summary>
        private static float Share(float sharpness, float deltaTime) => 1f - Mathf.Exp(-sharpness * deltaTime);
    }
}

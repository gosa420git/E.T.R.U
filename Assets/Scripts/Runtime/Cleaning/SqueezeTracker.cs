using System;

namespace Etru.Cleaning
{
    /// <summary>
    /// Tracks the "hold it in" move: both mouse buttons down, then pulling the mouse back.
    /// It stops the stream here and will hold back gas in the theatre level.
    /// </summary>
    public sealed class SqueezeTracker
    {
        public bool IsSqueezing { get; private set; }
        public float HeldSeconds { get; private set; }

        /// <summary>How far the mouse was pulled towards the player, in pixels.</summary>
        public float PullPixels { get; private set; }

        public void Tick(bool bothButtonsHeld, float mouseDeltaY, float deltaTime)
        {
            if (!bothButtonsHeld)
            {
                Reset();
                return;
            }

            IsSqueezing = true;
            HeldSeconds += deltaTime;
            PullPixels = Math.Max(0f, PullPixels - mouseDeltaY);
        }

        public void Reset()
        {
            IsSqueezing = false;
            HeldSeconds = 0f;
            PullPixels = 0f;
        }
    }
}

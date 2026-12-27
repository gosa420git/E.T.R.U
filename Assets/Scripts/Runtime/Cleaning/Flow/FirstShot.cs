using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>How the stream leaves the aim when it starts.</summary>
    public readonly struct FirstShot
    {
        public FirstShot(Vector2 turn, float power)
        {
            Turn = turn;
            Power = power;
        }

        /// <summary>Exactly where the player aims, at normal strength.</summary>
        public static FirstShot Straight => new(Vector2.zero, 1f);

        /// <summary>Extra yaw (X) and pitch (Y) in degrees.</summary>
        public Vector2 Turn { get; }

        /// <summary>1 is the normal strength.</summary>
        public float Power { get; }
    }
}

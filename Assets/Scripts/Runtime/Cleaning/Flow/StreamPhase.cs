namespace Etru.Cleaning
{
    public enum StreamPhase
    {
        Off = 0,

        /// <summary>The button is held and the player follows the circle. Nothing comes out yet.</summary>
        Starting = 1,
        Flowing = 2,

        /// <summary>The button was released, but the stream needs a moment to die down.</summary>
        Closing = 3
    }
}

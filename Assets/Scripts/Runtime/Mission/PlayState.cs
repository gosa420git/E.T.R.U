namespace Etru.Mission
{
    public enum PlayState
    {
        /// <summary>Waiting for the first click, which also gives us the mouse in a browser.</summary>
        WaitingForClick = 0,
        Playing = 1,
        Paused = 2,

        /// <summary>Another part of the mission, such as the cleaning, has the controls.</summary>
        HandedOver = 3
    }
}

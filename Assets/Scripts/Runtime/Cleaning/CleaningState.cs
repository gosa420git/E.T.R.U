namespace Etru.Cleaning
{
    public enum CleaningState
    {
        /// <summary>Waiting for the first click, which also gives us the mouse in a browser.</summary>
        WaitingForClick = 0,
        Playing = 1,
        Paused = 2,
        Finished = 3
    }
}

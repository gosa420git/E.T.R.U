namespace Etru.Cleaning
{
    public enum FinishReason
    {
        /// <summary>The job is still going on.</summary>
        None = 0,
        Clean = 1,
        OutOfTime = 2,
        BladderEmpty = 3,

        /// <summary>The audience heard him once too often and the usher threw him out (theatre).</summary>
        Ejected = 4
    }
}

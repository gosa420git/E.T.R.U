namespace Etru.Cleaning
{
    public enum FinishReason
    {
        /// <summary>The job is still going on.</summary>
        None = 0,
        Clean = 1,
        OutOfTime = 2,
        BladderEmpty = 3
    }
}

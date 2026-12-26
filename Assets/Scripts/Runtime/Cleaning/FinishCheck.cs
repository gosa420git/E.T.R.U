namespace Etru.Cleaning
{
    /// <summary>
    /// A job ends when the time is over or the bladder is empty. A clean toilet ends it too,
    /// but only after the stream has died down, because the last drops can still make a mess.
    /// </summary>
    public static class FinishCheck
    {
        public static FinishReason Evaluate(bool isClean, bool isStreamRunning, bool isTimeOver, bool isBladderEmpty)
        {
            if (isClean)
            {
                return isStreamRunning ? FinishReason.None : FinishReason.Clean;
            }

            if (isTimeOver)
            {
                return FinishReason.OutOfTime;
            }

            return isBladderEmpty ? FinishReason.BladderEmpty : FinishReason.None;
        }
    }
}

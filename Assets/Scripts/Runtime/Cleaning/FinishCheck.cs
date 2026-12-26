namespace Etru.Cleaning
{
    /// <summary>A job ends as soon as the first of these happens. A clean toilet wins a tie.</summary>
    public static class FinishCheck
    {
        public static FinishReason Evaluate(bool isClean, bool isTimeOver, bool isBladderEmpty)
        {
            if (isClean)
            {
                return FinishReason.Clean;
            }

            if (isTimeOver)
            {
                return FinishReason.OutOfTime;
            }

            return isBladderEmpty ? FinishReason.BladderEmpty : FinishReason.None;
        }
    }
}

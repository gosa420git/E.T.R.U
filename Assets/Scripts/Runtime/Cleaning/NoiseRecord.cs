namespace Etru.Cleaning
{
    /// <summary>
    /// How the audience took a job that had to be quiet: how often it hissed, and whether the usher came.
    /// Jobs without an audience keep the default, which tracks nothing.
    /// </summary>
    public readonly struct NoiseRecord
    {
        public NoiseRecord(int warnings, bool isEjected)
        {
            IsTracked = true;
            Warnings = warnings;
            IsEjected = isEjected;
        }

        public bool IsTracked { get; }
        public int Warnings { get; }
        public bool IsEjected { get; }
    }
}

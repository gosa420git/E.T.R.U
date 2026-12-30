using Etru.Cleaning;

namespace Etru.Theatre
{
    /// <summary>How loud the stream is, by where it lands. Into the water it is loud, onto the porcelain it is quiet.</summary>
    public static class StreamLoudness
    {
        /// <param name="pressure">Strength of the stream, 1 for a full bladder.</param>
        /// <param name="drainDistance">Metres from the drain to the place it lands, measured flat.</param>
        public static float Of(HearingRules rules, bool isLanding, SurfaceKind kind, float drainDistance, float pressure)
        {
            if (!isLanding || pressure <= 0f)
            {
                return 0f;
            }

            float full = kind switch
            {
                SurfaceKind.Bowl => drainDistance <= rules.waterRadius ? rules.waterDecibels : rules.porcelainDecibels,
                SurfaceKind.Neutral => rules.porcelainDecibels,
                _ => rules.splashDecibels
            };
            return full * System.Math.Min(1f, pressure);
        }
    }
}

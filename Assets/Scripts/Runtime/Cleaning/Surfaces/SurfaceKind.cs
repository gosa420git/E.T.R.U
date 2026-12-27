namespace Etru.Cleaning
{
    public enum SurfaceKind
    {
        /// <summary>Allowed to hit and leaves no mark (bowl, water).</summary>
        Bowl = 0,

        /// <summary>Costs points.</summary>
        Rim = 1,

        /// <summary>Costs points.</summary>
        Tiles = 2,

        /// <summary>Leaves a mark but costs nothing (tank).</summary>
        Neutral = 3,

        /// <summary>The seat and the lid. Costs points.</summary>
        Cover = 4
    }
}

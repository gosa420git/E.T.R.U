namespace Etru.Cleaning
{
    /// <summary>Adds up how much landed in the bowl and how much missed it.</summary>
    public sealed class MissTracker
    {
        public float BowlMl { get; private set; }
        public float TilesMl { get; private set; }
        public float RimMl { get; private set; }
        public float CoverMl { get; private set; }

        public void Add(SurfaceKind kind, float ml)
        {
            switch (kind)
            {
                case SurfaceKind.Bowl:
                    BowlMl += ml;
                    break;
                case SurfaceKind.Tiles:
                    TilesMl += ml;
                    break;
                case SurfaceKind.Rim:
                    RimMl += ml;
                    break;
                case SurfaceKind.Cover:
                    CoverMl += ml;
                    break;
            }
        }
    }
}

namespace Etru.Cleaning
{
    /// <summary>Adds up how much landed where it should not have.</summary>
    public sealed class MissTracker
    {
        public float TilesMl { get; private set; }
        public float RimMl { get; private set; }
        public float CoverMl { get; private set; }

        public void Add(SurfaceKind kind, float ml)
        {
            switch (kind)
            {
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

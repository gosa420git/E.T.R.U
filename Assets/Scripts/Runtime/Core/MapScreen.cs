namespace Etru.Core
{
    /// <summary>The whole map of the city, opened with M or from the pause menu.</summary>
    public interface IMapScreen
    {
        bool IsOpen { get; }
        void Open();
        void Close();
    }

    /// <summary>The map of the scene, if it has one. The city sets it; the other scenes have none.</summary>
    public static class MapScreen
    {
        public static IMapScreen Current { get; set; }
    }
}

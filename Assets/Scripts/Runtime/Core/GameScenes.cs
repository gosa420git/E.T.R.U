using UnityEngine.SceneManagement;

namespace Etru.Core
{
    /// <summary>Names of the scenes, in the order of the story.</summary>
    public static class GameScenes
    {
        public const string Office = "Office";
        public const string City = "City";
        public const string PostOffice = "PostOffice";

        /// <summary>Loads a scene and keeps the mouse, so play goes on without another click.</summary>
        public static void Continue(string scene, PointerLock pointerLock)
        {
            pointerLock.KeepForNextScene();
            SceneManager.LoadScene(scene);
        }
    }
}

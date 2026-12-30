using UnityEngine.SceneManagement;

namespace Etru.Core
{
    /// <summary>Names of the scenes, in the order of the story.</summary>
    public static class GameScenes
    {
        public const string Office = "Office";
        public const string City = "City";
        public const string PostOffice = "PostOffice";
        public const string Pub = "Pub";

        /// <summary>The raft on the south shore, with the women's toilet.</summary>
        public const string Raft = "Raft";

        /// <summary>The office on the morning before the theatre, with the boss's dirty toilet.</summary>
        public const string BossToilet = "BossToilet";

        /// <summary>The theatre during the play. Its job ends the prologue.</summary>
        public const string Theatre = "Theatre";

        /// <summary>Loads a scene and keeps the mouse, so play goes on without another click.</summary>
        public static void Continue(string scene, PointerLock pointerLock)
        {
            RestartPoint.Forget();
            pointerLock.KeepForNextScene();
            SceneManager.LoadScene(scene);
        }
    }
}

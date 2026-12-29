using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Etru.EditorTools
{
    /// <summary>Builds the scenes of the game and puts them into the build in story order.</summary>
    public static class MissionScenes
    {
        internal const string MissionTexts = "Assets/Data/Localization/MissionTexts.asset";
        internal const string CleaningTexts = "Assets/Data/Localization/CleaningTexts.asset";
        internal const string BossToiletTexts = "Assets/Data/Localization/BossToiletTexts.asset";
        internal const string RaftTexts = "Assets/Data/Localization/RaftTexts.asset";

        private static readonly (string path, Action build)[] Story =
        {
            (OfficeBuilder.ScenePath, OfficeBuilder.Build),
            (CityBuilder.ScenePath, CityBuilder.Build),
            (PostOfficeBuilder.ScenePath, PostOfficeBuilder.Build),
            (PubBuilder.ScenePath, PubBuilder.Build),
            (RaftBuilder.ScenePath, RaftBuilder.Build),
            // The morning before the theatre. The house (gajba) between them is not built yet.
            (OfficeBuilder.BossToiletScenePath, OfficeBuilder.BuildBossToilet)
        };

        [MenuItem("E.T.R.U/1. Create Mission Scenes", priority = 1)]
        public static void Create()
        {
            if (Story.All(scene => SceneParts.CreateScene(scene.path, scene.build)))
            {
                PutIntoBuild();
                EditorSceneManager.OpenScene(OfficeBuilder.ScenePath);
            }
        }

        /// <summary>Only the city, so models placed by hand in the other scenes stay where they are.</summary>
        [MenuItem("E.T.R.U/4. Create City Scene Only", priority = 4)]
        public static void CreateCity()
        {
            if (SceneParts.CreateScene(CityBuilder.ScenePath, CityBuilder.Build))
            {
                PutIntoBuild();
            }
        }

        /// <summary>Starts the morning before the theatre at once, because the levels before it are not built yet.</summary>
        [MenuItem("E.T.R.U/5. Play Morning Before Theatre", priority = 5)]
        public static void PlayBossToilet()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(OfficeBuilder.BossToiletScenePath) == null)
            {
                EditorUtility.DisplayDialog("E.T.R.U",
                    "The scene of this morning does not exist yet.\n\nRun E.T.R.U > 1. Create Mission Scenes first.", "OK");
                return;
            }

            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(OfficeBuilder.BossToiletScenePath);
                EditorApplication.EnterPlaymode();
            }
        }

        /// <summary>Only the pub, so the other scenes stay as they are.</summary>
        [MenuItem("E.T.R.U/6. Create Pub Scene Only", priority = 6)]
        public static void CreatePub()
        {
            if (SceneParts.CreateScene(PubBuilder.ScenePath, PubBuilder.Build))
            {
                PutIntoBuild();
            }
        }

        /// <summary>Only the raft, so the other scenes stay as they are.</summary>
        [MenuItem("E.T.R.U/7. Create Raft Scene Only", priority = 7)]
        public static void CreateRaft()
        {
            if (SceneParts.CreateScene(RaftBuilder.ScenePath, RaftBuilder.Build))
            {
                PutIntoBuild();
            }
        }

        private static void PutIntoBuild() => EditorBuildSettings.scenes =
            Story.Select(scene => new EditorBuildSettingsScene(scene.path, true)).ToArray();
    }
}

using System;
using System.Linq;
using Etru.Mission;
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
        internal const string FoodTexts = "Assets/Data/Localization/FoodTexts.asset";
        internal const string TheatreTexts = "Assets/Data/Localization/TheatreTexts.asset";

        private static readonly (string path, Action build)[] Story =
        {
            // First in the build, so the game starts with New game / Continue.
            (MainMenuBuilder.ScenePath, MainMenuBuilder.Build),
            (OfficeBuilder.ScenePath, OfficeBuilder.Build),
            (CityBuilder.ScenePath, CityBuilder.Build),
            (PostOfficeBuilder.ScenePath, PostOfficeBuilder.Build),
            (PubBuilder.ScenePath, PubBuilder.Build),
            (RaftBuilder.ScenePath, RaftBuilder.Build),
            // The morning before the theatre. The house (gajba) between them is not built yet.
            (OfficeBuilder.BossToiletScenePath, OfficeBuilder.BuildBossToilet),
            // The third job, at the end of the leg past the food stand. It ends the prologue.
            (TheatreBuilder.ScenePath, TheatreBuilder.Build)
        };

        [MenuItem("E.T.R.U/1. Create Mission Scenes", priority = 1)]
        public static void Create()
        {
            if (Story.All(scene => SceneParts.CreateScene(scene.path, scene.build)))
            {
                PutIntoBuild();
                EditorSceneManager.OpenScene(MainMenuBuilder.ScenePath);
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

        /// <summary>
        /// Starts the city on the last leg: out of the office on the morning before the theatre, burrito at the stand,
        /// then the drive to the theatre. The levels before it do not have to be played.
        /// </summary>
        [MenuItem("E.T.R.U/8. Play Food Stand", priority = 8)]
        public static void PlayFoodStand()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(CityBuilder.ScenePath) == null)
            {
                EditorUtility.DisplayDialog("E.T.R.U",
                    "The city does not exist yet.\n\nRun E.T.R.U > 1. Create Mission Scenes first.", "OK");
                return;
            }

            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(CityBuilder.ScenePath);
                SessionState.SetInt(Journey.EditorLegKey, (int)Journey.Leg.ToTheatre);
                EditorApplication.EnterPlaymode();
            }
        }

        /// <summary>Only the theatre, so the other scenes stay as they are.</summary>
        [MenuItem("E.T.R.U/9. Create Theatre Scene Only", priority = 9)]
        public static void CreateTheatre()
        {
            if (SceneParts.CreateScene(TheatreBuilder.ScenePath, TheatreBuilder.Build))
            {
                PutIntoBuild();
            }
        }

        /// <summary>
        /// Starts the theatre at once, with the gas of the burrito (TheatreSettings.aloneGasFill), so the levels
        /// before it do not have to be played.
        /// </summary>
        [MenuItem("E.T.R.U/10. Play Theatre", priority = 10)]
        public static void PlayTheatre()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TheatreBuilder.ScenePath) == null)
            {
                EditorUtility.DisplayDialog("E.T.R.U",
                    "The theatre does not exist yet.\n\nRun E.T.R.U > 1. Create Mission Scenes first.", "OK");
                return;
            }

            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(TheatreBuilder.ScenePath);
                EditorApplication.EnterPlaymode();
            }
        }

        /// <summary>Only the main menu, so the levels stay as they are.</summary>
        [MenuItem("E.T.R.U/11. Create Main Menu Only", priority = 11)]
        public static void CreateMainMenu()
        {
            if (SceneParts.CreateScene(MainMenuBuilder.ScenePath, MainMenuBuilder.Build))
            {
                PutIntoBuild();
            }
        }

        /// <summary>Starts the game the way a player does: from the main menu.</summary>
        [MenuItem("E.T.R.U/12. Play From Main Menu", priority = 12)]
        public static void PlayFromMainMenu()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuBuilder.ScenePath) == null)
            {
                EditorUtility.DisplayDialog("E.T.R.U",
                    "The main menu does not exist yet.\n\nRun E.T.R.U > 11. Create Main Menu Only first.", "OK");
                return;
            }

            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(MainMenuBuilder.ScenePath);
                EditorApplication.EnterPlaymode();
            }
        }

        /// <summary>Only the scenes that exist go in, so a level that was never built does not break the build.</summary>
        private static void PutIntoBuild() => EditorBuildSettings.scenes =
            Story.Where(scene => AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path) != null)
                .Select(scene => new EditorBuildSettingsScene(scene.path, true)).ToArray();
    }
}

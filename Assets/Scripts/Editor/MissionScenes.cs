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

        private static readonly (string path, Action build)[] Story =
        {
            (OfficeBuilder.ScenePath, OfficeBuilder.Build),
            (CityBuilder.ScenePath, CityBuilder.Build),
            (PostOfficeBuilder.ScenePath, PostOfficeBuilder.Build)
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

        private static void PutIntoBuild() => EditorBuildSettings.scenes =
            Story.Select(scene => new EditorBuildSettingsScene(scene.path, true)).ToArray();
    }
}

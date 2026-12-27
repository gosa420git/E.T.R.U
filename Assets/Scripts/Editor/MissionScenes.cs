using UnityEditor;
using UnityEditor.SceneManagement;

namespace Etru.EditorTools
{
    /// <summary>Builds the scenes of the game and puts them into the build in story order.</summary>
    public static class MissionScenes
    {
        internal const string MissionTexts = "Assets/Data/Localization/MissionTexts.asset";
        internal const string CleaningTexts = "Assets/Data/Localization/CleaningTexts.asset";

        [MenuItem("E.T.R.U/1. Create Mission Scenes", priority = 1)]
        public static void Create()
        {
            if (!SceneParts.CreateScene(PostOfficeBuilder.ScenePath, PostOfficeBuilder.Build)
                || !SceneParts.CreateScene(OfficeBuilder.ScenePath, OfficeBuilder.Build))
            {
                return;
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(OfficeBuilder.ScenePath, true),
                new EditorBuildSettingsScene(PostOfficeBuilder.ScenePath, true)
            };
            EditorSceneManager.OpenScene(OfficeBuilder.ScenePath);
        }
    }
}

using UnityEditor;

namespace Etru.EditorTools
{
    /// <summary>
    /// Builds a small room with one toilet, to try the cleaning without playing the mission.
    /// It is not part of the game build.
    /// </summary>
    public static class CleaningPrototypeBuilder
    {
        public const string ScenePath = "Assets/Scenes/CleaningPrototype.unity";

        [MenuItem("E.T.R.U/3. Create Cleaning Test Room", priority = 3)]
        public static void CreateScene() => SceneParts.CreateScene(ScenePath, () =>
        {
            RoomLightBuilder.Build();
            ToiletRoomBuilder.Build(doorWidth: 0f, doorHeight: 0f);
            SceneSystems systems = SceneSystems.Build("Assets/Data/Localization/CleaningTexts.asset");
            CleaningRigBuilder.Build(systems, ToiletJob.PostOffice);
        });
    }
}

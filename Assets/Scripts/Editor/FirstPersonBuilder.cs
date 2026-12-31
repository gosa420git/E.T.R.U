using Etru.Cleaning;
using Etru.Dialogues;
using Etru.Mission;
using Etru.UI;
using Etru.Walking;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>Gordan on foot and the display that belongs to him.</summary>
    internal static class FirstPersonBuilder
    {
        private const string BladderSettingsPath = "Assets/Data/Cleaning/BladderSettings.asset";
        internal const string HudSettingsPath = "Assets/Data/UI/HudSettings.asset";

        public static Walker BuildWalker(Vector3 position, float turn)
        {
            var player = new GameObject("Gordan On Foot", typeof(CharacterController), typeof(Walker));
            player.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, turn, 0f));

            var body = player.GetComponent<CharacterController>();
            body.height = 1.75f;
            body.radius = 0.28f;
            body.center = new Vector3(0f, 0.9f, 0f);
            body.stepOffset = 0.2f;

            // The same eye height as in the cleaning, so stepping up to the toilet does not jump.
            GameObject eyes = SceneParts.Child(
                "Eyes", player.transform, new Vector3(0f, 1.6f, 0f), typeof(Camera), typeof(AudioListener));
            eyes.tag = "MainCamera";
            var camera = eyes.GetComponent<Camera>();
            camera.fieldOfView = 62f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 50f;
            SceneParts.Belly(player.transform);

            var walker = player.GetComponent<Walker>();
            SceneParts.Assign(walker,
                ("settings", SceneParts.Load<WalkSettings>("Assets/Data/Walking/WalkSettings.asset")),
                ("eyes", camera));
            return walker;
        }

        public static FirstPersonPlay BuildPlay(GameObject mission, SceneSystems systems, Walker walker)
        {
            var play = mission.AddComponent<FirstPersonPlay>();
            SceneParts.Assign(play,
                ("missionSettings", SceneParts.Load<MissionSettings>("Assets/Data/Mission/MissionSettings.asset")),
                ("walkSettings", SceneParts.Load<WalkSettings>("Assets/Data/Walking/WalkSettings.asset")),
                ("dialogueSettings", LoadDialogue<DialogueSettings>("DialogueSettings")),
                ("input", systems.Input),
                ("pointerLock", systems.PointerLock),
                ("localizer", systems.Localizer),
                ("walker", walker),
                ("bladderSettings", SceneParts.Load<BladderSettings>(BladderSettingsPath)));
            return play;
        }

        /// <summary>The display of a scene on foot, and the money and the bladder that are always on the screen.</summary>
        /// <param name="startKey">Prefix of the localization keys of the screen before the first click.</param>
        /// <param name="cleaning">The cleaning of the scene, if it has one. Its bladder is shown while it runs.</param>
        public static MissionHud BuildHud(
            FirstPersonPlay play, SceneSystems systems, string startKey, CleaningSession cleaning = null)
        {
            // Below the start and pause screens and the inspector's paper.
            var hudSettings = SceneParts.Load<HudSettings>(HudSettingsPath);
            StatusHud status = SceneParts.Hud<StatusHud>("Status HUD", null, "Assets/UI/StatusHud.uxml", 0,
                ("bladder", SceneParts.Load<BladderSettings>(BladderSettingsPath)), ("localizer", systems.Localizer),
                ("hud", hudSettings));
            if (cleaning != null)
            {
                SceneParts.Assign(status, ("cleaning", cleaning));
            }

            var pauseSources = cleaning != null
                ? new MonoBehaviour[] { play, cleaning }
                : new MonoBehaviour[] { play };

            // The tips and questions: over every display of the scene and the whole map, below the pause menu.
            SceneParts.Hud<TutorialHud>("Tutorial HUD", null, "Assets/UI/TutorialHud.uxml", 8,
                ("sources", pauseSources), ("localizer", systems.Localizer), ("hud", hudSettings));

            // Above every other display of the scene, the inspector's paper included.
            SceneParts.Hud<PauseMenu>("Pause Menu", null, "Assets/UI/PauseMenu.uxml", 10,
                ("sources", pauseSources), ("pointerLock", systems.PointerLock), ("localizer", systems.Localizer),
                ("hud", hudSettings));

            return SceneParts.Hud<MissionHud>("Mission HUD", null, "Assets/UI/MissionHud.uxml", 1,
                ("play", play), ("input", systems.Input), ("localizer", systems.Localizer),
                ("startTitleKey", startKey + ".title"), ("startBodyKey", startKey + ".body"));
        }

        public static DialogueScript Dialogue(string name) => LoadDialogue<DialogueScript>(name);

        public static Interactable MakeInteractable(GameObject target, string promptKey, bool isAvailable)
        {
            var interactable = target.AddComponent<Interactable>();
            SceneParts.Assign(interactable, ("promptKey", promptKey), ("isAvailable", isAvailable));
            return interactable;
        }

        private static T LoadDialogue<T>(string name) where T : Object =>
            SceneParts.Load<T>($"Assets/Data/Dialogues/{name}.asset");
    }
}

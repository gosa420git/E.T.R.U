using Etru.UI;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>The first scene of the build: only a camera and the main menu.</summary>
    internal static class MainMenuBuilder
    {
        public const string ScenePath = "Assets/Scenes/MainMenu.unity";

        public static void Build()
        {
            var eyes = new GameObject("Menu Camera", typeof(Camera), typeof(AudioListener));
            eyes.tag = "MainCamera";
            var camera = eyes.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.09f, 0.18f, 0.26f);
            camera.cullingMask = 0;

            SceneSystems systems = SceneSystems.Build(SceneSystems.MenuTexts);
            SceneParts.Hud<MainMenu>("Main Menu", null, "Assets/UI/MainMenu.uxml", 0,
                ("localizer", systems.Localizer), ("input", systems.Input), ("pointerLock", systems.PointerLock),
                ("hud", SceneParts.Load<HudSettings>(FirstPersonBuilder.HudSettingsPath)));
        }
    }
}

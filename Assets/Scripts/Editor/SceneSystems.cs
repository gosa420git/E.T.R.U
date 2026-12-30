using System.Linq;
using Etru.Cleaning;
using Etru.Core;
using Etru.Localization;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Etru.EditorTools
{
    /// <summary>Input, mouse lock and texts. Every scene has exactly one of each.</summary>
    internal struct SceneSystems
    {
        public CleaningInput Input;
        public PointerLock PointerLock;
        public Localizer Localizer;

        /// <summary>The texts of the main menu and the pause menu are in every scene.</summary>
        internal const string MenuTexts = "Assets/Data/Localization/MenuTexts.asset";

        public static SceneSystems Build(params string[] textPaths)
        {
            var holder = new GameObject("Systems");
            var systems = new SceneSystems
            {
                Input = holder.AddComponent<CleaningInput>(),
                PointerLock = holder.AddComponent<PointerLock>(),
                Localizer = holder.AddComponent<Localizer>()
            };
            SceneParts.Assign(systems.Input,
                ("actions", SceneParts.Load<InputActionAsset>("Assets/Input/CleaningControls.inputactions")),
                ("lookSettings", SceneParts.Load<LookSettings>("Assets/Data/Cleaning/LookSettings.asset")));
            SceneParts.Assign(systems.Localizer,
                ("tables", textPaths.Append(MenuTexts).Distinct().Select(SceneParts.Load<LocalizationTable>).ToArray()));
            return systems;
        }
    }
}

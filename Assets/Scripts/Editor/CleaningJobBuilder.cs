using Etru.Cleaning;
using Etru.Mission;
using Etru.Mission.Report;
using Etru.UI;
using Etru.Walking;
using UnityEditor;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>Connects a cleaning rig to Gordan on foot and adds the inspector's paper.</summary>
    internal static class CleaningJobBuilder
    {
        /// <param name="mission">The object of the scene's mission. The job is added to it.</param>
        /// <param name="placeKey">Localization key of the place written on the inspector's paper.</param>
        /// <param name="cardKey">Prefix of the localization keys of the card after the paper.</param>
        /// <param name="isPaid">Gordan gets money for the job, by the inspector's verdict.</param>
        /// <param name="usesCarriedBladder">He cleans with the bladder he brought along, not with a full one.</param>
        public static CleaningJob Build(GameObject mission, FirstPersonPlay play, SceneSystems systems, Walker walker,
            CleaningRig cleaning, string placeKey, string cardKey, bool isPaid = true, bool usesCarriedBladder = false,
            bool endsWithCard = false, string[] cleaningTips = null)
        {
            // The door he came in through: right behind where he starts, facing the same way.
            Transform start = walker.transform;
            GameObject exit = SceneParts.Child("Way Out", null, start.position - start.forward * 0.7f + Vector3.up * 1.1f,
                typeof(BoxCollider));
            exit.transform.rotation = start.rotation;
            exit.GetComponent<BoxCollider>().size = new Vector3(1.6f, 2.2f, 0.3f);

            // The job switches it on when he stands at the toilet.
            cleaning.Root.SetActive(false);

            var job = mission.AddComponent<CleaningJob>();
            SceneParts.Assign(job,
                ("missionSettings", SceneParts.Load<MissionSettings>("Assets/Data/Mission/MissionSettings.asset")),
                ("reportSettings", SceneParts.Load<ReportSettings>("Assets/Data/Mission/ReportSettings.asset")),
                ("isPaid", isPaid),
                ("usesCarriedBladder", usesCarriedBladder),
                ("endsWithCard", endsWithCard),
                ("bladderSettings", SceneParts.Load<BladderSettings>("Assets/Data/Cleaning/BladderSettings.asset")),
                ("exit", FirstPersonBuilder.MakeInteractable(exit, "use.goOut", isAvailable: false)),
                ("placeKey", placeKey),
                ("cardTitleKey", cardKey + ".title"),
                ("cardBodyKey", cardKey + ".body"),
                ("play", play),
                ("input", systems.Input),
                ("pointerLock", systems.PointerLock),
                ("walker", walker),
                ("toilet", FirstPersonBuilder.MakeInteractable(cleaning.Toilet, "use.toilet", isAvailable: false)),
                ("cleaningRoot", cleaning.Root),
                ("cleaningHud", cleaning.Hud),
                ("session", cleaning.Session),
                ("cleaningPlace", cleaning.Player),
                ("cleaningView", cleaning.View));

            if (cleaningTips is { Length: > 0 })
            {
                SetTips(job, cleaningTips);
            }

            SceneParts.Hud<InspectionReportView>("Inspection Report", null, "Assets/UI/InspectionReport.uxml", 2,
                ("job", job), ("input", systems.Input), ("localizer", systems.Localizer));
            return job;
        }

        private static void SetTips(CleaningJob job, string[] tips)
        {
            var serialized = new SerializedObject(job);
            SerializedProperty list = serialized.FindProperty("cleaningTips");
            list.arraySize = tips.Length;
            for (int i = 0; i < tips.Length; i++)
            {
                list.GetArrayElementAtIndex(i).stringValue = tips[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

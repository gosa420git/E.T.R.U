using Etru.Mission;
using Etru.Mission.Report;
using Etru.UI;
using Etru.Walking;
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
            CleaningRig cleaning, string placeKey, string cardKey, bool isPaid = true, bool usesCarriedBladder = false)
        {
            // The job switches it on when he stands at the toilet.
            cleaning.Root.SetActive(false);

            var job = mission.AddComponent<CleaningJob>();
            SceneParts.Assign(job,
                ("missionSettings", SceneParts.Load<MissionSettings>("Assets/Data/Mission/MissionSettings.asset")),
                ("reportSettings", SceneParts.Load<ReportSettings>("Assets/Data/Mission/ReportSettings.asset")),
                ("isPaid", isPaid),
                ("usesCarriedBladder", usesCarriedBladder),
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

            SceneParts.Hud<InspectionReportView>("Inspection Report", null, "Assets/UI/InspectionReport.uxml", 2,
                ("job", job), ("input", systems.Input), ("localizer", systems.Localizer));
            return job;
        }
    }
}

using Etru.Cleaning;
using Etru.Core;
using Etru.Dialogues;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// The second job: the women's toilet at the back of the raft. The guests have a good evening and only the
    /// bartender talks to Gordan. One of the guests is the woman who comes in when the time of the job runs out
    /// (<see cref="BargeIn"/>). After the job Gordan goes home to sleep, and the next morning starts in the office.
    /// </summary>
    public sealed class RaftMission : MonoBehaviour
    {
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private CleaningJob job;
        [Tooltip("The night at home fills his bladder again for the next morning.")]
        [SerializeField] private BladderSettings bladderSettings;
        [SerializeField] private Interactable bartender;
        [SerializeField] private Interactable toiletDoor;
        [SerializeField] private SwingDoor toiletDoorHinge;
        [SerializeField] private DialogueScript arrival;
        [SerializeField] private DialogueScript bartenderTalk;

        private void OnEnable() => play.Used += OnUsed;

        private void OnDisable() => play.Used -= OnUsed;

        private void Start()
        {
            if (job.WasRestartedAtToilet)
            {
                job.StartAtToilet();
                return;
            }

            play.Dialogue.Play(arrival.Lines);
            play.ObjectiveKey = "objective.raftToilet";
        }

        private void Update()
        {
            if (!play.Tick(Time.deltaTime))
            {
                return;
            }

            if (job.IsDone)
            {
                // He drives home to his house on the roundabout; the night passes there, and in the morning
                // he starts at his door with a full bladder and drives to the boss's office.
                Journey.BladderMl = bladderSettings.StartMl;
                Journey.Current = Journey.Leg.ToOffice;
                GameScenes.Continue(GameScenes.City, pointerLock);
                return;
            }

            job.Tick(Time.deltaTime);
        }

        private void OnUsed(Interactable thing)
        {
            if (thing == bartender)
            {
                play.Dialogue.Play(bartenderTalk.Lines);
            }
            else if (thing == toiletDoor)
            {
                // The door opens and closes as often as he likes; inside he can shut it behind him.
                toiletDoorHinge.Toggle();
                job.Toilet.IsAvailable = true;
            }
            else if (thing == job.Toilet)
            {
                toiletDoorHinge.Close();
                job.WalkUp();
            }
        }
    }
}

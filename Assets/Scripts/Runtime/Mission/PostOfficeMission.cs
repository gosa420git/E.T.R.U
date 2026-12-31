using Etru.Core;
using Etru.Dialogues;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>The first job: find the toilet at the end of the hall, clean it, get the inspector's paper, then off to the pub.</summary>
    public sealed class PostOfficeMission : MonoBehaviour
    {
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private CleaningJob job;
        [SerializeField] private Interactable clerk;
        [SerializeField] private Interactable toiletDoor;
        [SerializeField] private SwingDoor toiletDoorHinge;
        [SerializeField] private DialogueScript arrival;
        [SerializeField] private DialogueScript clerkTalk;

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
            play.ObjectiveKey = "objective.toilet";
        }

        private void Update()
        {
            if (!play.Tick(Time.deltaTime))
            {
                return;
            }

            if (job.IsDone)
            {
                Journey.Current = Journey.Leg.ToPub;
                GameScenes.Continue(GameScenes.City, pointerLock);
                return;
            }

            job.Tick(Time.deltaTime);
        }

        private void OnUsed(Interactable thing)
        {
            if (thing == clerk)
            {
                play.Dialogue.Play(clerkTalk.Lines);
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

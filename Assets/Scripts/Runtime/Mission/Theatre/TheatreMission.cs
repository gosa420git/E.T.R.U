using Etru.Cleaning;
using Etru.Core;
using Etru.Dialogues;
using Etru.Tutorial;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// The third job and the end of the prologue: the toilet next to the hall of the theatre, during the play.
    /// Gordan comes in through the foyer, the usher asks him to be quiet, and he cleans with a belly full of burrito
    /// (<see cref="TheatreNoise"/>). The card after the inspector's paper ends the prologue, and a click starts the
    /// game again from the office.
    /// </summary>
    public sealed class TheatreMission : MonoBehaviour
    {
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private CleaningJob job;
        [SerializeField] private BladderSettings bladderSettings;
        [SerializeField] private Interactable usher;
        [SerializeField] private Interactable toiletDoor;
        [SerializeField] private SwingDoor toiletDoorHinge;
        [SerializeField] private DialogueScript arrival;
        [SerializeField] private DialogueScript usherTalk;

        private void OnEnable() => play.Used += OnUsed;

        private void OnDisable() => play.Used -= OnUsed;

        private void Start()
        {
            // A whole job: nothing between the morning and the theatre fills his bladder yet, so it starts full here.
            Journey.BladderMl = bladderSettings.StartMl;
            Tips.Raise(Tips.Fart);
            if (job.WasRestartedAtToilet)
            {
                job.StartAtToilet();
                return;
            }

            play.Dialogue.Play(arrival.Lines);
            play.ObjectiveKey = "objective.theatreToilet";
        }

        private void Update()
        {
            if (!play.Tick(Time.deltaTime))
            {
                return;
            }

            if (job.IsDone)
            {
                EndPrologue();
                return;
            }

            job.Tick(Time.deltaTime);
        }

        /// <summary>
        /// The bow on the stage with the actors comes here later, as a cinematic before the card. For now the card
        /// that ends the prologue is the last thing, and the game starts again from the office.
        /// </summary>
        private void EndPrologue()
        {
            Journey.Reset();
            GameScenes.Continue(GameScenes.Office, pointerLock);
        }

        private void OnUsed(Interactable thing)
        {
            if (thing == usher)
            {
                play.Dialogue.Play(usherTalk.Lines);
            }
            else if (thing == toiletDoor)
            {
                toiletDoorHinge.Open();
                toiletDoor.IsAvailable = false;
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

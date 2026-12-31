using Etru.Core;
using Etru.Dialogues;
using Etru.Tutorial;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// The morning before the theatre: Gordan comes into the office and finds that the boss has used the
    /// toilet in the room again and left it for him. He cleans it, and then he goes out to the food stand in front of
    /// the office, because he has not eaten yet and the theatre waits.
    /// </summary>
    public sealed class BossToiletMission : MonoBehaviour
    {
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private CleaningJob job;
        [SerializeField] private DialogueScript arrival;

        private bool _isArriving;

        private void OnEnable() => play.Used += OnUsed;

        private void OnDisable() => play.Used -= OnUsed;

        private void Start()
        {
            // The boss's own mess: darker, older and harder to wash off than anything before.
            Tips.Raise(Tips.Boss);
            if (job.WasRestartedAtToilet)
            {
                job.StartAtToilet();
                return;
            }

            play.Dialogue.Play(arrival.Lines);
            _isArriving = true;
        }

        private void Update()
        {
            if (!play.Tick(Time.deltaTime))
            {
                return;
            }

            if (job.IsDone)
            {
                Journey.Current = Journey.Leg.ToTheatre;
                GameScenes.Continue(GameScenes.City, pointerLock);
                return;
            }

            if (_isArriving && !play.Dialogue.IsPlaying)
            {
                _isArriving = false;
                job.Toilet.IsAvailable = true;
                play.ObjectiveKey = "objective.bossToilet";
            }

            job.Tick(Time.deltaTime);
        }

        private void OnUsed(Interactable thing)
        {
            if (thing == job.Toilet)
            {
                job.WalkUp();
            }
        }
    }
}

using Etru.Core;
using Etru.Dialogues;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// The morning before the theatre: Gordan comes into the office and finds that the boss has used the
    /// toilet in the room again and left it for him. He cleans it before he goes on.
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
                // The theatre is not built yet, so the demo starts again with the first morning.
                GameScenes.Continue(GameScenes.Office, pointerLock);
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

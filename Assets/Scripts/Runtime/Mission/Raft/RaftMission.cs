using Etru.Cleaning;
using Etru.Core;
using Etru.Dialogues;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// The second job: the women's toilet at the back of the raft. A woman waits in front of it, and she gives him
    /// as long as the time limit of the job. Then she comes in (<see cref="BargeIn"/>). After the job Gordan goes home
    /// to sleep, and the next morning starts in the office.
    /// </summary>
    public sealed class RaftMission : MonoBehaviour
    {
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private CleaningJob job;
        [Tooltip("The night at home fills his bladder again for the next morning.")]
        [SerializeField] private BladderSettings bladderSettings;
        [SerializeField] private Interactable woman;
        [SerializeField] private Interactable toiletDoor;
        [SerializeField] private SwingDoor toiletDoorHinge;
        [SerializeField] private DialogueScript arrival;
        [SerializeField] private DialogueScript womanTalk;

        private bool _hasHeardWoman;
        private bool _isToiletWaiting;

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
                // The house (gajba) is not built yet, so the night passes on the card and the morning comes next.
                Journey.BladderMl = bladderSettings.StartMl;
                GameScenes.Continue(GameScenes.BossToilet, pointerLock);
                return;
            }

            // He goes in only after she has said how long he has.
            if (_isToiletWaiting && !play.Dialogue.IsPlaying)
            {
                _isToiletWaiting = false;
                job.Toilet.IsAvailable = true;
            }

            job.Tick(Time.deltaTime);
        }

        private void OnUsed(Interactable thing)
        {
            if (thing == woman)
            {
                TalkToWoman();
            }
            else if (thing == toiletDoor)
            {
                // She tells him how long he has, whether he asked or not.
                if (!_hasHeardWoman)
                {
                    TalkToWoman();
                }

                toiletDoorHinge.Open();
                toiletDoor.IsAvailable = false;
                _isToiletWaiting = true;
            }
            else if (thing == job.Toilet)
            {
                toiletDoorHinge.Close();
                job.WalkUp();
            }
        }

        private void TalkToWoman()
        {
            _hasHeardWoman = true;
            play.Dialogue.Play(womanTalk.Lines);
        }
    }
}

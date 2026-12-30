using Etru.Cleaning;
using Etru.Dialogues;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// Somebody opens the door of the toilet in the middle of a job. Gordan turns his head, they exchange a few lines,
    /// and then the visitor slams the door and he goes on cleaning, or throws him out and the job ends.
    /// On the raft a woman comes in when the time runs out (late); in the theatre the usher comes when the audience
    /// has heard him once too often (thrown out).
    /// </summary>
    public sealed class BargeIn : MonoBehaviour
    {
        private enum Stage
        {
            Waiting,
            TurningAway,
            AtDoor,
            Talking,
            TurningBack,
            Done
        }

        [SerializeField] private BargeInSettings settings;
        [SerializeField] private CleaningSession session;
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private CleaningInput input;
        [SerializeField] private DialogueScript lines;
        [SerializeField] private SwingDoor door;
        [Tooltip("Comes in by itself when the time of the job runs out (the raft). Otherwise somebody calls ComeIn.")]
        [SerializeField] private bool comesWhenTimeRunsOut = true;
        [Tooltip("After the lines the job ends: he is thrown out (the theatre). Otherwise the door closes and he goes on.")]
        [SerializeField] private bool throwsHimOut;

        [Header("The woman")]
        [SerializeField] private Transform woman;
        [Tooltip("Where she stands in the open door.")]
        [SerializeField] private Transform doorway;
        [Tooltip("Height of her face above her feet, where Gordan looks.")]
        [SerializeField] private float faceHeight = 1.5f;

        [Header("Cameras")]
        [SerializeField] private Camera cleaningView;
        [Tooltip("Off until she comes in. It turns from the toilet to her and back.")]
        [SerializeField] private Camera lookBack;

        private Stage _stage;
        private float _time;
        private Quaternion _toilet;
        private Quaternion _door;

        /// <summary>The visitor is in the door, and the display shows the lines and the lost points.</summary>
        public bool IsShowing => _stage is Stage.TurningAway or Stage.AtDoor or Stage.Talking or Stage.TurningBack;

        /// <summary>The points this visit costs, as the inspector will write them down.</summary>
        public int PenaltyPoints => throwsHimOut ? session.Score.EjectPenalty : session.Score.LatePenalty;

        private void OnEnable() => session.TimeRanOut += OnTimeRanOut;

        private void OnDisable() => session.TimeRanOut -= OnTimeRanOut;

        private void OnTimeRanOut()
        {
            if (comesWhenTimeRunsOut)
            {
                ComeIn();
            }
        }

        /// <summary>Opens the door: the stream dies down and Gordan turns to the visitor.</summary>
        public void ComeIn()
        {
            if (_stage != Stage.Waiting)
            {
                return;
            }

            session.IsInterrupted = true;
            woman.SetPositionAndRotation(doorway.position, doorway.rotation);
            woman.gameObject.SetActive(true);
            door.Open();

            Transform view = cleaningView.transform;
            lookBack.transform.SetPositionAndRotation(view.position, view.rotation);
            _toilet = view.rotation;
            _door = Quaternion.LookRotation(woman.position + Vector3.up * faceHeight - view.position);
            cleaningView.enabled = false;
            lookBack.enabled = true;
            Begin(Stage.TurningAway);
        }

        private void Update()
        {
            // Pause stops the scene here too.
            if (!IsShowing || session.State != CleaningState.Playing)
            {
                return;
            }

            _time += Time.deltaTime;
            switch (_stage)
            {
                case Stage.TurningAway:
                    Turn(_toilet, _door);
                    if (_time >= settings.TurnSeconds)
                    {
                        Begin(Stage.AtDoor);
                    }

                    break;
                case Stage.AtDoor when _time >= settings.DoorSeconds:
                    play.Dialogue.Play(lines.Lines);
                    Begin(Stage.Talking);
                    break;
                case Stage.Talking:
                    Talk();
                    break;
                case Stage.TurningBack:
                    Turn(_door, _toilet);
                    if (_time >= settings.TurnSeconds)
                    {
                        Finish();
                    }

                    break;
            }
        }

        private void Talk()
        {
            if (input.ClickPressed)
            {
                play.Dialogue.Skip();
            }

            play.Dialogue.Tick(Time.deltaTime);
            if (play.Dialogue.IsPlaying)
            {
                return;
            }

            if (throwsHimOut)
            {
                // He stays turned to the door while the inspector writes it all down.
                session.IsInterrupted = false;
                session.Eject();
                Begin(Stage.Done);
                return;
            }

            // She slams the door and goes back to her evening.
            woman.gameObject.SetActive(false);
            door.Close();
            Begin(Stage.TurningBack);
        }

        private void Turn(Quaternion from, Quaternion to)
        {
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_time / settings.TurnSeconds));
            lookBack.transform.rotation = Quaternion.Slerp(from, to, t);
        }

        private void Finish()
        {
            lookBack.enabled = false;
            cleaningView.enabled = true;
            session.IsInterrupted = false;
            Begin(Stage.Done);
        }

        private void Begin(Stage stage)
        {
            _stage = stage;
            _time = 0f;
        }
    }
}

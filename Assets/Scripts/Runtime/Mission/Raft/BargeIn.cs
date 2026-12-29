using Etru.Cleaning;
using Etru.Dialogues;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// When the time of the raft job runs out, the woman who has been waiting outside opens the door and screams.
    /// Gordan turns his head to her, they exchange a few lines, she slams the door and he goes on cleaning, late.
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

        /// <summary>She is in the door, and the display shows the lines and the lost points.</summary>
        public bool IsShowing => _stage is Stage.TurningAway or Stage.AtDoor or Stage.Talking or Stage.TurningBack;

        private void OnEnable() => session.TimeRanOut += OnTimeRanOut;

        private void OnDisable() => session.TimeRanOut -= OnTimeRanOut;

        private void OnTimeRanOut()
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

            // She slams the door and goes to complain at the bar.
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

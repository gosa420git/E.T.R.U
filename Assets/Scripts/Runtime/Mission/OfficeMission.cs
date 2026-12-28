using Etru.Core;
using Etru.Dialogues;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// The office before the post office job: Gordan introduces himself, the phones on both desks ring at once,
    /// he answers one of them and leaves.
    /// </summary>
    public sealed class OfficeMission : MonoBehaviour
    {
        private enum Stage
        {
            Intro,
            Ringing,
            Call,
            ReadyToLeave,
            Leaving
        }

        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private PointerLock pointerLock;
        [Tooltip("The phones of the office. They share one line, so they ring together.")]
        [SerializeField] private Phone[] phones;
        [SerializeField] private Interactable exit;
        [SerializeField] private DialogueScript intro;
        [SerializeField] private DialogueScript call;

        private Stage _stage;
        private Phone _answered;

        /// <summary>A phone makes noise right now. They ring together, so the first one tells.</summary>
        public bool IsPhoneRinging => phones[0].IsRinging;

        private void OnEnable() => play.Used += OnUsed;

        private void OnDisable() => play.Used -= OnUsed;

        private void Start() => play.Dialogue.Play(intro.Lines);

        private void Update()
        {
            if (!play.Tick(Time.deltaTime))
            {
                return;
            }

            foreach (Phone phone in phones)
            {
                phone.Tick(Time.deltaTime);
            }

            switch (_stage)
            {
                case Stage.Intro when !play.Dialogue.IsPlaying:
                    foreach (Phone phone in phones)
                    {
                        phone.StartRinging();
                    }

                    play.ObjectiveKey = "objective.phone";
                    _stage = Stage.Ringing;
                    break;
                case Stage.Call when !play.Dialogue.IsPlaying:
                    _answered.HangUp();
                    exit.IsAvailable = true;
                    play.CanWalk = true;
                    play.ObjectiveKey = "objective.leave";
                    _stage = Stage.ReadyToLeave;
                    break;
                case Stage.Leaving when play.Fade.IsDark:
                    GameScenes.Continue(GameScenes.City, pointerLock);
                    break;
            }
        }

        private void OnUsed(Interactable thing)
        {
            if (_stage == Stage.Ringing && thing.TryGetComponent(out Phone answered))
            {
                foreach (Phone phone in phones)
                {
                    phone.StopRinging();
                }

                answered.PickUp();
                _answered = answered;
                play.CanWalk = false;
                play.ObjectiveKey = null;
                play.Dialogue.Play(call.Lines);
                _stage = Stage.Call;
            }
            else if (_stage == Stage.ReadyToLeave && thing == exit)
            {
                play.CanWalk = false;
                play.Fade.GoDark();
                _stage = Stage.Leaving;
            }
        }
    }
}

using Etru.Core;
using Etru.Dialogues;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>The office before the post office job: Gordan introduces himself, the phone rings, he leaves.</summary>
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
        [SerializeField] private Phone phone;
        [SerializeField] private Interactable exit;
        [SerializeField] private DialogueScript intro;
        [SerializeField] private DialogueScript call;

        private Stage _stage;

        /// <summary>The phone makes noise right now.</summary>
        public bool IsPhoneRinging => phone.IsRinging;

        private void OnEnable() => play.Used += OnUsed;

        private void OnDisable() => play.Used -= OnUsed;

        private void Start() => play.Dialogue.Play(intro.Lines);

        private void Update()
        {
            if (!play.Tick(Time.deltaTime))
            {
                return;
            }

            phone.Tick(Time.deltaTime);
            switch (_stage)
            {
                case Stage.Intro when !play.Dialogue.IsPlaying:
                    phone.StartRinging();
                    play.ObjectiveKey = "objective.phone";
                    _stage = Stage.Ringing;
                    break;
                case Stage.Call when !play.Dialogue.IsPlaying:
                    phone.HangUp();
                    exit.IsAvailable = true;
                    play.CanWalk = true;
                    play.ObjectiveKey = "objective.leave";
                    _stage = Stage.ReadyToLeave;
                    break;
                case Stage.Leaving when play.Fade.IsDark:
                    PostOfficeStart.Current = PostOfficeStart.Place.Entrance;
                    GameScenes.Continue(GameScenes.PostOffice, pointerLock);
                    break;
            }
        }

        private void OnUsed(Interactable thing)
        {
            if (_stage == Stage.Ringing && thing.gameObject == phone.gameObject)
            {
                phone.PickUp();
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

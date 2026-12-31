using System;
using Etru.Cleaning;
using Etru.Core;
using Etru.Dialogues;
using Etru.Localization;
using Etru.Tutorial;
using Etru.Walking;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// What every scene on foot has in common: starting with a click, pause, walking, using things,
    /// subtitles and fades. The mission of the scene calls <see cref="Tick"/> and decides what happens.
    /// </summary>
    public sealed class FirstPersonPlay : MonoBehaviour, IPauseSource
    {
        [Header("Settings")]
        [SerializeField] private MissionSettings missionSettings;
        [SerializeField] private WalkSettings walkSettings;
        [SerializeField] private DialogueSettings dialogueSettings;
        [Tooltip("How full the bladder is when the game starts in this scene.")]
        [SerializeField] private BladderSettings bladderSettings;

        [Header("Parts")]
        [SerializeField] private CleaningInput input;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private Localizer localizer;
        [SerializeField] private Walker walker;

        private InteractionProbe _probe;
        private bool _hasRaisedStartTips;
        private bool _hasRaisedTasksTip;
        private bool _hasRaisedUseTip;

        /// <summary>The player used the thing he was looking at.</summary>
        public event Action<Interactable> Used;

        /// <summary>The player pressed the use key while he looked at nothing and <see cref="HintKey"/> was set.</summary>
        public event Action HintUsed;

        public PlayState State { get; private set; } = PlayState.WaitingForClick;
        public DialoguePlayer Dialogue { get; private set; }
        public Fade Fade { get; private set; }

        /// <summary>The thing the player can use right now, or null.</summary>
        public Interactable Focus { get; private set; }

        /// <summary>Localization key of what to do next, or null.</summary>
        public string ObjectiveKey { get; set; }

        /// <summary>Localization key of what the use key does when he looks at nothing, or null.</summary>
        public string HintKey { get; set; }

        /// <summary>Localization key of what the use key does right now, or null.</summary>
        public string PromptKey => Focus != null ? Focus.PromptKey : HintKey;

        /// <summary>Off while something else, such as the van, carries him. Pause and dialogues go on.</summary>
        public bool IsOnFoot { get; set; } = true;

        /// <summary>Off while Gordan has to stand still. He can always look around.</summary>
        public bool CanWalk { get; set; } = true;

        private void Awake()
        {
            string scene = gameObject.scene.name;
            if (Journey.EnterScene(scene, bladderSettings.StartMl))
            {
                CheckpointStore.Save(Journey.Snapshot(scene));
            }

            _probe = new InteractionProbe(walkSettings.Interaction, walker.transform);
            Fade = new Fade(missionSettings.FadeSeconds);
            Dialogue = new DialoguePlayer(dialogueSettings.Pace, localizer.Get);
        }

        public bool IsPaused => State == PlayState.Paused;

        public bool IsPlaying => State == PlayState.Playing;

        /// <summary>
        /// He got the controls back after a job and waits for the click that gives the mouse again. The display then
        /// says so instead of showing the start screen of the scene.
        /// </summary>
        public bool IsBackFromJob { get; private set; }

        /// <summary>The pause menu's Continue. Play goes on once the mouse is ours again.</summary>
        public void Resume()
        {
            if (State == PlayState.Paused)
            {
                pointerLock.Request();
            }
        }

        private void OnEnable() => pointerLock.Lost += Pause;

        private void OnDisable() => pointerLock.Lost -= Pause;

        /// <summary>Runs one frame. Returns true if the mission should go on in this frame.</summary>
        public bool Tick(float deltaTime)
        {
            Fade.Tick(deltaTime);
            if (State == PlayState.HandedOver)
            {
                return true;
            }

            if (input.RestartPressed)
            {
                SceneManager.LoadScene(gameObject.scene.buildIndex);
                return false;
            }

            if (State != PlayState.Playing)
            {
                UpdateWaiting();
                return false;
            }

            if (input.PausePressed || input.BackPressed)
            {
                Pause();
                return false;
            }

            // M opens the whole map where the scene has one; the game waits under it like under the pause menu.
            if (input.MapPressed && MapScreen.Current != null)
            {
                Pause();
                MapScreen.Current.Open();
                return false;
            }

            RaiseTips();

            UpdatePlaying(deltaTime);
            return true;
        }

        /// <summary>After the cleaning: walking again from where he stood, without the start screen.</summary>
        public void TakeBack()
        {
            IsBackFromJob = true;
            CanWalk = true;
            State = PlayState.WaitingForClick;
            pointerLock.Request();
        }

        /// <summary>Stops walking and leaves the mouse to another part, until <see cref="TakeBack"/>.</summary>
        public void HandOver()
        {
            Focus = null;
            ObjectiveKey = null;
            State = PlayState.HandedOver;
        }

        /// <summary>
        /// A browser can refuse the mouse for a moment after Esc, so every click asks again. During the pause a click
        /// belongs to the pause menu, and only P or its Continue button go back to playing.
        /// </summary>
        private void UpdateWaiting()
        {
            if (pointerLock.IsLocked)
            {
                MapScreen.Current?.Close();
                State = PlayState.Playing;
            }
            else if (State == PlayState.Paused && MapScreen.Current is { IsOpen: true } map)
            {
                // M or P closes the map and goes on playing.
                if (input.MapPressed || input.PausePressed)
                {
                    map.Close();
                    pointerLock.Request();
                }
            }
            else if (State == PlayState.Paused ? input.PausePressed : input.ClickPressed)
            {
                pointerLock.Request();
            }
        }

        private void UpdatePlaying(float deltaTime)
        {
            if (input.ClickPressed)
            {
                Dialogue.Skip();
            }

            Dialogue.Tick(deltaTime);
            if (!IsOnFoot)
            {
                LoseFocus();
                return;
            }

            walker.Tick(CanWalk ? input.Move : Vector2.zero, input.ReadLook(deltaTime), deltaTime);

            if (!CanWalk)
            {
                LoseFocus();
                return;
            }

            Focus = _probe.Find(walker.Eyes, deltaTime);
            if (!input.InteractPressed)
            {
                return;
            }

            if (Focus != null)
            {
                Used?.Invoke(Focus);
            }
            else if (HintKey != null)
            {
                HintUsed?.Invoke();
            }
        }

        /// <summary>The first tips of the prologue, each the first time its thing shows up.</summary>
        private void RaiseTips()
        {
            if (!_hasRaisedStartTips)
            {
                _hasRaisedStartTips = true;
                Tips.Raise(Tips.Walk);
                Tips.Raise(Tips.Bladder);
            }

            if (!_hasRaisedTasksTip && ObjectiveKey != null)
            {
                _hasRaisedTasksTip = true;
                Tips.Raise(Tips.Tasks);
            }

            if (!_hasRaisedUseTip && Focus != null)
            {
                _hasRaisedUseTip = true;
                Tips.Raise(Tips.Use);
            }
        }

        private void LoseFocus()
        {
            Focus = null;
            _probe.Forget();
        }

        public void Pause()
        {
            if (State == PlayState.Playing)
            {
                State = PlayState.Paused;
                pointerLock.Release();
            }
        }
    }
}

using Etru.Cleaning;
using Etru.Core;
using Etru.Localization;
using Etru.Mission;
using Etru.Tutorial;
using UnityEngine.UIElements;
using UnityEngine;

namespace Etru.UI
{
    /// <summary>
    /// The first screen of the game: New game, Continue from the last checkpoint, the language and Quit.
    /// Its click also gives the game the mouse, so the office starts without another click.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class MainMenu : MonoBehaviour
    {
        [SerializeField] private Localizer localizer;
        [SerializeField] private CleaningInput input;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private HudSettings hud;

        private Label _title;
        private Label _subtitle;
        private Label _tagline;
        private Button _newGame;
        private Button _continue;
        private Label _continuePlace;
        private Button _language;
        private Button _quit;
        private Label _hint;
        private Checkpoint _checkpoint;
        private bool _canContinue;
        private bool _isLeaving;

        private static bool CanQuit => Application.platform != RuntimePlatform.WebGLPlayer;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _title = root.Q<Label>("title");
            _subtitle = root.Q<Label>("subtitle");
            _tagline = root.Q<Label>("tagline");
            _newGame = root.Q<Button>("new-game");
            _continue = root.Q<Button>("continue");
            _continuePlace = root.Q<Label>("continue-place");
            _language = root.Q<Button>("language");
            _quit = root.Q<Button>("quit");
            _hint = root.Q<Label>("hint");
            if (hud != null)
            {
                _title.style.color = hud.Accent;
            }

            MenuButtons.OnPress(_newGame, StartNewGame);
            MenuButtons.OnPress(_continue, ContinueGame);
            _language.clicked += localizer.Toggle;
            _quit.clicked += Quit;
            localizer.LanguageChanged += RefreshTexts;

            _canContinue = CheckpointStore.TryLoad(out _checkpoint)
                && Application.CanStreamedLevelBeLoaded(_checkpoint.Scene);
            MenuButtons.Show(_continue, _canContinue);
            MenuButtons.Show(_continuePlace, _canContinue);
            // A browser game cannot close its tab.
            MenuButtons.Show(_quit, CanQuit);
            RefreshTexts();
        }

        private void Start()
        {
            // The pause menu stops the clock, and the mouse must be free for the buttons.
            Time.timeScale = 1f;
            AudioListener.pause = false;
            pointerLock.Release();
        }

        private void OnDisable()
        {
            _language.clicked -= localizer.Toggle;
            _quit.clicked -= Quit;
            localizer.LanguageChanged -= RefreshTexts;
        }

        private void Update()
        {
            if (input.LanguagePressed)
            {
                localizer.Toggle();
            }
        }

        private void StartNewGame()
        {
            if (!Leave())
            {
                return;
            }

            CheckpointStore.Clear();
            Tips.StartOver();
            Journey.Reset();
            GameScenes.Continue(GameScenes.Office, pointerLock);
        }

        private void ContinueGame()
        {
            if (!_canContinue || !Leave())
            {
                return;
            }

            Journey.Resume(_checkpoint);
            GameScenes.Continue(_checkpoint.Scene, pointerLock);
        }

        /// <summary>Asks for the mouse during the click, so the next scene starts at once.</summary>
        private bool Leave()
        {
            if (_isLeaving)
            {
                return false;
            }

            _isLeaving = true;
            pointerLock.Request();
            return true;
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void RefreshTexts()
        {
            _title.text = localizer.Get("menu.title");
            _subtitle.text = localizer.Get("menu.subtitle");
            _tagline.text = localizer.Get("menu.tagline");
            _newGame.text = localizer.Get("menu.newGame");
            _continue.text = localizer.Get("menu.continue");
            _continuePlace.text = _canContinue
                ? localizer.Format("menu.continuePlace", localizer.Get("menu.place." + _checkpoint.Scene))
                : string.Empty;
            _language.text = localizer.Get("menu.language");
            _quit.text = localizer.Get("menu.quit");
            _hint.text = localizer.Get("menu.hint");
        }
    }
}

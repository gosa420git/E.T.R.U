using System;
using Etru.Core;
using Etru.Localization;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// The pause menu of every scene: Continue, Restart mission and Main menu. It shows while walking or the
    /// cleaning is paused (P, Esc or the browser taking the mouse back) and stops the clock and the sound until then.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class PauseMenu : MonoBehaviour
    {
        [Tooltip("The parts that can be paused: FirstPersonPlay and, in a scene with a toilet, its CleaningSession.")]
        [SerializeField] private MonoBehaviour[] sources = Array.Empty<MonoBehaviour>();
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private Localizer localizer;
        [SerializeField] private HudSettings hud;

        private VisualElement _screen;
        private Label _title;
        private Button _resume;
        private Button _restart;
        private Button _mainMenu;
        private Label _hint;
        private bool _isShown;
        private bool _isLeaving;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _screen = root.Q("pause");
            _title = root.Q<Label>("title");
            _resume = root.Q<Button>("resume");
            _restart = root.Q<Button>("restart");
            _mainMenu = root.Q<Button>("main-menu");
            _hint = root.Q<Label>("hint");
            if (hud != null)
            {
                _title.style.color = hud.Accent;
            }

            MenuButtons.OnPress(_resume, Resume);
            _restart.clicked += Restart;
            _mainMenu.clicked += ToMainMenu;
            localizer.LanguageChanged += RefreshTexts;
            RefreshTexts();
            Show(false);
        }

        private void OnDisable()
        {
            localizer.LanguageChanged -= RefreshTexts;
            _restart.clicked -= Restart;
            _mainMenu.clicked -= ToMainMenu;
            Freeze(false);
        }

        private void LateUpdate()
        {
            bool isPaused = FindPaused() != null;
            if (isPaused != _isShown)
            {
                Show(isPaused);
            }
        }

        private IPauseSource FindPaused()
        {
            foreach (MonoBehaviour behaviour in sources)
            {
                if (behaviour != null && behaviour.isActiveAndEnabled && behaviour is IPauseSource { IsPaused: true } source)
                {
                    return source;
                }
            }

            return null;
        }

        private void Show(bool isShown)
        {
            _isShown = isShown;
            MenuButtons.Show(_screen, isShown);
            Freeze(isShown);
        }

        /// <summary>Nothing moves or sounds while the menu is up. Dialogues and timers wait too.</summary>
        private static void Freeze(bool isFrozen)
        {
            Time.timeScale = isFrozen ? 0f : 1f;
            AudioListener.pause = isFrozen;
        }

        private void Resume() => FindPaused()?.Resume();

        private void Restart()
        {
            if (Leave())
            {
                GameScenes.RestartMission(pointerLock);
            }
        }

        private void ToMainMenu()
        {
            if (Leave())
            {
                GameScenes.ToMainMenu(pointerLock);
            }
        }

        /// <summary>A second press before the next scene has loaded does nothing.</summary>
        private bool Leave()
        {
            if (_isLeaving)
            {
                return false;
            }

            _isLeaving = true;
            Freeze(false);
            return true;
        }

        private void RefreshTexts()
        {
            _title.text = localizer.Get("pauseMenu.title");
            _resume.text = localizer.Get("pauseMenu.resume");
            _restart.text = localizer.Get("pauseMenu.restart");
            _mainMenu.text = localizer.Get("pauseMenu.mainMenu");
            _hint.text = localizer.Get("pauseMenu.hint");
        }
    }
}

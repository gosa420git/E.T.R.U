using UnityEngine;
using UnityEngine.InputSystem;

namespace Etru.Cleaning
{
    /// <summary>The only place in the game that talks to the Input System.</summary>
    public sealed class CleaningInput : MonoBehaviour
    {
        private const string MapName = "Cleaning";

        [SerializeField] private InputActionAsset actions;
        [SerializeField] private LookSettings lookSettings;

        private LookFilter _lookFilter;
        private InputActionMap _map;
        private InputAction _look;
        private InputAction _spray;
        private InputAction _squeeze;
        private InputAction _lift;
        private InputAction _move;
        private InputAction _interact;
        private InputAction _pause;
        private InputAction _restart;
        private InputAction _language;
        private InputAction _fart;

        public bool SprayHeld => _spray.IsPressed();
        public bool SqueezeHeld => _spray.IsPressed() && _squeeze.IsPressed();
        public bool ClickPressed => _spray.WasPressedThisFrame();
        public bool LiftPressed => _lift.WasPressedThisFrame();
        public bool InteractPressed => _interact.WasPressedThisFrame();
        public bool PausePressed => _pause.WasPressedThisFrame();
        public bool RestartPressed => _restart.WasPressedThisFrame();
        public bool LanguagePressed => _language.WasPressedThisFrame();

        /// <summary>
        /// Esc opens the pause menu where the game gets the key (Windows, the editor). It never closes it, because
        /// in a browser the same Esc only gives the mouse back to the page.
        /// </summary>
        public bool BackPressed => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

        /// <summary>M opens and closes the whole map of the city.</summary>
        public bool MapPressed => Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame;

        /// <summary>Space in the theatre: a tap is a short fart, holding it makes a long one.</summary>
        public bool FartPressed => _fart.WasPressedThisFrame();
        public bool FartHeld => _fart.IsPressed();

        /// <summary>Walking: X is right, Y is forward.</summary>
        public Vector2 Move => _move.ReadValue<Vector2>();

        /// <summary>
        /// Driving: X steers to the right, Y is the pedal. Two keys at once shorten <see cref="Move"/>,
        /// but steering must not take speed away, so each direction is either on or off.
        /// </summary>
        public Vector2 Drive
        {
            get
            {
                Vector2 move = Move;
                return new Vector2(Mathf.Round(move.x), Mathf.Round(move.y));
            }
        }

        private void Awake()
        {
            _lookFilter = new LookFilter(lookSettings.Rules);
            _map = actions.FindActionMap(MapName, throwIfNotFound: true);
            _look = _map.FindAction("Look", throwIfNotFound: true);
            _spray = _map.FindAction("Spray", throwIfNotFound: true);
            _squeeze = _map.FindAction("Squeeze", throwIfNotFound: true);
            _lift = _map.FindAction("Lift", throwIfNotFound: true);
            _move = _map.FindAction("Move", throwIfNotFound: true);
            _interact = _map.FindAction("Interact", throwIfNotFound: true);
            _pause = _map.FindAction("Pause", throwIfNotFound: true);
            _restart = _map.FindAction("Restart", throwIfNotFound: true);
            _language = _map.FindAction("Language", throwIfNotFound: true);
            _fart = _map.FindAction("Fart", throwIfNotFound: true);
        }

        /// <summary>Mouse movement of this frame in pixels, without jumps. Call it once per frame.</summary>
        public Vector2 ReadLook(float deltaTime) => _lookFilter.Apply(_look.ReadValue<Vector2>(), deltaTime);

        private void OnEnable() => _map.Enable();

        private void OnDisable() => _map.Disable();
    }
}

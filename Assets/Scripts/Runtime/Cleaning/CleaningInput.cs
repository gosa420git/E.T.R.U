using UnityEngine;
using UnityEngine.InputSystem;

namespace Etru.Cleaning
{
    /// <summary>The only place in the cleaning game that talks to the Input System.</summary>
    public sealed class CleaningInput : MonoBehaviour
    {
        private const string MapName = "Cleaning";

        [SerializeField] private InputActionAsset actions;

        private InputActionMap _map;
        private InputAction _look;
        private InputAction _spray;
        private InputAction _squeeze;
        private InputAction _pause;
        private InputAction _restart;
        private InputAction _language;

        public Vector2 LookDelta => _look.ReadValue<Vector2>();
        public bool SprayHeld => _spray.IsPressed();
        public bool SqueezeHeld => _spray.IsPressed() && _squeeze.IsPressed();
        public bool ClickPressed => _spray.WasPressedThisFrame();
        public bool PausePressed => _pause.WasPressedThisFrame();
        public bool RestartPressed => _restart.WasPressedThisFrame();
        public bool LanguagePressed => _language.WasPressedThisFrame();

        private void Awake()
        {
            _map = actions.FindActionMap(MapName, throwIfNotFound: true);
            _look = _map.FindAction("Look", throwIfNotFound: true);
            _spray = _map.FindAction("Spray", throwIfNotFound: true);
            _squeeze = _map.FindAction("Squeeze", throwIfNotFound: true);
            _pause = _map.FindAction("Pause", throwIfNotFound: true);
            _restart = _map.FindAction("Restart", throwIfNotFound: true);
            _language = _map.FindAction("Language", throwIfNotFound: true);
        }

        private void OnEnable() => _map.Enable();

        private void OnDisable() => _map.Disable();
    }
}

using System;
using UnityEngine;

namespace Etru.Core
{
    /// <summary>
    /// Owns the mouse cursor. Browsers only grant pointer lock after a click and always
    /// release it on Esc, so the lock is treated as something that can be refused or lost.
    /// </summary>
    public sealed class PointerLock : MonoBehaviour
    {
        private bool _wasLocked;
        private bool _keepForNextScene;

        /// <summary>Raised when the lock goes away without us asking (Esc, tab switch).</summary>
        public event Action Lost;

        public bool IsLocked => Cursor.lockState == CursorLockMode.Locked;

        public void Request()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Release()
        {
            _wasLocked = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        /// <summary>Call it right before loading a scene, so the player does not have to click again.</summary>
        public void KeepForNextScene() => _keepForNextScene = true;

        private void Update()
        {
            bool isLocked = IsLocked;
            if (_wasLocked && !isLocked)
            {
                Cursor.visible = true;
                Lost?.Invoke();
            }

            _wasLocked = isLocked;
        }

        private void OnDisable()
        {
            if (!_keepForNextScene)
            {
                Release();
            }
        }
    }
}

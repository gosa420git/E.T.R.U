using System;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>How the menus press their buttons.</summary>
    internal static class MenuButtons
    {
        /// <summary>
        /// Runs on the press of the left mouse button, not on its release. A browser only hands over the mouse
        /// (pointer lock) in the handler of a click, and Unity asks for it at the next one, which is then the
        /// release of this same click. In the editor the mouse is locked at once and the release would no longer
        /// reach the button.
        /// </summary>
        public static void OnPress(Button button, Action action) =>
            button.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 0)
                {
                    action();
                }
            }, TrickleDown.TrickleDown);

        public static void Show(VisualElement element, bool isShown) =>
            element.style.display = isShown ? DisplayStyle.Flex : DisplayStyle.None;
    }
}

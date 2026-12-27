using Etru.Cleaning;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>Draws the circle and the cursor of the starting challenge.</summary>
    internal sealed class StartHoldView
    {
        private const string HiddenClass = "hidden";
        private const string OutsideClass = "start-circle--outside";
        private const string OrangeClass = "start-circle--orange";
        private const string GreenClass = "start-circle--green";

        private readonly VisualElement _screen;
        private readonly VisualElement _root;
        private readonly VisualElement _circle;
        private readonly VisualElement _cursor;
        private readonly VisualElement _fill;

        public StartHoldView(VisualElement root)
        {
            _screen = root.Q("screen");
            _root = root.Q("start-hold");
            _circle = root.Q("start-circle");
            _cursor = root.Q("start-cursor");
            _fill = root.Q("start-fill");
            _root.AddToClassList(HiddenClass);
        }

        public void Refresh(bool isVisible, StartHold hold)
        {
            _root.EnableInClassList(HiddenClass, !isVisible);
            if (!isVisible)
            {
                return;
            }

            float height = _screen.resolvedStyle.height;
            float radius = hold.CircleRadius * height;
            _circle.style.width = radius * 2f;
            _circle.style.height = radius * 2f;
            _circle.style.left = -radius;
            _circle.style.top = -radius;
            _circle.EnableInClassList(OutsideClass, !hold.IsInside);
            _circle.EnableInClassList(OrangeClass, hold.Grade == StartGrade.Orange);
            _circle.EnableInClassList(GreenClass, hold.Grade == StartGrade.Green);
            _fill.style.width = Length.Percent(hold.Progress * 100f);
            Move(_circle, hold.Circle * height);
            Move(_cursor, hold.Cursor * height);
        }

        private static void Move(VisualElement element, Vector2 offset) =>
            element.style.translate = new Translate(offset.x, -offset.y);
    }
}

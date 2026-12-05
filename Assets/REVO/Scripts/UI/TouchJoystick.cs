using UnityEngine;
using UnityEngine.EventSystems;
namespace RevoBattle.UI
{
    public sealed class TouchJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private MobileInputBridge input;
        [SerializeField, Range(0.1f, 1f)] private float deadZone = 0.12f;
        private Vector2 axis;
        public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }
        public void OnDrag(PointerEventData eventData)
        {
            if (!background || !handle) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out Vector2 local);
            Vector2 half = background.rect.size * 0.5f;
            axis = new Vector2(half.x > 0 ? local.x / half.x : 0, half.y > 0 ? local.y / half.y : 0);
            axis = Vector2.ClampMagnitude(axis, 1f);
            if (axis.magnitude < deadZone) axis = Vector2.zero;
            handle.anchoredPosition = Vector2.Scale(axis, half);
            if (input) input.SetMove(axis);
        }
        public void OnPointerUp(PointerEventData eventData)
        {
            axis = Vector2.zero;
            if (handle) handle.anchoredPosition = Vector2.zero;
            if (input) input.SetMove(Vector2.zero);
        }
    }
}

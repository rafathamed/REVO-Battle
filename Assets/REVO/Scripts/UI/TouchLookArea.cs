using UnityEngine;
using UnityEngine.EventSystems;
namespace RevoBattle.UI
{
    public sealed class TouchLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        [SerializeField] private MobileInputBridge input;
        [SerializeField] private float scale = 0.12f;
        private Vector2 previous;
        public void OnPointerDown(PointerEventData eventData) { previous = eventData.position; }
        public void OnDrag(PointerEventData eventData)
        {
            Vector2 delta = (eventData.position - previous) * scale;
            previous = eventData.position;
            if (input) input.AddLookDelta(delta);
        }
    }
}

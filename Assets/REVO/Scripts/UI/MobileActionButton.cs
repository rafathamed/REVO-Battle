using UnityEngine;
using UnityEngine.EventSystems;

namespace RevoBattle.UI
{
    public enum MobileAction { Fire, Reload, Jump, Sprint, Crouch, Prone, Aim }

    public sealed class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private MobileInputBridge input;
        [SerializeField] private MobileAction action;
        private bool pressed;

        private void Update()
        {
            if (pressed && action == MobileAction.Fire && input)
                input.Fire();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            pressed = true;
            if (!input) return;
            switch (action)
            {
                case MobileAction.Fire: input.Fire(); break;
                case MobileAction.Reload: input.Reload(); pressed = false; break;
                case MobileAction.Jump: input.Jump(); pressed = false; break;
                case MobileAction.Sprint: input.SetSprint(true); break;
                case MobileAction.Crouch: input.SetCrouch(true); break;
                case MobileAction.Prone: input.SetProne(true); break;
                case MobileAction.Aim: input.SetAim(true); break;
            }
        }

        public void OnPointerUp(PointerEventData eventData) => Release();

        private void OnDisable() => Release();

        private void Release()
        {
            pressed = false;
            if (!input) return;
            if (action == MobileAction.Sprint) input.SetSprint(false);
            else if (action == MobileAction.Crouch) input.SetCrouch(false);
            else if (action == MobileAction.Prone) input.SetProne(false);
            else if (action == MobileAction.Aim) input.SetAim(false);
        }
    }
}

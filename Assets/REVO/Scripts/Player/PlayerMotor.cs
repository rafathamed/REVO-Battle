using UnityEngine;

namespace RevoBattle.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4.2f;
        [SerializeField] private float sprintSpeed = 6.4f;
        [SerializeField] private float jumpHeight = 1.15f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private Transform cameraBasis;
        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 moveInput;
        private bool sprint, jumpQueued, crouch;
        public bool IsCrouching => crouch;

        private void Awake() { controller = GetComponent<CharacterController>(); }
        public void SetMove(Vector2 value) { moveInput = Vector2.ClampMagnitude(value, 1f); }
        public void SetSprint(bool value) { sprint = value; }
        public void SetCrouch(bool value) { crouch = value; }
        public void QueueJump() { jumpQueued = true; }

        private void Update()
        {
            Vector3 forward = cameraBasis ? cameraBasis.forward : transform.forward;
            Vector3 right = cameraBasis ? cameraBasis.right : transform.right;
            forward.y = 0; right.y = 0; forward.Normalize(); right.Normalize();
            Vector3 planar = (forward * moveInput.y + right * moveInput.x);
            if (planar.sqrMagnitude > 1f) planar.Normalize();
            float speed = crouch ? walkSpeed * 0.45f : (sprint ? sprintSpeed : walkSpeed);
            controller.Move(planar * speed * Time.deltaTime);

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            if (jumpQueued && controller.isGrounded && !crouch)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpQueued = false;
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);

            if (planar.sqrMagnitude > 0.02f)
            {
                Quaternion target = Quaternion.LookRotation(planar);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, 12f * Time.deltaTime);
            }
        }
    }
}

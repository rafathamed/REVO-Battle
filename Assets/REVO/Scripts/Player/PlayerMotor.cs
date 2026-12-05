using UnityEngine;
using RevoBattle.Audio;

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
        [Header("Footstep Audio")]
        [SerializeField, Min(0.1f)] private float walkStepInterval = 0.46f;
        [SerializeField, Min(0.1f)] private float sprintStepInterval = 0.32f;
        [SerializeField, Min(0.1f)] private float crouchStepInterval = 0.62f;
        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 moveInput;
        private bool sprint, jumpQueued, crouch;
        private float footstepTimer;
        public bool IsCrouching => crouch;

        private void Awake() { controller = GetComponent<CharacterController>(); }
        public void SetMove(Vector2 value) { moveInput = Vector2.ClampMagnitude(value, 1f); }
        public void SetSprint(bool value) { sprint = value; }
        public void SetCrouch(bool value) { crouch = value; }
        public void QueueJump() { jumpQueued = true; }

        private void Update()
        {
            bool wasGrounded = controller.isGrounded;
            Vector3 forward = cameraBasis ? cameraBasis.forward : transform.forward;
            Vector3 right = cameraBasis ? cameraBasis.right : transform.right;
            forward.y = 0; right.y = 0; forward.Normalize(); right.Normalize();
            Vector3 planar = forward * moveInput.y + right * moveInput.x;
            if (planar.sqrMagnitude > 1f) planar.Normalize();
            float speed = crouch ? walkSpeed * 0.45f : (sprint ? sprintSpeed : walkSpeed);
            controller.Move(planar * speed * Time.deltaTime);
            UpdateFootsteps(planar);

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            if (jumpQueued && controller.isGrounded && !crouch)
            {
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                AudioManager.Instance?.PlayJump(transform.position);
            }
            jumpQueued = false;
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
            if (!wasGrounded && controller.isGrounded)
            {
                float landingImpact = Mathf.InverseLerp(-2f, -18f, verticalVelocity.y);
                AudioManager.Instance?.PlayLanding(transform.position, 0.55f + landingImpact * 0.65f);
            }
            if (planar.sqrMagnitude > 0.02f)
            {
                Quaternion target = Quaternion.LookRotation(planar);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, 12f * Time.deltaTime);
            }
        }

        private void UpdateFootsteps(Vector3 planar)
        {
            if (!controller.isGrounded || planar.sqrMagnitude < 0.04f)
            {
                footstepTimer = 0f;
                return;
            }
            footstepTimer -= Time.deltaTime;
            if (footstepTimer > 0f) return;
            AudioManager.Instance?.PlayFootstep(transform.position, sprint && !crouch, crouch);
            footstepTimer = crouch ? crouchStepInterval :
                (sprint ? sprintStepInterval : walkStepInterval);
        }
    }
}

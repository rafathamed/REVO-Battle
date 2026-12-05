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
        [SerializeField, Range(0.3f, 0.85f)] private float crouchHeightRatio = 0.62f;
        [SerializeField, Range(0.2f, 0.6f)] private float proneHeightRatio = 0.38f;
        [SerializeField, Min(0.1f)] private float stanceTransitionSpeed = 5f;
        [SerializeField, Min(0.2f)] private float proneSpeed = 1.15f;
        [SerializeField] private Transform cameraBasis;
        [Header("Footstep Audio")]
        [SerializeField, Min(0.1f)] private float walkStepInterval = 0.46f;
        [SerializeField, Min(0.1f)] private float sprintStepInterval = 0.32f;
        [SerializeField, Min(0.1f)] private float crouchStepInterval = 0.62f;
        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 moveInput;
        private bool sprint, jumpQueued, crouch, prone;
        private float standingHeight;
        private Vector3 standingCenter;
        private readonly Collider[] standCheckBuffer = new Collider[16];
        private float footstepTimer;
        public bool IsCrouching => crouch;
        public bool IsProne => prone;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            standingHeight = Mathf.Max(controller.height, controller.radius * 2f);
            standingCenter = controller.center;
            crouchHeightRatio = Mathf.Clamp(crouchHeightRatio, 0.3f, 0.85f);
            proneHeightRatio = Mathf.Clamp(proneHeightRatio, 0.2f, 0.6f);
        }
        public void SetMove(Vector2 value) { moveInput = Vector2.ClampMagnitude(value, 1f); }
        public void SetSprint(bool value) { sprint = value && !prone; }
        public void SetCrouch(bool value) { crouch = value; if (value) prone = false; }
        public void SetProne(bool value) { prone = value; if (value) { crouch = false; sprint = false; } }
        public void QueueJump() { jumpQueued = true; }

        private void Update()
        {
            UpdateStance();
            bool wasGrounded = controller.isGrounded;
            Vector3 forward = cameraBasis ? cameraBasis.forward : transform.forward;
            Vector3 right = cameraBasis ? cameraBasis.right : transform.right;
            forward.y = 0; right.y = 0; forward.Normalize(); right.Normalize();
            Vector3 planar = forward * moveInput.y + right * moveInput.x;
            if (planar.sqrMagnitude > 1f) planar.Normalize();
            float speed = prone ? proneSpeed : (crouch ? walkSpeed * 0.45f : (sprint ? sprintSpeed : walkSpeed));
            controller.Move(planar * speed * Time.deltaTime);
            UpdateFootsteps(planar);

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            if (jumpQueued && controller.isGrounded && !crouch && !prone)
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

        private void UpdateStance()
        {
            float targetHeight = prone ? standingHeight * proneHeightRatio :
                (crouch ? standingHeight * crouchHeightRatio : standingHeight);
            targetHeight = Mathf.Clamp(targetHeight, controller.radius * 2f, standingHeight);

            if (!crouch && !prone && controller.height < standingHeight && !CanStand())
                targetHeight = controller.height;

            float nextHeight = Mathf.MoveTowards(controller.height, targetHeight,
                stanceTransitionSpeed * Time.deltaTime);
            controller.height = nextHeight;
            controller.center = new Vector3(standingCenter.x,
                standingCenter.y - (standingHeight - nextHeight) * 0.5f,
                standingCenter.z);
        }

        private bool CanStand()
        {
            float radius = Mathf.Max(0.05f, controller.radius * 0.9f);
            Vector3 bottom = transform.position + Vector3.up * (standingCenter.y - standingHeight * 0.5f + radius);
            Vector3 top = transform.position + Vector3.up * (standingCenter.y + standingHeight * 0.5f - radius);
            int count = Physics.OverlapCapsuleNonAlloc(bottom, top, radius, standCheckBuffer,
                ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = standCheckBuffer[i];
                if (!hit) continue;
                Transform hitTransform = hit.transform;
                if (hitTransform == transform || hitTransform.IsChildOf(transform)) continue;
                return false;
            }
            return true;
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

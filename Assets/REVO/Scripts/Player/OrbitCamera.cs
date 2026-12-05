using UnityEngine;\nusing RevoBattle.Core;

namespace RevoBattle.Player
{
    public sealed class OrbitCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 shoulderOffset = new Vector3(0.55f, 1.65f, 0f);
        [SerializeField] private float distance = 4.2f;
        [SerializeField] private float sensitivity = 2.2f;
        [SerializeField] private float minPitch = -35f, maxPitch = 70f;
        [SerializeField] private LayerMask obstructionMask = ~0;
        private float yaw, pitch = 12f;
        private PlayerMotor targetMotor;
        private bool firstPerson;
        public void SetLookDelta(Vector2 delta)\n        {\n            float activeSensitivity = GameSettings.Instance ? GameSettings.Instance.CameraSensitivity : sensitivity;\n            yaw += delta.x * activeSensitivity;\n            pitch = Mathf.Clamp(pitch - delta.y * activeSensitivity, minPitch, maxPitch);\n        }
        public void SetFirstPerson(bool enabled) { firstPerson = enabled; }

        private void LateUpdate()
        {
            if (!target) return;
            if (!targetMotor) targetMotor = target.GetComponent<PlayerMotor>();
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            float stanceHeight = targetMotor && targetMotor.IsProne ? 0.65f :
                (targetMotor && targetMotor.IsCrouching ? 1.05f : 1.55f);
            Vector3 pivot = target.position + Vector3.up * (firstPerson ? stanceHeight :
                (targetMotor && targetMotor.IsProne ? 0.85f : (targetMotor && targetMotor.IsCrouching ? 1.2f : shoulderOffset.y)));
            Vector3 offset = firstPerson ? Vector3.zero : rotation * new Vector3(shoulderOffset.x, 0f, -distance);
            Vector3 desired = pivot + offset;
            if (!firstPerson && Physics.Linecast(pivot, desired, out RaycastHit hit, obstructionMask))
                desired = hit.point + hit.normal * 0.12f;
            transform.SetPositionAndRotation(desired, rotation);
        }
    }
}

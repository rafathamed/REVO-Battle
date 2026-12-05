using UnityEngine;

namespace RevoBattle.World
{
    [RequireComponent(typeof(Camera))]
    public sealed class MinimapCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(20f)] private float height = 75f;
        [SerializeField, Min(0.1f)] private float followSpeed = 12f;

        private void LateUpdate()
        {
            if (!target) return;
            Vector3 desired = new Vector3(target.position.x, height, target.position.z);
            transform.position = Vector3.Lerp(transform.position, desired,
                1f - Mathf.Exp(-followSpeed * Time.deltaTime));
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
    }
}

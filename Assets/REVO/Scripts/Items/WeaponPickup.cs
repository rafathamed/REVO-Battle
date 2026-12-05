using UnityEngine;
using RevoBattle.Combat;

namespace RevoBattle.Items
{
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class WeaponPickup : MonoBehaviour
    {
        [SerializeField] private WeaponDefinition weapon;

        public WeaponDefinition Weapon => weapon;

        private void Awake()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!weapon) return;
            WeaponController controller = other.GetComponentInParent<WeaponController>();
            if (!controller) return;
            controller.Equip(weapon);
            Destroy(gameObject);
        }
    }
}

using UnityEngine;
namespace RevoBattle.Items
{
    public sealed class AmmoPickup : MonoBehaviour
    {
        [SerializeField] private string ammoType = "ammo_rifle";
        [SerializeField, Min(1)] private int amount = 30;
        private void OnTriggerEnter(Collider other)
        {
            Inventory inventory = other.GetComponentInParent<Inventory>();
            if (inventory && inventory.Add(ammoType, amount)) Destroy(gameObject);
        }
    }
}

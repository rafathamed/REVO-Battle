using UnityEngine;

namespace RevoBattle.Items
{
    public sealed class LootPickup : MonoBehaviour
    {
        [SerializeField] private string itemId = "ammo_556";
        [SerializeField, Min(1)] private int amount = 30;
        private void OnTriggerEnter(Collider other)
        {
            Inventory inventory = other.GetComponentInParent<Inventory>();
            if (inventory && inventory.Add(itemId, amount)) Destroy(gameObject);
        }
    }
}

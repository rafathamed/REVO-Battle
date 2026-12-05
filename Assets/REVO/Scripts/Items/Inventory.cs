using System;
using System.Collections.Generic;
using UnityEngine;

namespace RevoBattle.Items
{
    [Serializable]
    public sealed class InventoryEntry
    {
        public string itemId;
        public int amount;
    }

    public sealed class Inventory : MonoBehaviour
    {
        [SerializeField, Min(1)] private int capacity = 20;
        [SerializeField] private List<InventoryEntry> entries = new List<InventoryEntry>();

        public IReadOnlyList<InventoryEntry> Entries => entries;

        public int Count(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return 0;
            InventoryEntry entry = entries.Find(x => x != null && x.itemId == id);
            return entry != null ? Mathf.Max(0, entry.amount) : 0;
        }

        public bool Add(string id, int amount)
        {
            if (string.IsNullOrWhiteSpace(id) || amount <= 0) return false;

            InventoryEntry existing = entries.Find(x => x != null && x.itemId == id);
            if (existing != null)
            {
                if (existing.amount > int.MaxValue - amount) return false;
                existing.amount += amount;
                return true;
            }

            entries.RemoveAll(x => x == null || string.IsNullOrWhiteSpace(x.itemId) || x.amount <= 0);
            if (entries.Count >= capacity) return false;
            entries.Add(new InventoryEntry { itemId = id, amount = amount });
            return true;
        }

        public bool Remove(string id, int amount)
        {
            if (string.IsNullOrWhiteSpace(id) || amount <= 0) return false;
            InventoryEntry entry = entries.Find(x => x != null && x.itemId == id);
            if (entry == null || entry.amount < amount) return false;

            entry.amount -= amount;
            if (entry.amount == 0) entries.Remove(entry);
            return true;
        }
    }
}

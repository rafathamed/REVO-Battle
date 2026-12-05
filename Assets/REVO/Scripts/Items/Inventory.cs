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

        private void Awake()
        {
            capacity = Mathf.Max(1, capacity);
            Sanitize();
        }

        private void OnValidate()
        {
            capacity = Mathf.Max(1, capacity);
        }

        private void Sanitize()
        {
            if (entries == null) entries = new List<InventoryEntry>();
            var totals = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (InventoryEntry entry in entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.itemId) || entry.amount <= 0)
                    continue;
                string id = entry.itemId.Trim();
                int current = totals.TryGetValue(id, out int value) ? value : 0;
                totals[id] = entry.amount > int.MaxValue - current ? int.MaxValue : current + entry.amount;
            }

            entries.Clear();
            foreach (KeyValuePair<string, int> pair in totals)
            {
                if (entries.Count >= capacity) break;
                entries.Add(new InventoryEntry { itemId = pair.Key, amount = pair.Value });
            }
        }

        public int Count(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || entries == null) return 0;
            int total = 0;
            foreach (InventoryEntry entry in entries)
            {
                if (entry == null || !string.Equals(entry.itemId, id, StringComparison.Ordinal))
                    continue;
                if (entry.amount > int.MaxValue - total) return int.MaxValue;
                total += Mathf.Max(0, entry.amount);
            }
            return total;
        }

        public bool Add(string id, int amount)
        {
            if (string.IsNullOrWhiteSpace(id) || amount <= 0) return false;
            if (entries == null) entries = new List<InventoryEntry>();
            id = id.Trim();

            InventoryEntry existing = entries.Find(x => x != null &&
                string.Equals(x.itemId, id, StringComparison.Ordinal));
            if (existing != null)
            {
                if (existing.amount < 0 || existing.amount > int.MaxValue - amount) return false;
                existing.amount += amount;
                return true;
            }

            Sanitize();
            if (entries.Count >= capacity) return false;
            entries.Add(new InventoryEntry { itemId = id, amount = amount });
            return true;
        }

        public bool Remove(string id, int amount)
        {
            if (string.IsNullOrWhiteSpace(id) || amount <= 0 || entries == null) return false;
            InventoryEntry entry = entries.Find(x => x != null &&
                string.Equals(x.itemId, id, StringComparison.Ordinal));
            if (entry == null || entry.amount < amount) return false;

            entry.amount -= amount;
            if (entry.amount == 0) entries.Remove(entry);
            return true;
        }
    }
}

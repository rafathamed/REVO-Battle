using System;
using UnityEngine;
namespace RevoBattle.World
{
    [Serializable] public sealed class LootEntry
    {
        public GameObject prefab;
        [Min(0f)] public float weight = 1f;
        [Min(0)] public int minCount = 1;
        [Min(0)] public int maxCount = 1;
    }
    [CreateAssetMenu(menuName = "REVO/Loot Table")]
    public sealed class LootTable : ScriptableObject
    {
        public LootEntry[] entries;
        public GameObject Pick()
        {
            if (entries == null || entries.Length == 0) return null;
            float total = 0f;
            foreach (var entry in entries) if (entry != null && entry.prefab && entry.weight > 0f) total += entry.weight;
            if (total <= 0f) return null;
            float roll = UnityEngine.Random.value * total;
            foreach (var entry in entries)
            {
                if (entry == null || !entry.prefab || entry.weight <= 0f) continue;
                roll -= entry.weight;
                if (roll <= 0f) return entry.prefab;
            }
            return null;
        }
    }
}

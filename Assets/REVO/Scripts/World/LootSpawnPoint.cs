using UnityEngine;
namespace RevoBattle.World
{
    public sealed class LootSpawnPoint : MonoBehaviour
    {
        [SerializeField] private LootTable table;
        [SerializeField, Range(0f, 1f)] private float spawnChance = 0.75f;
        [SerializeField, Min(0)] private int maxItems = 2;
        [SerializeField] private Vector3 randomOffset = new Vector3(1f, 0f, 1f);
        private void Start()
        {
            if (!table || Random.value > spawnChance) return;
            int count = Random.Range(1, maxItems + 1);
            for (int i = 0; i < count; i++)
            {
                GameObject prefab = table.Pick();
                if (!prefab) continue;
                Vector3 offset = new Vector3(Random.Range(-randomOffset.x, randomOffset.x), randomOffset.y, Random.Range(-randomOffset.z, randomOffset.z));
                Instantiate(prefab, transform.position + offset, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            }
        }
    }
}

using UnityEngine;
namespace RevoBattle.World
{
    public sealed class ArenaSpawnManager : MonoBehaviour
    {
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private float minimumSpawnDistance = 12f;
        public Transform GetSpawnForIndex(int playerIndex)
        {
            if (spawnPoints == null || spawnPoints.Length == 0) return null;
            return spawnPoints[Mathf.Abs(playerIndex) % spawnPoints.Length];
        }
        public Transform GetSpawnAvoiding(Vector3[] occupiedPositions)
        {
            if (spawnPoints == null || spawnPoints.Length == 0) return null;
            Transform best = null; float bestDistance = -1f;
            foreach (Transform point in spawnPoints)
            {
                if (!point) continue;
                float nearest = float.MaxValue;
                if (occupiedPositions != null)
                    foreach (Vector3 occupied in occupiedPositions) nearest = Mathf.Min(nearest, Vector3.Distance(point.position, occupied));
                if (nearest >= minimumSpawnDistance && nearest > bestDistance) { best = point; bestDistance = nearest; }
            }
            return best ? best : GetSpawnForIndex(Random.Range(0, spawnPoints.Length));
        }
    }
}

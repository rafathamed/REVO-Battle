using UnityEngine;
using RevoBattle.Combat;

namespace RevoBattle.World
{
    public sealed class ZoneDamageReceiver : MonoBehaviour
    {
        [SerializeField] private ZoneController zone;
        [SerializeField] private Health health;
        private float tick;

        private void Awake()
        {
            if (!health) health = GetComponent<Health>();
        }

        private void Update()
        {
            if (!zone || !health || !health.IsAlive)
            {
                tick = 0f;
                return;
            }

            if (zone.IsInside(transform.position))
            {
                tick = 0f;
                return;
            }

            tick += Time.deltaTime;
            if (tick >= 1f)
            {
                float elapsed = tick;
                tick = 0f;
                health.ApplyDamage(zone.DamagePerSecond * elapsed);
            }
        }

        private void OnDisable()
        {
            tick = 0f;
        }
    }
}

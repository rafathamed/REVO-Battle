using UnityEngine;
using RevoBattle.Combat;

namespace RevoBattle.World
{
    public sealed class ZoneDamageReceiver : MonoBehaviour
    {
        [SerializeField] private ZoneController zone;
        [SerializeField] private Health health;
        private float tick;
        private void Awake() { if (!health) health = GetComponent<Health>(); }
        private void Update()
        {
            if (!zone || !health || !health.IsAlive || zone.IsInside(transform.position)) return;
            tick += Time.deltaTime;
            if (tick >= 1f) { health.ApplyDamage(zone.DamagePerSecond); tick = 0f; }
        }
    }
}

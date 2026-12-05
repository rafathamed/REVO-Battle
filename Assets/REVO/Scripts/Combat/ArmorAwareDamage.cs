using UnityEngine;
using RevoBattle.Audio;

namespace RevoBattle.Combat
{
    public static class ArmorAwareDamage
    {
        public static void Apply(GameObject target, float damage)
        {
            if (!target || damage <= 0f) return;
            Health health = target.GetComponentInParent<Health>();
            if (!health || !health.IsAlive) return;
            Armor armor = target.GetComponentInParent<Armor>();
            health.ApplyDamage(armor ? armor.Absorb(damage) : damage);
            AudioManager.Instance?.PlayHit(health.transform.position);
        }
    }
}

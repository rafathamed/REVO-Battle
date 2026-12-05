using UnityEngine;
using RevoBattle.Audio;

namespace RevoBattle.Combat
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class GrenadeProjectile : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float fuseSeconds = 3f;
        [SerializeField, Min(0.1f)] private float radius = 6f;
        [SerializeField, Min(0f)] private float maxDamage = 90f;
        [SerializeField] private LayerMask damageMask = ~0;
        private float timer;
        private bool detonated;

        private void Update()
        {
            if (detonated) return;
            timer += Time.deltaTime;
            if (timer >= fuseSeconds) Detonate();
        }

        private void Detonate()
        {
            detonated = true;
            AudioManager.Instance?.PlayExplosion(transform.position);
            Collider[] hits = Physics.OverlapSphere(transform.position, radius, damageMask);
            foreach (Collider hit in hits)
            {
                Health health = hit.GetComponentInParent<Health>();
                if (!health) continue;
                float distance = Vector3.Distance(transform.position, hit.ClosestPoint(transform.position));
                float damage = maxDamage * Mathf.Clamp01(1f - distance / radius);
                Armor armor = hit.GetComponentInParent<Armor>();
                health.ApplyDamage(armor ? armor.Absorb(damage) : damage);
            }
            Destroy(gameObject);
        }
    }
}

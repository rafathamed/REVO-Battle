using UnityEngine;
using RevoBattle.Combat;
namespace RevoBattle.Core
{
    [RequireComponent(typeof(Health))]
    public sealed class PlayerElimination : MonoBehaviour
    {
        [SerializeField] private Behaviour[] disableOnDeath;
        private Health health;
        private void Awake() { health = GetComponent<Health>(); health.Died += OnDied; }
        private void OnDestroy() { if (health) health.Died -= OnDied; }
        private void OnDied()
        {
            foreach (Behaviour component in disableOnDeath) if (component) component.enabled = false;
            foreach (Collider collider in GetComponentsInChildren<Collider>()) collider.enabled = false;
        }
    }
}

using UnityEngine;
using RevoBattle.Combat;

namespace RevoBattle.Core
{
    [RequireComponent(typeof(Health))]
    public sealed class PlayerElimination : MonoBehaviour
    {
        [SerializeField] private string playerId;
        [SerializeField] private MatchRoster roster;
        [SerializeField] private MatchFlowController matchFlow;
        [SerializeField] private Behaviour[] disableOnDeath;

        private Health health;
        private bool eliminationReported;

        private void Awake()
        {
            health = GetComponent<Health>();
            health.Died += OnDied;
        }

        private void OnDestroy()
        {
            if (health) health.Died -= OnDied;
        }

        private void OnDied()
        {
            if (eliminationReported) return;
            eliminationReported = true;

            if (roster != null && !string.IsNullOrWhiteSpace(playerId))
            {
                roster.Eliminate(playerId);
                if (matchFlow != null)
                    matchFlow.ReportAlivePlayers(roster.AliveCount);
            }

            if (disableOnDeath != null)
            {
                foreach (Behaviour component in disableOnDeath)
                    if (component) component.enabled = false;
            }

            foreach (Collider playerCollider in GetComponentsInChildren<Collider>())
                if (playerCollider) playerCollider.enabled = false;
        }
    }
}

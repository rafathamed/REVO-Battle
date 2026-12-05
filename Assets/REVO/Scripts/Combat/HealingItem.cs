using UnityEngine;
namespace RevoBattle.Combat
{
    public sealed class HealingItem : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float healAmount = 35f;
        [SerializeField, Min(0.1f)] private float useDuration = 3f;
        private bool usingItem;
        public void Use(Health target)
        {
            if (!target || usingItem || !target.IsAlive || target.Current >= target.MaxHealth) return;
            StartCoroutine(UseRoutine(target));
        }
        private System.Collections.IEnumerator UseRoutine(Health target)
        {
            usingItem = true;
            yield return new WaitForSeconds(useDuration);
            if (target && target.IsAlive) target.Heal(healAmount);
            usingItem = false;
        }
    }
}

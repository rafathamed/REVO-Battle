using System;
using UnityEngine;

namespace RevoBattle.Combat
{
    public sealed class Health : MonoBehaviour
    {
        [SerializeField, Min(1)] private float maxHealth = 100f;
        private float current;
        public float Current => current;
        public float MaxHealth => maxHealth;
        public bool IsAlive => current > 0f;
        public event Action<float, float> Changed;
        public event Action Died;
        private void Awake() { current = maxHealth; }
        public void ApplyDamage(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            current = Mathf.Max(0f, current - amount);
            Changed?.Invoke(current, maxHealth);
            if (current <= 0f) Died?.Invoke();
        }
        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            current = Mathf.Min(maxHealth, current + amount);
            Changed?.Invoke(current, maxHealth);
        }
    }
}

using System;
using UnityEngine;
using RevoBattle.Audio;

namespace RevoBattle.Combat
{
    public sealed class Health : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        private float current;
        public float Current => current;
        public float MaxHealth => maxHealth;
        public bool IsAlive => current > 0f;
        public event Action<float, float> Changed;
        public event Action Died;

        private void Awake()
        {
            maxHealth = Mathf.Max(1f, maxHealth);
            current = maxHealth;
        }

        private void OnValidate()
        {
            maxHealth = Mathf.Max(1f, maxHealth);
        }

        public void ApplyDamage(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            current = Mathf.Max(0f, current - amount);
            AudioManager.Instance?.PlayHit(transform.position);
            Changed?.Invoke(current, maxHealth);
            if (current <= 0f)
            {
                AudioManager.Instance?.PlayElimination(transform.position);
                Died?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            current = Mathf.Min(maxHealth, current + amount);
            Changed?.Invoke(current, maxHealth);
        }
    }
}

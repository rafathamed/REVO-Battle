using UnityEngine;

namespace RevoBattle.Combat
{
    public sealed class Armor : MonoBehaviour
    {
        [SerializeField, Range(0f, 0.8f)] private float damageReduction = 0.25f;
        [SerializeField, Min(0f)] private float durability = 100f;

        public float Durability => durability;
        public float DamageReduction => damageReduction;
        public bool IsBroken => durability <= 0f;

        private void Awake()
        {
            ClampValues();
        }

        private void OnValidate()
        {
            ClampValues();
        }

        private void ClampValues()
        {
            damageReduction = Mathf.Clamp(damageReduction, 0f, 0.8f);
            durability = Mathf.Clamp(durability, 0f, 100f);
        }

        public float Absorb(float incoming)
        {
            if (incoming <= 0f || durability <= 0f) return Mathf.Max(0f, incoming);
            float absorbed = Mathf.Min(durability, incoming * damageReduction);
            durability = Mathf.Max(0f, durability - absorbed);
            return Mathf.Max(0f, incoming - absorbed);
        }

        public void Repair(float amount)
        {
            if (amount > 0f)
                durability = Mathf.Clamp(durability + amount, 0f, 100f);
        }
    }
}

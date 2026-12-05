using UnityEngine;
namespace RevoBattle.Combat
{
    public sealed class Armor : MonoBehaviour
    {
        [SerializeField, Range(0f, 0.8f)] private float damageReduction = 0.25f;
        [SerializeField, Min(0f)] private float durability = 100f;
        public float Durability => durability;
        public float Absorb(float incoming)
        {
            if (incoming <= 0f || durability <= 0f) return incoming;
            float absorbed = incoming * damageReduction;
            durability = Mathf.Max(0f, durability - absorbed);
            return incoming - absorbed;
        }
        public void Repair(float amount) { if (amount > 0f) durability = Mathf.Min(100f, durability + amount); }
    }
}

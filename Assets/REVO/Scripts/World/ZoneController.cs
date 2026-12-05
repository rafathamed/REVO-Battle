using System;
using UnityEngine;
using RevoBattle.Audio;

namespace RevoBattle.World
{
    public sealed class ZoneController : MonoBehaviour
    {
        [Serializable]
        public struct Phase
        {
            [Min(1f)] public float duration;
            [Min(1f)] public float targetRadius;
        }

        [SerializeField] private Transform visual;
        [SerializeField] private Phase[] phases;
        [SerializeField, Min(1f)] private float currentRadius = 180f;
        [SerializeField, Min(0f)] private float damagePerSecond = 4f;
        [SerializeField] private bool randomizeCenterOnStart = true;
        [SerializeField, Min(0f)] private float centerRandomRange = 4f;
        private int phaseIndex;
        private float phaseTime;

        public float CurrentRadius => currentRadius;
        public float DamagePerSecond => damagePerSecond;
        public int CurrentPhase => phaseIndex;
        public event Action<int, float> PhaseChanged;

        private void Awake()
        {
            if (randomizeCenterOnStart && centerRandomRange > 0f)
            {
                Vector3 center = transform.position;
                center.x += UnityEngine.Random.Range(-centerRandomRange, centerRandomRange);
                center.z += UnityEngine.Random.Range(-centerRandomRange, centerRandomRange);
                transform.position = center;
            }
            ClampConfiguration();
            UpdateVisual();
        }

        private void OnValidate()
        {
            ClampConfiguration();
        }

        private void ClampConfiguration()
        {
            currentRadius = Mathf.Max(1f, currentRadius);
            damagePerSecond = Mathf.Max(0f, damagePerSecond);
            centerRandomRange = Mathf.Max(0f, centerRandomRange);
            if (phases == null) return;

            float previousRadius = currentRadius;
            for (int i = 0; i < phases.Length; i++)
            {
                phases[i].duration = Mathf.Max(1f, phases[i].duration);
                phases[i].targetRadius = Mathf.Clamp(phases[i].targetRadius, 1f, previousRadius);
                previousRadius = phases[i].targetRadius;
            }
        }

        private void Update()
        {
            if (phases == null || phaseIndex >= phases.Length) return;

            Phase phase = phases[phaseIndex];
            phaseTime += Time.deltaTime;
            float start = phaseIndex == 0 ? currentRadius : phases[phaseIndex - 1].targetRadius;
            float t = Mathf.Clamp01(phaseTime / Mathf.Max(1f, phase.duration));
            currentRadius = Mathf.Lerp(start, phase.targetRadius, t);
            UpdateVisual();

            if (t >= 1f)
            {
                phaseIndex++;
                phaseTime = 0f;
                PhaseChanged?.Invoke(phaseIndex, currentRadius);
                AudioManager.Instance?.PlayZoneWarning(transform.position);
            }
        }

        public bool IsInside(Vector3 position)
        {
            Vector2 player = new Vector2(position.x, position.z);
            Vector2 center = new Vector2(transform.position.x, transform.position.z);
            return Vector2.Distance(player, center) <= currentRadius;
        }

        private void UpdateVisual()
        {
            if (visual)
                visual.localScale = new Vector3(currentRadius * 2f, visual.localScale.y, currentRadius * 2f);
        }
    }
}

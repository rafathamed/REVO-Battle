using System;
using UnityEngine;
using RevoBattle.Audio;

namespace RevoBattle.World
{
    public sealed class ZoneController : MonoBehaviour
    {
        [Serializable] public struct Phase { [Min(1f)] public float duration; [Min(1f)] public float targetRadius; }
        [SerializeField] private Transform visual;
        [SerializeField] private Phase[] phases;
        [SerializeField] private float currentRadius = 180f;
        [SerializeField] private float damagePerSecond = 4f;
        private int phaseIndex;
        private float phaseTime;
        public float CurrentRadius => currentRadius;
        public event Action<int, float> PhaseChanged;

        private void Update()
        {
            if (phases == null || phaseIndex >= phases.Length) return;
            Phase phase = phases[phaseIndex];
            phaseTime += Time.deltaTime;
            float start = phaseIndex == 0 ? currentRadius : phases[phaseIndex - 1].targetRadius;
            float t = Mathf.Clamp01(phaseTime / phase.duration);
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

        public bool IsInside(Vector3 position) =>
            Vector2.Distance(new Vector2(position.x, position.z),
                new Vector2(transform.position.x, transform.position.z)) <= currentRadius;
        public float DamagePerSecond => damagePerSecond;

        private void UpdateVisual()
        {
            if (visual)
                visual.localScale = new Vector3(currentRadius * 2f, visual.localScale.y, currentRadius * 2f);
        }
    }
}

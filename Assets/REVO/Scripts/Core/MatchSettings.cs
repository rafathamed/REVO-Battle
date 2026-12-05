using UnityEngine;

namespace RevoBattle.Core
{
    public enum MatchDuration { FiveMinutes = 5, FifteenMinutes = 15, ThirtyMinutes = 30 }

    [CreateAssetMenu(menuName = "REVO/Match Settings")]
    public sealed class MatchSettings : ScriptableObject
    {
        [Min(2)] public int maxPlayers = 10;
        public MatchDuration duration = MatchDuration.FifteenMinutes;
        [Min(10f)] public float initialZoneRadius = 180f;
        [Min(2f)] public float finalZoneRadius = 12f;
        [Min(0f)] public float safeZoneDamagePerSecond = 4f;
        [Min(0f)] public float warmupSeconds = 15f;
        [Min(15f)] public float finalDuelSeconds = 120f;

        public float DurationSeconds => (int)duration * 60f;

        private void OnValidate()
        {
            maxPlayers = Mathf.Clamp(maxPlayers, 2, 10);
            if (duration != MatchDuration.FiveMinutes &&
                duration != MatchDuration.FifteenMinutes &&
                duration != MatchDuration.ThirtyMinutes)
                duration = MatchDuration.FifteenMinutes;

            initialZoneRadius = Mathf.Max(10f, initialZoneRadius);
            finalZoneRadius = Mathf.Clamp(finalZoneRadius, 2f, initialZoneRadius);
            safeZoneDamagePerSecond = Mathf.Max(0f, safeZoneDamagePerSecond);
            warmupSeconds = Mathf.Max(0f, warmupSeconds);
            finalDuelSeconds = Mathf.Max(15f, finalDuelSeconds);
        }
    }
}

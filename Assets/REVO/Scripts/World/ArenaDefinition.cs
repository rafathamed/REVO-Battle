using UnityEngine;

namespace RevoBattle.World
{
    [CreateAssetMenu(menuName = "REVO/Arena Definition")]
    public sealed class ArenaDefinition : ScriptableObject
    {
        public string arenaId;
        public string displayNameEnglish;
        public string displayNameArabic;
        [Min(40f)] public float playableDiameter = 420f;
        [Min(2)] public int recommendedMinPlayers = 2;
        [Range(2, 10)] public int recommendedMaxPlayers = 10;
        [TextArea] public string designNotes;
    }
}

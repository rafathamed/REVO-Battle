using UnityEngine;
namespace RevoBattle.Player
{
    public enum CharacterGender { Male, Female }
    [CreateAssetMenu(menuName = "REVO/Character Definition")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        public string characterId;
        public string displayNameEnglish;
        public string displayNameArabic;
        public CharacterGender gender;
        public GameObject characterPrefab;
        public Sprite portrait;
        [TextArea] public string cosmeticNotes;
    }
}

using System.Collections.Generic;
using UnityEngine;
namespace RevoBattle.Player
{
    [CreateAssetMenu(menuName = "REVO/Character Catalog")]
    public sealed class CharacterCatalog : ScriptableObject
    {
        public List<CharacterDefinition> characters = new List<CharacterDefinition>();
        public CharacterDefinition Find(string id) => characters.Find(c => c && c.characterId == id);
        public bool HasRequiredRoster
        {
            get
            {
                int male = 0, female = 0;
                foreach (var c in characters) if (c) { if (c.gender == CharacterGender.Male) male++; else female++; }
                return characters.Count == 20 && male == 10 && female == 10;
            }
        }
    }
}

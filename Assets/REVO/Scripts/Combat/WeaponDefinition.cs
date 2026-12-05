using UnityEngine;

namespace RevoBattle.Combat
{
    public enum WeaponClass { Pistol, SMG, AssaultRifle, Shotgun, Sniper, Melee, Grenade }

    [CreateAssetMenu(menuName = "REVO/Weapon Definition")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        public string weaponId = "weapon_new";
        public string displayName = "New Weapon";
        public WeaponClass weaponClass;
        [Tooltip("Inventory stack ID used for reserve ammunition.")]
        public string ammoType = "ammo_rifle";
        [Min(0.1f)] public float damage = 25f;
        [Min(1f)] public float range = 120f;
        [Min(0.05f)] public float roundsPerSecond = 8f;
        [Min(1)] public int magazineSize = 30;
        [Min(0f)] public float reloadSeconds = 1.8f;
        [Range(0f, 8f)] public float spreadDegrees = 1.2f;
        public bool automatic = true;
    }
}

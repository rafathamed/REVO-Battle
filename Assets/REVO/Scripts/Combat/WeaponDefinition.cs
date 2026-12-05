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
        [Range(1, 16)] public int pelletCount = 1;
        [Min(0f)] public float reloadSeconds = 1.8f;
        [Range(0f, 8f)] public float spreadDegrees = 1.2f;
        public bool automatic = true;

        private void OnValidate()
        {
            magazineSize = Mathf.Clamp(magazineSize, 1, 1000);
            pelletCount = Mathf.Clamp(pelletCount, 1, 16);
            damage = Mathf.Max(0.1f, damage);
            range = Mathf.Max(1f, range);
            roundsPerSecond = Mathf.Max(0.05f, roundsPerSecond);
            reloadSeconds = Mathf.Max(0f, reloadSeconds);
            spreadDegrees = Mathf.Clamp(spreadDegrees, 0f, 8f);
            if (string.IsNullOrWhiteSpace(weaponId)) weaponId = "weapon_new";
            if (string.IsNullOrWhiteSpace(ammoType)) ammoType = "ammo_rifle";
        }
    }
}

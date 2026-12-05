using System;
using System.Collections;
using UnityEngine;
using RevoBattle.Items;
using RevoBattle.Audio;

namespace RevoBattle.Combat
{
    [RequireComponent(typeof(Inventory))]
    public sealed class WeaponController : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform muzzle;
        [SerializeField] private WeaponDefinition equipped;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private Inventory inventory;
        private int ammo;
        private float nextShot;
        private bool reloading;
        private Coroutine reloadRoutine;
        public int Ammo => ammo;
        public int MagazineCapacity => equipped ? equipped.magazineSize : 0;
        public int ReserveAmmo => equipped && inventory ? inventory.Count(equipped.ammoType) : 0;
        public bool IsReloading => reloading;
        public WeaponDefinition Equipped => equipped;
        public event Action<int, int> AmmoChanged;
        public event Action<Vector3> ShotFired;
        public event Action ReloadStarted;
        public event Action ReloadCompleted;

        private void Awake()
        {
            if (!inventory) inventory = GetComponent<Inventory>();
            if (equipped) ammo = Mathf.Clamp(equipped.magazineSize, 0, 1000);
            RaiseAmmoChanged();
        }

        private void OnDisable()
        {
            CancelReload();
        }

        public void Equip(WeaponDefinition definition)
        {
            CancelReload();
            equipped = definition;
            ammo = equipped ? Mathf.Clamp(equipped.magazineSize, 0, 1000) : 0;
            nextShot = 0f;
            RaiseAmmoChanged();
        }

        public void TryFire()
        {
            if (!equipped || reloading || Time.time < nextShot) return;
            Vector3 soundPosition = muzzle ? muzzle.position : transform.position;
            if (ammo <= 0)
            {
                AudioManager.Instance?.PlayDryFire(soundPosition);
                return;
            }

            nextShot = Time.time + 1f / Mathf.Max(0.05f, equipped.roundsPerSecond);
            ammo--;
            RaiseAmmoChanged();
            AudioManager.Instance?.PlayGunshot(soundPosition, equipped.weaponClass);

            Camera cam = aimCamera ? aimCamera : Camera.main;
            if (!cam) return;

            float spread = Mathf.Clamp(equipped.spreadDegrees, 0f, 8f);
            Vector3 localDirection = new Vector3(
                UnityEngine.Random.Range(-spread, spread),
                UnityEngine.Random.Range(-spread, spread), 1f).normalized;
            Vector3 direction = cam.transform.TransformDirection(localDirection);
            Vector3 rayOrigin = cam.transform.position;

            if (Physics.Raycast(rayOrigin, direction, out RaycastHit hit,
                Mathf.Max(1f, equipped.range), hitMask, QueryTriggerInteraction.Ignore))
            {
                ArmorAwareDamage.Apply(hit.collider.gameObject, Mathf.Max(0f, equipped.damage));
                ShotFired?.Invoke(hit.point);
            }
            else
            {
                ShotFired?.Invoke(rayOrigin + direction * Mathf.Max(1f, equipped.range));
            }
        }

        public void Reload()
        {
            if (!isActiveAndEnabled || !equipped || !inventory || reloading ||
                ammo >= equipped.magazineSize || string.IsNullOrWhiteSpace(equipped.ammoType))
                return;

            int needed = equipped.magazineSize - ammo;
            if (needed <= 0 || inventory.Count(equipped.ammoType) <= 0) return;
            reloadRoutine = StartCoroutine(ReloadCoroutine(needed, equipped));
        }

        private IEnumerator ReloadCoroutine(int requested, WeaponDefinition weapon)
        {
            reloading = true;
            ReloadStarted?.Invoke();
            AudioManager.Instance?.PlayReload(transform.position);
            yield return new WaitForSeconds(Mathf.Max(0f, weapon.reloadSeconds));

            if (equipped == weapon && inventory)
            {
                int available = Mathf.Max(0, inventory.Count(weapon.ammoType));
                int transfer = Mathf.Min(requested, available);
                if (transfer > 0 && inventory.Remove(weapon.ammoType, transfer))
                    ammo = Mathf.Min(weapon.magazineSize, ammo + transfer);
            }

            reloading = false;
            reloadRoutine = null;
            RaiseAmmoChanged();
            ReloadCompleted?.Invoke();
        }

        private void CancelReload()
        {
            if (reloadRoutine != null)
            {
                StopCoroutine(reloadRoutine);
                reloadRoutine = null;
            }

            if (!reloading) return;
            reloading = false;
            ReloadCompleted?.Invoke();
        }

        private void RaiseAmmoChanged() => AmmoChanged?.Invoke(ammo, ReserveAmmo);
    }
}

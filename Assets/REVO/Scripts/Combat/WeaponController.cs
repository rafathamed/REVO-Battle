using System;
using System.Collections;
using UnityEngine;
using RevoBattle.Items;

namespace RevoBattle.Combat
{
    /// <summary>
    /// Local prototype hitscan weapon controller. In online play, firing and damage
    /// must be routed through the authoritative network adapter/server.
    /// </summary>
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
            if (equipped) ammo = equipped.magazineSize;
            RaiseAmmoChanged();
        }

        public void Equip(WeaponDefinition definition)
        {
            if (reloadRoutine != null) StopCoroutine(reloadRoutine);
            reloadRoutine = null;
            reloading = false;
            equipped = definition;
            ammo = equipped ? equipped.magazineSize : 0;
            RaiseAmmoChanged();
        }

        public void TryFire()
        {
            if (!equipped || reloading || ammo <= 0 || Time.time < nextShot) return;

            float fireRate = Mathf.Max(0.05f, equipped.roundsPerSecond);
            nextShot = Time.time + 1f / fireRate;
            ammo--;
            RaiseAmmoChanged();

            Camera cam = aimCamera ? aimCamera : Camera.main;
            if (!cam) return;

            Vector3 localDirection = new Vector3(
                UnityEngine.Random.Range(-equipped.spreadDegrees, equipped.spreadDegrees),
                UnityEngine.Random.Range(-equipped.spreadDegrees, equipped.spreadDegrees),
                1f).normalized;
            Vector3 direction = cam.transform.TransformDirection(localDirection);
            Vector3 rayOrigin = cam.transform.position;

            if (Physics.Raycast(rayOrigin, direction, out RaycastHit hit,
                    equipped.range, hitMask, QueryTriggerInteraction.Ignore))
            {
                ArmorAwareDamage.Apply(hit.collider.gameObject, equipped.damage);
                ShotFired?.Invoke(hit.point);
            }
            else
            {
                ShotFired?.Invoke(rayOrigin + direction * equipped.range);
            }
        }

        public void Reload()
        {
            if (!equipped || !inventory || reloading || ammo >= equipped.magazineSize)
                return;

            int needed = equipped.magazineSize - ammo;
            if (inventory.Count(equipped.ammoType) <= 0) return;
            reloadRoutine = StartCoroutine(ReloadCoroutine(needed, equipped));
        }

        private IEnumerator ReloadCoroutine(int requested, WeaponDefinition weapon)
        {
            reloading = true;
            ReloadStarted?.Invoke();
            yield return new WaitForSeconds(Mathf.Max(0f, weapon.reloadSeconds));

            if (equipped == weapon && inventory)
            {
                int available = inventory.Count(weapon.ammoType);
                int transfer = Mathf.Min(requested, available);
                if (transfer > 0 && inventory.Remove(weapon.ammoType, transfer))
                    ammo = Mathf.Min(weapon.magazineSize, ammo + transfer);
            }

            reloading = false;
            reloadRoutine = null;
            RaiseAmmoChanged();
            ReloadCompleted?.Invoke();
        }

        private void RaiseAmmoChanged()
        {
            AmmoChanged?.Invoke(ammo, ReserveAmmo);
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RevoBattle.Items;
using RevoBattle.Audio;

namespace RevoBattle.Combat
{
    [RequireComponent(typeof(Inventory))]
    public sealed class WeaponController : MonoBehaviour
    {
        private const int HitBufferSize = 32;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform muzzle;
        [SerializeField] private WeaponDefinition equipped;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private Inventory inventory;
        private readonly RaycastHit[] hitBuffer = new RaycastHit[HitBufferSize];
        private readonly Dictionary<WeaponDefinition, int> magazineAmmo = new Dictionary<WeaponDefinition, int>();
        private Health ownerHealth;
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
            ownerHealth = GetComponent<Health>();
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
            if (equipped)
                magazineAmmo[equipped] = Mathf.Clamp(ammo, 0, equipped.magazineSize);
            equipped = definition;
            if (equipped)
            {
                ammo = magazineAmmo.TryGetValue(equipped, out int storedAmmo)
                    ? Mathf.Clamp(storedAmmo, 0, equipped.magazineSize)
                    : Mathf.Clamp(equipped.magazineSize, 0, 1000);
            }
            else
            {
                ammo = 0;
            }

            nextShot = 0f;
            RaiseAmmoChanged();
        }

        public void TryFire()
        {
            if (!equipped || reloading || Time.time < nextShot ||
                (ownerHealth && !ownerHealth.IsAlive)) return;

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
            int pellets = Mathf.Clamp(equipped.pelletCount, 1, 16);
            Vector3 rayOrigin = cam.transform.position;
            float maxRange = Mathf.Max(1f, equipped.range);
            Vector3 lastImpact = rayOrigin + cam.transform.forward * maxRange;

            for (int pellet = 0; pellet < pellets; pellet++)
            {
                Vector3 localDirection = new Vector3(
                    UnityEngine.Random.Range(-spread, spread),
                    UnityEngine.Random.Range(-spread, spread), 1f).normalized;
                Vector3 direction = cam.transform.TransformDirection(localDirection);
                int hitCount = Physics.RaycastNonAlloc(rayOrigin, direction, hitBuffer,
                    maxRange, hitMask, QueryTriggerInteraction.Ignore);
                int nearestIndex = -1;
                float nearestDistance = maxRange;

                for (int i = 0; i < hitCount; i++)
                {
                    Collider candidate = hitBuffer[i].collider;
                    if (!candidate) continue;

                    Health hitHealth = candidate.GetComponentInParent<Health>();
                    if ((ownerHealth && hitHealth == ownerHealth) ||
                        candidate.transform == transform ||
                        candidate.transform.IsChildOf(transform))
                        continue;

                    if (hitBuffer[i].distance < nearestDistance)
                    {
                        nearestDistance = hitBuffer[i].distance;
                        nearestIndex = i;
                    }
                }

                if (nearestIndex >= 0)
                {
                    RaycastHit hit = hitBuffer[nearestIndex];
                    ArmorAwareDamage.Apply(hit.collider.gameObject, Mathf.Max(0f, equipped.damage));
                    lastImpact = hit.point;
                }
                else
                {
                    lastImpact = rayOrigin + direction * maxRange;
                }
            }

            ShotFired?.Invoke(lastImpact);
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

        private void RaiseAmmoChanged()
        {
            if (equipped) magazineAmmo[equipped] = Mathf.Clamp(ammo, 0, equipped.magazineSize);
            AmmoChanged?.Invoke(ammo, ReserveAmmo);
        }
    }
}

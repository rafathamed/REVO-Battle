using System.Collections;
using UnityEngine;

namespace RevoBattle.Combat
{
    public sealed class WeaponController : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform muzzle;
        [SerializeField] private WeaponDefinition equipped;
        [SerializeField] private LayerMask hitMask = ~0;
        private int ammo;
        private float nextShot;
        private bool reloading;
        public int Ammo => ammo;
        public WeaponDefinition Equipped => equipped;

        private void Start() { if (equipped) ammo = equipped.magazineSize; }
        public void Equip(WeaponDefinition definition) { equipped = definition; ammo = definition ? definition.magazineSize : 0; reloading = false; }
        public void TryFire()
        {
            if (!equipped || reloading || ammo <= 0 || Time.time < nextShot) return;
            nextShot = Time.time + 1f / equipped.roundsPerSecond;
            ammo--;
            Camera cam = aimCamera ? aimCamera : Camera.main;
            if (!cam) return;
            Vector3 direction = Quaternion.Euler(Random.Range(-equipped.spreadDegrees, equipped.spreadDegrees), Random.Range(-equipped.spreadDegrees, equipped.spreadDegrees), 0f) * cam.transform.forward;
            Vector3 origin = muzzle ? muzzle.position : cam.transform.position;
            if (Physics.Raycast(origin, direction, out RaycastHit hit, equipped.range, hitMask))
            {
                Health health = hit.collider.GetComponentInParent<Health>();
                if (health) ArmorAwareDamage.Apply(hit.collider.gameObject, equipped.damage);
            }
        }
        public void Reload()
        {
            if (!equipped || reloading || ammo == equipped.magazineSize) return;
            StartCoroutine(ReloadRoutine());
        }
        private IEnumerator ReloadRoutine()
        {
            reloading = true;
            yield return new WaitForSeconds(equipped.reloadSeconds);
            ammo = equipped.magazineSize;
            reloading = false;
        }
    }
}

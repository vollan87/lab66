using UnityEngine;

namespace Lab6.Weapons
{
    public abstract class AbstractWeapon : MonoBehaviour, IWeapon
    {
        [SerializeField] protected WeaponType weaponType;
        [SerializeField] protected Transform firePoint;
        [SerializeField] protected float damage = 10f;
        [SerializeField] protected float fireRate = 5f;
        [SerializeField] protected float range = 40f;
        [SerializeField] protected int magazineAmmo = 100;
        [SerializeField] protected Player.PlayerStats playerStats;
        private float nextShotTime;

        public WeaponType Type => weaponType;
        public int CurrentAmmo => magazineAmmo;

        public bool TryShoot()
        {
            if (Time.time < nextShotTime || magazineAmmo <= 0 || firePoint == null) return false;
            nextShotTime = Time.time + 1f / Mathf.Max(0.01f, fireRate);
            if (PerformShot())
            {
                magazineAmmo--;
                return true;
            }
            return false;
        }

        protected float FinalDamage => damage * (playerStats != null ? playerStats.DamageMultiplier : 1f);
        protected abstract bool PerformShot();
        public void AddAmmo(int amount) => magazineAmmo = Mathf.Max(0, magazineAmmo + amount);

        protected bool RaycastDamage(Vector3 direction, float shotDamage)
        {
            if (!Physics.Raycast(firePoint.position, direction, out RaycastHit hit, range)) return false;
            var target = hit.collider.GetComponentInParent<Combat.IDamageable>();
            if (target != null) target.TakeDamage(shotDamage);
            return true;
        }
    }
}

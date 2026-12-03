using UnityEngine;

namespace Lab6.Weapons
{
    public class Laser : AbstractWeapon
    {
        [SerializeField] private LineRenderer line;
        [SerializeField] private float beamVisibleTime = 0.08f;
        private float beamEndTime;

        protected override bool PerformShot()
        {
            Vector3 end = firePoint.position + firePoint.forward * range;
            if (Physics.Raycast(firePoint.position, firePoint.forward, out RaycastHit hit, range))
            {
                end = hit.point;
                var target = hit.collider.GetComponentInParent<Combat.IDamageable>();
                if (target != null) target.TakeDamage(FinalDamage * 1.5f);
            }
            if (line != null)
            {
                line.SetPosition(0, firePoint.position);
                line.SetPosition(1, end);
                line.enabled = true;
                beamEndTime = Time.time + beamVisibleTime;
            }
            return true;
        }

        private void Update()
        {
            if (line != null && line.enabled && Time.time >= beamEndTime) line.enabled = false;
        }
    }
}

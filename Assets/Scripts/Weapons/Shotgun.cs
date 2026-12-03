using UnityEngine;

namespace Lab6.Weapons
{
    public class Shotgun : AbstractWeapon
    {
        [SerializeField, Range(2, 20)] private int pellets = 8;
        [SerializeField] private float spreadAngle = 18f;

        protected override bool PerformShot()
        {
            for (int i = 0; i < pellets; i++)
            {
                Vector3 direction = Quaternion.Euler(
                    Random.Range(-spreadAngle, spreadAngle),
                    Random.Range(-spreadAngle, spreadAngle), 0f) * firePoint.forward;
                RaycastDamage(direction, FinalDamage);
            }
            return true;
        }
    }
}

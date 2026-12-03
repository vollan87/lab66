using UnityEngine;

namespace Lab6.Weapons
{
    public class MachineGun : AbstractWeapon
    {
        protected override bool PerformShot() => RaycastDamage(firePoint.forward, FinalDamage);
    }
}

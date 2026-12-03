using UnityEngine;
namespace Lab6.ItemGeneration
{
    public class AmmoItem : ItemBase
    {
        [SerializeField] private Weapons.WeaponType weaponType = Weapons.WeaponType.MachineGun;
        [SerializeField] private int ammoAmount = 30;
        public override void Collect(GameObject collector)
        {
            var weapons = collector.GetComponent<Weapons.WeaponController>();
            if (weapons == null) return;
            weapons.AddAmmo(weaponType, ammoAmount);
            Destroy(gameObject);
        }
    }
}

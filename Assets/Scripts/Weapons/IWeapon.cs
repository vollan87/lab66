namespace Lab6.Weapons
{
    public interface IWeapon
    {
        WeaponType Type { get; }
        bool TryShoot();
        void AddAmmo(int amount);
        int CurrentAmmo { get; }
    }
}

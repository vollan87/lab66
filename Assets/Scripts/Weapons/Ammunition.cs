using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lab6.Weapons
{
    [Serializable]
    public class AmmoEntry
    {
        public WeaponType type;
        public int amount;
    }

    public class Ammunition : MonoBehaviour
    {
        [SerializeField] private List<AmmoEntry> startingAmmo = new List<AmmoEntry>();
        private readonly Dictionary<WeaponType, int> ammo = new Dictionary<WeaponType, int>();

        private void Awake()
        {
            foreach (var entry in startingAmmo)
                ammo[entry.type] = Mathf.Max(0, entry.amount);
        }

        public int GetAmmo(WeaponType type) => ammo.TryGetValue(type, out int value) ? value : 0;

        public bool Consume(WeaponType type, int amount)
        {
            int current = GetAmmo(type);
            if (current < amount) return false;
            ammo[type] = current - amount;
            return true;
        }

        public void Add(WeaponType type, int amount)
        {
            ammo[type] = GetAmmo(type) + Mathf.Max(0, amount);
        }
    }
}

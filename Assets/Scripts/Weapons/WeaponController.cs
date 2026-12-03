using UnityEngine;

namespace Lab6.Weapons
{
    public class WeaponController : MonoBehaviour
    {
        [SerializeField] private AbstractWeapon[] weapons;
        [SerializeField] private Ammunition ammunition;
        private int currentIndex;

        private AbstractWeapon Current => weapons != null && weapons.Length > 0 ? weapons[currentIndex] : null;

        private void Update()
        {
            if (weapons == null || weapons.Length == 0) return;
            float scroll = Input.mouseScrollDelta.y;
            if (scroll > 0f) SelectNext();
            else if (scroll < 0f) SelectPrevious();

            for (int i = 0; i < Mathf.Min(3, weapons.Length); i++)
                if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i))) SelectWeapon(i);

            if (Input.GetMouseButton(0) && Current != null)
            {
                if (Current.CurrentAmmo > 0) Current.TryShoot();
                else if (ammunition != null && ammunition.Consume(Current.Type, 1)) Current.AddAmmo(1);
            }
        }

        public void SelectNext() => SelectWeapon((currentIndex + 1) % weapons.Length);
        public void SelectPrevious() => SelectWeapon((currentIndex - 1 + weapons.Length) % weapons.Length);

        public void SelectWeapon(int index)
        {
            if (weapons == null || index < 0 || index >= weapons.Length) return;
            currentIndex = index;
            for (int i = 0; i < weapons.Length; i++)
                if (weapons[i] != null) weapons[i].gameObject.SetActive(i == currentIndex);
        }

        public void AddAmmo(WeaponType type, int amount)
        {
            if (ammunition != null) ammunition.Add(type, amount);
            if (Current != null && Current.Type == type) Current.AddAmmo(amount);
        }
    }
}

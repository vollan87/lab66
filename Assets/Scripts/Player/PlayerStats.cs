using UnityEngine;

namespace Lab6.Player
{
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private float damageMultiplier = 1f;
        public float DamageMultiplier => damageMultiplier;

        public void AddDamageMultiplier(float value)
        {
            damageMultiplier = Mathf.Max(0.1f, damageMultiplier + value);
        }
    }
}

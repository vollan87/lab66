using UnityEngine;

namespace Lab6.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth = 100f;
        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;

        private void Awake() => currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        public void TakeDamage(float amount)
        {
            currentHealth = Mathf.Max(0f, currentHealth - Mathf.Abs(amount));
            if (currentHealth <= 0f) Debug.Log("Игрок погиб");
        }

        public void Heal(float amount) => currentHealth = Mathf.Min(maxHealth, currentHealth + Mathf.Abs(amount));
    }
}

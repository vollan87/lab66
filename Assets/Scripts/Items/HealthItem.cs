using UnityEngine;
namespace Lab6.ItemGeneration
{
    public class HealthItem : ItemBase
    {
        [SerializeField] private float healAmount = 25f;
        public override void Collect(GameObject collector)
        {
            var health = collector.GetComponent<Lab6.Player.PlayerHealth>();
            if (health == null || health.CurrentHealth >= health.MaxHealth) return;
            health.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}

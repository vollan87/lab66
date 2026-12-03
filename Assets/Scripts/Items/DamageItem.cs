using UnityEngine;
namespace Lab6.ItemGeneration
{
    public class DamageItem : ItemBase
    {
        [SerializeField] private float bonus = 0.25f;
        public override void Collect(GameObject collector)
        {
            var stats = collector.GetComponent<Lab6.Player.PlayerStats>();
            if (stats == null) return;
            stats.AddDamageMultiplier(bonus);
            Destroy(gameObject);
        }
    }
}

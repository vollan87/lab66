using UnityEngine;

namespace Lab6.Enemies
{
    public class ChaserEnemy : AbstractEnemy
    {
        [SerializeField] private float attackDistance = 1.6f;
        [SerializeField] private float attackDamage = 10f;
        [SerializeField] private float attackCooldown = 1.2f;
        private float nextAttack;

        protected override void UpdateState()
        {
            if (target == null) return;
            float distance = Vector3.Distance(transform.position, target.position);
            if (distance > attackDistance) MoveTo(target.position);
            else
            {
                StopMoving();
                Vector3 look = target.position - transform.position;
                look.y = 0f;
                if (look.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(look);
                if (Time.time >= nextAttack)
                {
                    nextAttack = Time.time + attackCooldown;
                    if (animator != null) animator.SetTrigger("Attack");
                    else ApplyAttackDamage();
                }
            }
        }

        // Назначьте этот метод событием анимации в конце удара.
        public void ApplyAttackDamage()
        {
            if (target == null || Vector3.Distance(transform.position, target.position) > attackDistance + 0.4f) return;
            var health = target.GetComponent<Lab6.Player.PlayerHealth>();
            if (health != null) health.TakeDamage(attackDamage);
        }
    }
}

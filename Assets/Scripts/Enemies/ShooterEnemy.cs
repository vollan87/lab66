using UnityEngine;

namespace Lab6.Enemies
{
    public class ShooterEnemy : AbstractEnemy
    {
        [SerializeField] private float preferredDistance = 8f;
        [SerializeField] private float attackRange = 14f;
        [SerializeField] private float attackDamage = 8f;
        [SerializeField] private float fireCooldown = 2f;
        [SerializeField] private LayerMask hitMask = ~0;
        private float nextShot;

        protected override void UpdateState()
        {
            if (target == null) return;
            Vector3 offset = target.position - transform.position;
            float distance = offset.magnitude;
            if (distance > preferredDistance + 1f) MoveTo(target.position);
            else if (distance < preferredDistance - 1f) MoveTo(transform.position - offset.normalized * 3f);
            else StopMoving();

            Vector3 direction = offset;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(direction);

            if (distance <= attackRange && Time.time >= nextShot)
            {
                nextShot = Time.time + fireCooldown;
                if (Physics.Raycast(transform.position + Vector3.up, direction.normalized, out RaycastHit hit, attackRange, hitMask))
                    if (hit.transform == target || hit.transform.IsChildOf(target))
                    {
                        var health = target.GetComponent<Lab6.Player.PlayerHealth>();
                        if (health != null) health.TakeDamage(attackDamage);
                    }
            }
        }
    }
}

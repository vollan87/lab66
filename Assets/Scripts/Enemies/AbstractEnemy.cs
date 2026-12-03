using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Lab6.Combat;

namespace Lab6.Enemies
{
    [RequireComponent(typeof(NavMeshAgent), typeof(Collider))]
    public abstract class AbstractEnemy : MonoBehaviour, IEnemy
    {
        [SerializeField] protected float maxHealth = 40f;
        [SerializeField] protected float moveSpeed = 3f;
        [SerializeField] protected float dropChance = 0.25f;
        [SerializeField] protected ItemGeneration.ItemGenerator itemGenerator;
        protected Transform target;
        protected NavMeshAgent agent;
        protected Animator animator;
        protected float health;
        protected bool dead;
        protected readonly EnemyStateMachine stateMachine = new EnemyStateMachine();

        protected virtual void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponentInChildren<Animator>();
            agent.speed = moveSpeed;
            health = maxHealth;
        }

        protected virtual void Update()
        {
            if (!dead) UpdateState();
            stateMachine.Tick();
        }

        public void SetTarget(Transform value) => target = value;
        protected abstract void UpdateState();

        public virtual void TakeDamage(float amount)
        {
            if (dead) return;
            health -= Mathf.Abs(amount);
            if (animator != null) animator.SetTrigger("Hit");
            if (health <= 0f) Die();
        }

        protected virtual void Die()
        {
            if (dead) return;
            dead = true;
            StopMoving();
            if (animator != null) animator.SetTrigger("Death");
            if (itemGenerator != null && Random.value <= dropChance)
                itemGenerator.GenerateItem(transform.position);
            StartCoroutine(DestroyAfterDeath());
        }

        private IEnumerator DestroyAfterDeath()
        {
            yield return new WaitForSeconds(2f);
            Destroy(gameObject);
        }

        public void StopMoving()
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh) agent.isStopped = true;
        }

        public void ResumeMoving()
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh) agent.isStopped = false;
        }

        protected void MoveTo(Vector3 position)
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh) agent.SetDestination(position);
            if (animator != null) animator.SetFloat("Speed", agent != null ? agent.velocity.magnitude : 0f);
        }
    }
}

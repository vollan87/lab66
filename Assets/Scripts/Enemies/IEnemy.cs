using Lab6.Combat;

namespace Lab6.Enemies
{
    public interface IEnemy : IDamageable
    {
        void SetTarget(UnityEngine.Transform target);
        void StopMoving();
        void ResumeMoving();
    }
}

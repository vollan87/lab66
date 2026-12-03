using UnityEngine;

namespace Lab6.Enemies
{
    public abstract class EnemyFactory : MonoBehaviour
    {
        public abstract IEnemy CreateEnemy(Vector3 position, Transform target);
    }

    public class PrefabEnemyFactory : EnemyFactory
    {
        [SerializeField] private AbstractEnemy enemyPrefab;
        public override IEnemy CreateEnemy(Vector3 position, Transform target)
        {
            if (enemyPrefab == null) return null;
            AbstractEnemy enemy = Instantiate(enemyPrefab, position, Quaternion.identity);
            enemy.SetTarget(target);
            return enemy;
        }
    }
}

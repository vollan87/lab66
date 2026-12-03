using System.Collections;
using UnityEngine;

namespace Lab6.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private EnemyFactory[] factories;
        [SerializeField] private Transform player;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private float spawnInterval = 4f;
        [SerializeField] private int maxAlive = 12;
        private int alive;

        private IEnumerator Start()
        {
            while (true)
            {
                yield return new WaitForSeconds(spawnInterval);
                if (alive >= maxAlive || factories == null || factories.Length == 0) continue;
                EnemyFactory factory = factories[Random.Range(0, factories.Length)];
                if (factory == null) continue;
                Vector3 position = spawnPoints != null && spawnPoints.Length > 0
                    ? spawnPoints[Random.Range(0, spawnPoints.Length)].position
                    : transform.position + Random.insideUnitSphere * 8f;
                position.y = transform.position.y;
                IEnemy enemy = factory.CreateEnemy(position, player);
                if (enemy == null) continue;
                alive++;
                var component = enemy as MonoBehaviour;
                if (component != null) StartCoroutine(TrackLifetime(component.gameObject));
            }
        }

        private IEnumerator TrackLifetime(GameObject enemy)
        {
            while (enemy != null) yield return null;
            alive = Mathf.Max(0, alive - 1);
        }
    }
}

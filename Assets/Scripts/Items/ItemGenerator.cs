using System;
using UnityEngine;
namespace Lab6.ItemGeneration
{
    [Serializable]
    public class ItemFactoryChance
    {
        public ItemFactory factory;
        [Min(0f)] public float weight = 1f;
    }

    public class ItemGenerator : MonoBehaviour
    {
        [SerializeField] private ItemFactoryChance[] factories;
        [SerializeField] private float randomSpawnRadius = 0.5f;

        public IItem GenerateItem(Vector3 position)
        {
            ItemFactory factory = ChooseFactory();
            if (factory == null) return null;
            Vector2 offset = UnityEngine.Random.insideUnitCircle * randomSpawnRadius;
            position += new Vector3(offset.x, 0f, offset.y);
            return factory.CreateItem(position);
        }

        private ItemFactory ChooseFactory()
        {
            if (factories == null || factories.Length == 0) return null;
            float total = 0f;
            foreach (var entry in factories)
                if (entry.factory != null) total += Mathf.Max(0f, entry.weight);
            if (total <= 0f) return null;
            float roll = UnityEngine.Random.value * total;
            foreach (var entry in factories)
            {
                if (entry.factory == null) continue;
                roll -= Mathf.Max(0f, entry.weight);
                if (roll <= 0f) return entry.factory;
            }
            return null;
        }
    }
}

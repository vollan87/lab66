using UnityEngine;
namespace Lab6.ItemGeneration
{
    public abstract class ItemFactory : MonoBehaviour
    {
        public abstract IItem CreateItem(Vector3 position);
    }

    public class PrefabItemFactory : ItemFactory
    {
        [SerializeField] private ItemBase itemPrefab;
        public override IItem CreateItem(Vector3 position)
        {
            if (itemPrefab == null) return null;
            ItemBase item = Instantiate(itemPrefab, position, Quaternion.identity);
            item.SetPosition(position);
            return item;
        }
    }
}

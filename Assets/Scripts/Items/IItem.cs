using UnityEngine;
namespace Lab6.ItemGeneration
{
    public interface IItem
    {
        void SetPosition(Vector3 position);
        void Collect(GameObject collector);
    }
}

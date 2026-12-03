using UnityEngine;
namespace Lab6.ItemGeneration
{
    [RequireComponent(typeof(Collider))]
    public abstract class ItemBase : MonoBehaviour, IItem
    {
        protected virtual void Awake() { GetComponent<Collider>().isTrigger = true; }
        public void SetPosition(Vector3 position) => transform.position = position;
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) Collect(other.gameObject);
        }
        public abstract void Collect(GameObject collector);
    }
}

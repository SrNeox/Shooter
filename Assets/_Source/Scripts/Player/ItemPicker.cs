using _Source.Scripts.InventorySystem;
using UnityEngine;

namespace _Source.Scripts.Player
{
    public class ItemPicker : MonoBehaviour
    {
        private InventoryManager _inventoryManager;

        public void Initialized(InventoryManager inventoryManager)
        {
            _inventoryManager =  inventoryManager;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Item.Item picker))
            {
                int remainder = _inventoryManager.TryAddItem(picker);

                if (remainder <= 0)
                {
                    Destroy(other.gameObject);
                }
            }
        }
    }
}

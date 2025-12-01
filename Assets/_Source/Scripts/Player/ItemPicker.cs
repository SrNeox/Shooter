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

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.TryGetComponent(out Item.Item picker))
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

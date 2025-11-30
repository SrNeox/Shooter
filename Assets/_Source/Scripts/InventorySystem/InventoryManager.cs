using System.Collections.Generic;
using _Source.Scripts.SaveData;
using UnityEngine;

namespace _Source.Scripts.InventorySystem
{
    public class InventoryManager : MonoBehaviour
    {
        [SerializeField] private InventoryMenu _inventoryMenu;
        [SerializeField] private ItemSlot[] _itemSlots;

        public ItemSlot[] ItemSlots => _itemSlots;

        private bool _isMenuActive;
        private bool _isFullInventory;

        private void Start()
        {
            DisableInventoryMenu();
            SubscribeSlot();
        }

        public void LoadData(DataInventory dataInventory)
        {
            if (dataInventory == null) return;
        
            List<DataSlot> slots = dataInventory.ItemSlots;

            int count = Mathf.Min(_itemSlots.Length, slots.Count);
            
            for (int i = 0; i < count; i++)
            {
                _itemSlots[i].LoadInfoSlot(slots[i]);
            }
        }

        public int TryAddItem(Item.Item item)
        {
            int remainder = item.ItemInfo.Count;

            for (int i = 0; i < _itemSlots.Length && remainder > 0; i++)
            {
                if (_itemSlots[i].ItemName == item.ItemInfo.Name && !_itemSlots[i].IsFullSlot)
                {
                    remainder = _itemSlots[i].AddItem(item);
                }
            }

            for (int i = 0; i < _itemSlots.Length && remainder > 0; i++)
            {
                if (!_itemSlots[i].IsBusy)
                {
                    remainder = _itemSlots[i].AddNewItem(item);
                }
            }

            return remainder;
        }

        public void OpenInventoryMenu()
        {
            if (_isMenuActive)
                DisableInventoryMenu();
            else
                EnableInventoryMenu();
        }

        private void EnableInventoryMenu()
        {
            _inventoryMenu.gameObject.SetActive(true);
            _isMenuActive = true;
            Time.timeScale = 0;
        }

        private void DisableInventoryMenu()
        {
            _inventoryMenu.gameObject.SetActive(false);
            _isMenuActive = false;
            Time.timeScale = 1;
        }

        private void DeselectAllSlots()
        {
            foreach (var slot in _itemSlots)
            {
                slot.DisableSelected();
            }
        }

        private void SubscribeSlot()
        {
            foreach (var slot in _itemSlots)
            {
                slot.OnClearSelected += DeselectAllSlots;
            }
        }
    }
}
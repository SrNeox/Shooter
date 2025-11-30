using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Source.Scripts.InventorySystem
{
    public class ItemDescription : MonoBehaviour
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _storyText;
        [Space(5)] 
        [SerializeField] private InventoryManager _inventoryManagers;
        [SerializeField] private Button _button;

        private Sprite _spriteDefault;
        private ItemSlot _itemSlot;

        private void Start()
        {
            SubscribeSlot();
            _spriteDefault = _iconImage.sprite;
            _button.onClick.AddListener(RemoveItem);
        }

        private void Fill(ItemSlot slot)
        {
            _iconImage.sprite = slot.ItemImage.sprite;
            _nameText.text = slot.ItemName;
            _storyText.text = slot.ItemDescriptionText;
            _itemSlot = slot;
        }

        private void SubscribeSlot()
        {
            foreach (var slot in _inventoryManagers.ItemSlots)
            {
                slot.OnItemSelected += Fill;
            }
        }
    
        private void RemoveItem()
        {
            _itemSlot.RemoveOneItem();
        }

        private void OnDestroy()
        {
            foreach (var slot in _inventoryManagers.ItemSlots)
            {
                slot.OnItemSelected -= Fill;
            }
        }
    }
}
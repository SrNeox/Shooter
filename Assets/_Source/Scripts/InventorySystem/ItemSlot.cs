using System;
using _Source.Scripts.SaveData;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Source.Scripts.InventorySystem
{
    public class ItemSlot : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image _itemImage;
        [SerializeField] private Image _selectedShader;
        [SerializeField] private Sprite _defaultImage;
        [SerializeField] private TextMeshProUGUI _countText;
        [SerializeField] private InventoryManager _inventoryManager;

        private string _name;
        private string _descriptionText;
        private bool _isBusy = false;
        private bool _isFullSlot = false;
        private int _currentCount = 0;
        private int _maxCountItem = 0;
        private string _imageAsset;

        public Image ItemImage => _itemImage;
        public string ItemSpriteAsset => _imageAsset;
        public string ItemName => _name;
        public string ItemDescriptionText => _descriptionText;
        public bool IsFullSlot => _isFullSlot;
        public bool IsBusy => _isBusy;
        public int CurrentCount => _currentCount;
        public int MaxCountItem => _maxCountItem;

        public event Action OnClearSelected;
        public event Action<ItemSlot> OnItemSelected;

        public int AddNewItem(Item.Item item)
        {
            int remainder = 0;

            if (_isBusy == false)
            {
                _imageAsset = item.ItemInfo.SpriteAsset.RuntimeKey.ToString();
                _name = item.ItemInfo.Name;
                _descriptionText = item.ItemInfo.Description;
                _currentCount += item.ItemInfo.Count;
                _maxCountItem = item.ItemInfo.MaxQuantity;

                remainder = ClampToMaxQuantity(item, remainder);

                ImageVerification();
                UpdateCount();

                _isBusy = true;
            }

            return remainder;
        }

        public int AddItem(Item.Item item)
        {
            int remainder = 0;

            if (item != null && item.ItemInfo.Name == _name)
            {
                _currentCount += item.ItemInfo.Count;
                remainder = ClampToMaxQuantity(item, remainder);
                UpdateCount();
                return remainder;
            }

            return item.ItemInfo.Count;
        }

        public void LoadInfoSlot(DataSlot slot)
        {
            _name = slot.Name;
            _descriptionText = slot.DescriptionText;
            _isBusy = slot.IsBusy;
            _isFullSlot = slot.IsFullSlot;
            _currentCount = slot.CurrentCountSlot;
            _maxCountItem = slot.MaxCountItem;
            _imageAsset = slot.ItemSprite;

            ImageVerification();
            UpdateCount();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                OnLeftClick();
            }
        }

        private void OnLeftClick()
        {
            OnItemSelected?.Invoke(this);
            EnableSelected();
        }

        public void RemoveOneItem()
        {
            if (_currentCount > 0)
            {
                _currentCount--;
            }

            if (_currentCount <= 0)
            {
                _name = string.Empty;
                _descriptionText = string.Empty;
                _currentCount = 0;
                _isBusy = false;
                _isFullSlot = false;
                _itemImage.sprite = _defaultImage;
                OnItemSelected?.Invoke(this);
            }

            if (_currentCount < _maxCountItem)
            {
                _isFullSlot = false;
            }

            UpdateCount();
        }

        public void DisableSelected()
        {
            _selectedShader.enabled = false;
        }

        private void EnableSelected()
        {
            if (_currentCount <= 0) return;

            OnClearSelected?.Invoke();
            _selectedShader.enabled = true;
        }

        private void ImageVerification()
        {
            if (!string.IsNullOrEmpty(_imageAsset))
            {
                _itemImage.sprite = AddressableLoad.LoadSprite(_imageAsset);
            }
            else
            {
                _itemImage.sprite = _defaultImage;
            }
        }

        private void UpdateCount()
        {
            SetStateCountText();
            _countText.text = $"{_currentCount}/{_maxCountItem}";
        }

        private void SetStateCountText()
        {
            if (_currentCount > 1)
            {
                _countText.enabled = true;
            }
            else
            {
                _countText.enabled = false;
            }
        }

        private int ClampToMaxQuantity(Item.Item item, int remainder)
        {
            if (_currentCount > item.ItemInfo.MaxQuantity)
            {
                remainder = _currentCount - item.ItemInfo.MaxQuantity;
                _currentCount = item.ItemInfo.MaxQuantity;
                _isFullSlot = true;
            }

            return remainder;
        }
    }
}
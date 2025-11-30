using UnityEngine;

namespace _Source.Scripts.Item
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class Item : MonoBehaviour
    {
        [SerializeField] private ItemInfo _itemInfo;
    
        private SpriteRenderer _spriteRenderer;
    
        public ItemInfo ItemInfo => _itemInfo;

        private void Start()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _spriteRenderer.sprite = AddressableLoad.LoadSprite(_itemInfo.SpriteAsset.RuntimeKey.ToString());
        }
    }
}
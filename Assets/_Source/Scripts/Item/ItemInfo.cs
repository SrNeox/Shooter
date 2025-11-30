using UnityEngine;
using UnityEngine.AddressableAssets;

namespace _Source.Scripts.Item
{
    [CreateAssetMenu(fileName = "Item", menuName = "ItemInfo")]
    public class ItemInfo : ScriptableObject
    {
        [SerializeField] private AssetReferenceSprite _spriteAsset;
        [SerializeField] private string _name;
        [SerializeField] private string _descriptionText;
        [SerializeField] private int _count;
        [SerializeField] private int _maxQuantity;

        public AssetReferenceSprite SpriteAsset => _spriteAsset;
        public string Name => _name;
        public string Description => _descriptionText;
        public int Count => _count;
        public int MaxQuantity => _maxQuantity;
    }
}
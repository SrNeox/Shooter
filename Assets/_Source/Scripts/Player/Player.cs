using _Source.Scripts.InventorySystem;
using _Source.Scripts.SaveData;
using UnityEngine;
using UnityEngine.UI;

namespace _Source.Scripts.Player
{
    [RequireComponent(typeof(HealthSystem), typeof(ItemPicker),typeof(PlayerMover))]
    public class Player : MonoBehaviour
    {
        [Header("PlayerMover")] 
        [SerializeField] private Joystick _joystick;
        [SerializeField] private float _speed = 5f;

        [Space(5), Header("HealthSystem")] 
        [SerializeField] private int _health = 100;
        [SerializeField] private Slider _slider;

        [Space(5), Header("ItemPicker")] 
        [SerializeField] private InventoryManager _inventoryManager;
        
        private PlayerMover _mover;
        private HealthSystem _healthSystem;
        private ItemPicker _itemPicker;
        
        public int CurrentHealth => _healthSystem.CurrentHealth;
        public InventoryManager Inventory => _inventoryManager;
        public Transform CurrentPosition => transform;

        private void Awake()
        {
            _mover = GetComponent<PlayerMover>();
            _healthSystem = GetComponent<HealthSystem>();
            _itemPicker = GetComponent<ItemPicker>();
        }
        
        private void Start()
        {
            _mover.Initialized(_speed, _joystick);
            _healthSystem.Initialize(_health, _slider);
            _itemPicker.Initialized(_inventoryManager);
        }

        public void LoadData(DataPlayer dataPlayer)
        {
            if (dataPlayer == null) return;
            
            _healthSystem.Initialize(dataPlayer.CurrentHealth,_slider);
            transform.position = dataPlayer.Position;
        }
    }
}
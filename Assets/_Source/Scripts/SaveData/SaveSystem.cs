using System.Collections.Generic;
using System.IO;
using _Source.Scripts.InventorySystem;
using UnityEngine;

namespace _Source.Scripts.SaveData
{
    public class SaveSystem : MonoBehaviour
    {
        [SerializeField] private Player.Player _player;
        [SerializeField] private InventoryManager _inventoryManager;

        private string _pathInventory;
        private string _pathPlayer;

        private void Start()
        {
            _pathInventory = Path.Combine(Application.persistentDataPath, "save.inventory.json");
            _pathPlayer = Path.Combine(Application.persistentDataPath, "save.player.json");
        }

        public void SaveData()
        {
            DataInventory dataInventory = new DataInventory();
            DataPlayer dataPlayer = new DataPlayer();
            List<DataSlot> dataSlots = new List<DataSlot>();
            ItemSlot[] itemSlots = _inventoryManager.ItemSlots;

            foreach (ItemSlot slot in itemSlots)
            {
                if (slot == null) return;

                DataSlot data = new DataSlot();
                data.ItemSprite = slot.ItemSpriteAsset;
                data.Name = slot.ItemName;
                data.DescriptionText = slot.ItemDescriptionText;
                data.IsBusy = slot.IsBusy;
                data.IsFullSlot = slot.IsFullSlot;
                data.CurrentCountSlot = slot.CurrentCount;
                data.MaxCountItem = slot.MaxCountItem;

                dataSlots.Add(data);
            }

            dataPlayer.CurrentHealth = _player.CurrentHealth;
            dataPlayer.Position = _player.transform.position;
            dataInventory.ItemSlots = dataSlots;

            string jsonPlayer = JsonUtility.ToJson(dataPlayer, true);
            string jsonInventory = JsonUtility.ToJson(dataInventory, true);

            File.WriteAllText(_pathPlayer, jsonPlayer);
            File.WriteAllText(_pathInventory, jsonInventory);
        }

        public void LoadData()
        {
            _player.LoadData(LoadDataPlayer());
            _inventoryManager.LoadData(LoadDataInventory());
        }

        private DataInventory LoadDataInventory()
        {
            if (File.Exists(_pathInventory))
            {
                string jsonInventory = File.ReadAllText(_pathInventory);
                DataInventory dataInventory = JsonUtility.FromJson<DataInventory>(jsonInventory);
                return dataInventory;
            }
            
            return null;
        }

        private DataPlayer LoadDataPlayer()
        {
            if (File.Exists(_pathPlayer))
            {
                string jsonPlayer = File.ReadAllText(_pathPlayer);
                DataPlayer dataPlayer = JsonUtility.FromJson<DataPlayer>(jsonPlayer);
                return dataPlayer;
            }

            return null;
        }
    }

    [System.Serializable]
    public class DataPlayer
    {
        public int CurrentHealth;
        public Vector2 Position;
    }

    [System.Serializable]
    public class DataInventory
    {
        public List<DataSlot> ItemSlots;
    }

    [System.Serializable]
    public class DataSlot
    {
        public string ItemSprite;
        public string Name;
        public string DescriptionText;
        public bool IsBusy;
        public bool IsFullSlot;
        public int CurrentCountSlot;
        public int MaxCountItem;
    }
}
using _Source.Scripts.Player;
using UnityEngine;

namespace _Source.Scripts.Enemy
{
    public class DropItem : MonoBehaviour
    {
        [SerializeField] private Item.Item[] _item;
        [SerializeField] private HealthSystem _healthSystem;

        private void Start()
        {
            _healthSystem.IsHealthOver += Throw;
        }

        private void OnDestroy()
        {
            _healthSystem.IsHealthOver -= Throw;
        }

        private void Throw()
        {
            int random = Random.Range(0, _item.Length);
        
            Instantiate(_item[random], transform.position, Quaternion.identity);
        }
    }
}

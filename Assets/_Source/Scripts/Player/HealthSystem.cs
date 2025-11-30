using System;
using UnityEngine;
using UnityEngine.UI;

namespace _Source.Scripts.Player
{
    public class HealthSystem : MonoBehaviour
    {
        private int _health;
        private Slider _slider;

        public event Action IsHealthOver;
        
        public int CurrentHealth => _health;

        public void Initialize(int health, Slider slider)
        {
            _health = health;
            _slider = slider;
            
            _slider.value = _health;
        }

        public void TakeDamage(int damage)
        {
            if (_health > 0)
            {
                _health -= damage;
                _slider.value = _health;
            }

            if (_health <= 0)
            {
                IsHealthOver?.Invoke();
                Destroy(gameObject);
            }
        }
    }
}
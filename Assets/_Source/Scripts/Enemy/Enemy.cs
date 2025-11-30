using System;
using _Source.Scripts.Player;
using UnityEngine;
using UnityEngine.UI;

namespace _Source.Scripts.Enemy
{
    [RequireComponent(typeof(HealthSystem))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private int _damage;
        [SerializeField] private int _health = 100;
        [SerializeField] private Slider _slider;

        private HealthSystem _healthSystem;

        private void Start()
        {
            _healthSystem = GetComponent<HealthSystem>();
            _healthSystem.Initialize(_health, _slider);
        }

        private void OnCollisionStay2D(Collision2D other)
        {
            if (other.gameObject.TryGetComponent(out PlayerMover player))
            {
                player.TryGetComponent(out HealthSystem health);

                health.TakeDamage(_damage);
            }
        }
    }
}
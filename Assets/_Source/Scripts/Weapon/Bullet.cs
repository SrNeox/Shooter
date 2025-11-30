using _Source.Scripts.Player;
using UnityEngine;

namespace _Source.Scripts.Weapon
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        private float _speed;
        private int _damage;
        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }
    
        public void Initialize(float speed, int damage, Vector2 direction)
        {
            _speed = speed;
            _damage = damage;
            if (_rb == null) _rb = GetComponent<Rigidbody2D>();
            _rb.velocity = direction.normalized * _speed;
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.TryGetComponent<Enemy.Enemy>(out Enemy.Enemy enemy))
            {
                var health = enemy.GetComponent<HealthSystem>();
                if (health != null) health.TakeDamage(_damage);
            }

            Destroy(gameObject);
        }

        private void OnBecameInvisible()
        {
            Destroy(gameObject);
        }
    }
}
using System;
using UnityEngine;

namespace _Source.Scripts.Weapon
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private Bullet _prefab;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _fireRate = 0.2f;
        [SerializeField] private float _speed = 10f;
        [SerializeField] private int _damage = 10;
        [SerializeField] private int _ammo = 30;

        private float _nextFireTime;
    
        public int Ammo => _ammo;

        public event Action OnFire;

        public void Shoot()
        {
            if (Time.time < _nextFireTime || _ammo <= 0) 
                return;

            _nextFireTime = Time.time + _fireRate;

            var bullet = Instantiate(_prefab, _firePoint.position, _firePoint.rotation);
            bullet.Initialize(_speed, _damage, _firePoint.right);
        
            _ammo--;
        
            OnFire?.Invoke();
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.TryGetComponent(out Enemy.Enemy _))
            {
                Vector2 dir = (other.transform.position - transform.position);

                if (dir != Vector2.zero)
                    transform.right = dir;
            }
        }
    }
}
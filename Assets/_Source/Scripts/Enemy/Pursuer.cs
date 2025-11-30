using _Source.Scripts.Player;
using UnityEngine;

namespace _Source.Scripts.Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Pursuer : MonoBehaviour
    {
        [SerializeField] private float _speed = 2;

        private Transform _player;
        private Rigidbody2D _rigidbody2D;

        private void Start()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerMover player))
            {
                _player = player.transform;
            }
        }

        private void FixedUpdate()
        {
            if (_player == null) return;

            Vector2 direction = (_player.position - transform.position).normalized;
            Vector2 newPos = _rigidbody2D.position + direction * (_speed * Time.fixedDeltaTime);

            _rigidbody2D.MovePosition(newPos);
        }
    }
}
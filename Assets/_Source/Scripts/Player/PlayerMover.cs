using UnityEngine;

namespace _Source.Scripts.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMover : MonoBehaviour
    {
        private float _speed = 5f;
        private bool _faceRight = true;

        private Joystick _joystick;
        private Rigidbody2D _rigidbody;
        private Vector2 _inputDirection;
        
        private void Update()
        {
            InputJoystick();
        }

        private void FixedUpdate()
        {
            Reflect();

            _rigidbody.velocity = _inputDirection * _speed;
        }

        public void Initialized(float speed, Joystick joystick)
        {
            _speed = speed;
            _joystick = joystick;

            _rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Reflect()
        {
            if (_inputDirection.x > 0 && !_faceRight || _inputDirection.x < 0 && _faceRight)
            {
                transform.Rotate(0f, 180f, 0f);
                _faceRight = !_faceRight;
            }
        }


        private void InputJoystick()
        {
            _inputDirection = new Vector2(_joystick.Horizontal, _joystick.Vertical);
        }
    }
}
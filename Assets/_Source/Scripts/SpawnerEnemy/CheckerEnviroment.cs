using UnityEngine;

namespace _Source.Scripts
{
    public class CheckerEnviroment : MonoBehaviour
    {
        private bool _freePosition = false;
    
        public bool FreePosition => _freePosition;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null)
            {
                _freePosition = false;
            }
            else
            {
                _freePosition = true;
            }
        }
    }
}

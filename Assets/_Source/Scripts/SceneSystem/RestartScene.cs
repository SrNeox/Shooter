using _Source.Scripts.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Source.Scripts.SceneSystem
{
    public class RestartScene : MonoBehaviour
    {
        [SerializeField] private HealthSystem _health;

        private void Start()
        {
            _health.IsHealthOver += Restart;
        }

        private void OnDestroy()
        {
            _health.IsHealthOver -= Restart;
        }

        private void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}

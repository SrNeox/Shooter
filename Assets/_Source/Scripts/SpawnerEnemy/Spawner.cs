using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

namespace _Source.Scripts
{
    public class Spawner : MonoBehaviour
    {
        [SerializeField] private int _countEnemyStart = 3;
        [SerializeField] private Enemy.Enemy _enemy;
        [SerializeField] private Tilemap _tileMap;

        private void Start()
        {
            for (int i = 0; i < _countEnemyStart; i++)
            {
                Enemy();
            }
        }

        private Vector3 GetRandomPosition()
        {
            BoundsInt bounds = _tileMap.cellBounds;
            Vector3Int spawnPosition;

            do
            {
                int x = Random.Range(bounds.xMin, bounds.xMax);
                int y = Random.Range(bounds.yMin, bounds.yMax);
                
                spawnPosition = new Vector3Int(x, y, 0);
                
            } while (!_tileMap.HasTile(spawnPosition));

            return _tileMap.GetCellCenterWorld(spawnPosition);
        }

        private void Enemy()
        {
            Vector3 position;
            int attempts = 0;

            do
            {
                attempts++;
                position = GetRandomPosition();
                
            } while (!IsFreePosition(position) && attempts < 50);
            
            Instantiate(_enemy, position, Quaternion.identity);
        }
        
        private bool IsFreePosition(Vector3 position, float radius = 3f)
        {
            Collider2D hit = Physics2D.OverlapCircle(position, radius);
            return hit == null;
        }
        
    }
}
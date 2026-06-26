using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab;

    [SerializeField] private Transform _spawnPoint;

    private Transform _enemiesFolder;

    public GameObject SpawnEnemy()
    {
        if (_enemiesFolder == null)
        {
            _enemiesFolder = MapLocator.Instance.EnemiesFolder;
        }

        GameObject enemy = Instantiate(_enemyPrefab, _spawnPoint.position, Quaternion.identity, _enemiesFolder);
        MapLocator.Instance.AddEnemy(enemy);

        return enemy;
    }
}

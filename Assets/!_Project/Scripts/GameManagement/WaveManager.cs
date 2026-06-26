using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private List<WaveConfig> _waves;

    [SerializeField] private List<EnemySpawner> _spawners;

    public UnityEvent AllWavesEndedEvent;

    private int _currentWaveIndex = -1;

    private bool _isActive = false;
    private bool _isSpawning = false;
    private bool _enemiesAlive = false;

    private void Awake()
    {
        _isActive = false;
        _isSpawning = false;
        _enemiesAlive = false;
        _currentWaveIndex = 0;
    }

    private void Start()
    {
        MapLocator.Instance?.NoEnemiesLeftEvent.AddListener(OnNoEnemiesLeft);
    }

    private void Update()
    {
        if (!_isSpawning && !_enemiesAlive && _isActive)
        {
            InitiateWave();
        }
    }

    public void OnSetActive(bool active)
    {
        _isActive = active;
    }

    public void CheckEnemiesAlive()
    {
        List<GameObject> enemies = MapLocator.Instance.GetEnemiesList();

        _enemiesAlive = (enemies.Count > 0);
    }

    public void OnNoEnemiesLeft()
    {
        if (!_isSpawning)
        {
            _enemiesAlive = false;
        }
    }

    private void InitiateWave()
    {
        StopAllCoroutines();
        if (_currentWaveIndex >= _waves.Count)
        {
            AllWavesEndedEvent.Invoke();
            _isActive = false;
            return;
        }

        _isSpawning = true;

        float interval = _waves[_currentWaveIndex].Interval;
        StartCoroutine(EnemySpawnCoroutine(interval));
    }

    private void FinishWave()
    {
        _isSpawning = false;
        _enemiesAlive = true;
        _currentWaveIndex += 1;
        StartCoroutine(EnemiesNumberCheckerCoroutine(2));
    }

    private IEnumerator EnemySpawnCoroutine(float delay)
    {
        int num = _waves[_currentWaveIndex].Number;
        
        for (int i = 0; i < num; i++)
        {
            int spawnerIndex = Random.Range(0, _spawners.Count);
            GameObject newEnemy = _spawners[spawnerIndex].SpawnEnemy();

            yield return new WaitForSeconds(delay);
        }

        FinishWave();
    }

    private IEnumerator EnemiesNumberCheckerCoroutine(float delay)
    {
        while (true)
        {
            CheckEnemiesAlive();
            yield return new WaitForSeconds(delay);
        }
    }
}

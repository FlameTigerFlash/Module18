using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class MapLocator : MonoBehaviour
{
    [SerializeField] private Transform _pylonsFolder;
    [SerializeField] private Transform _enemiesFolder;

    [SerializeField] private string _pylonTag = "Pylon";
    [SerializeField] private string _enemyTag = "Enemy";

    [SerializeField] private float _refreshCooldown = 10f;

    public UnityEvent NoEnemiesLeftEvent;
    public UnityEvent NoPylonsLeftEvent;

    public Transform PylonsFolder => _pylonsFolder;

    public Transform EnemiesFolder => _enemiesFolder;

    public static MapLocator Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject();
                go.AddComponent<MapLocator>();
                _instance = go.GetComponent<MapLocator>();
            }
            return _instance;
        }
        set
        {
            if (_instance != value)
            {
                _instance = value;
            }
        }
    }

    private static MapLocator _instance;

    private List<GameObject> _pylons = new List<GameObject>();
    private List<GameObject> _enemies = new List<GameObject>();

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
    }

    private void Start()
    {
        StartCoroutine(RefreshCoroutine(_refreshCooldown));
    }

    private void OnDestroy()
    {
        Instance = null;
        StopAllCoroutines();
    }

    public List<GameObject> GetPylonsList()
    {
        if (_pylons.Count == 0)
        {
            RefreshPylonsList();
        }
        return new List<GameObject>(_pylons);
    }

    public List<GameObject> GetEnemiesList()
    {
        if (_enemies.Count == 0)
        {
            RefreshEnemiesList();
        }
        return new List<GameObject>(_enemies);
    }

    public void AddPylon(GameObject pylon)
    {
        if (pylon == null || _pylons.Contains(pylon))
        {
            return;
        }

        _pylons.Add(pylon);
    }

    public void AddEnemy(GameObject enemy)
    {
        if (enemy == null || _enemies.Contains(enemy))
        {
            return;
        }

        _enemies.Add(enemy);
    }

    public void RemovePylon(GameObject pylon)
    {
        if (pylon == null || !_pylons.Contains(pylon))
        {
            return;
        }

        _pylons.Remove(pylon);

        if (_pylons.Count == 0)
        {
            NoPylonsLeftEvent.Invoke();
        }
    }

    public void RemoveEnemy(GameObject enemy)
    {
        if (enemy == null || !_enemies.Contains(enemy))
        {
            return;
        }

        _enemies.Remove(enemy);

        if (_enemies.Count == 0)
        {
            NoEnemiesLeftEvent.Invoke();
        }
    }

    public void RefreshPylonsList()
    {
        List<GameObject> newPylonsList = new List<GameObject>();

        if (_pylonsFolder == null)
        {
            GameObject.FindGameObjectsWithTag(_pylonTag, newPylonsList);
        }
        else
        {
            Transform[] allChildren = _pylonsFolder.GetComponentsInChildren<Transform>(true);

            foreach (Transform child in allChildren)
            {
                if (child.gameObject.CompareTag(_pylonTag))
                {
                    newPylonsList.Add(child.gameObject);
                }
            }
        }

        _pylons = new List<GameObject>(newPylonsList);

        if (_pylons.Count == 0)
        {
            NoPylonsLeftEvent.Invoke();
        }
    }

    public void RefreshEnemiesList()
    {
        List<GameObject> newEnemiesList = new List<GameObject>();

        if (_pylonsFolder == null)
        {
            GameObject.FindGameObjectsWithTag(_enemyTag, newEnemiesList);
        }
        else
        {
            Transform[] allChildren = _enemiesFolder.GetComponentsInChildren<Transform>(true);

            foreach (Transform child in allChildren)
            {
                if (child.CompareTag(_enemyTag))
                {
                    newEnemiesList.Add(child.gameObject);
                }
            }
        }

        _enemies = new List<GameObject>(newEnemiesList);

        if (_enemies.Count == 0)
        {
            NoEnemiesLeftEvent.Invoke();
        }
    }

    private IEnumerator RefreshCoroutine(float delay)
    {
        while (true)
        {
            RefreshPylonsList();
            RefreshEnemiesList();
            yield return new WaitForSeconds(delay);
        }
    }
}

using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.AI;
using System.Collections.Generic;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _navigator;

    public UnityEvent EnemyDestroyedEvent;

    private GameObject _destination;

    private bool _pylonsExist = true;

    private void Awake()
    {
        _pylonsExist = true;
    }

    private void Start()
    {
        EnemyDestroyedEvent.AddListener(() => MapLocator.Instance.RemoveEnemy(gameObject));
        ChooseTarget();
    }

    private void Update()
    {
        if (_destination == null && _pylonsExist)
        {
            ChooseTarget();
        }
    }

    public void Die()
    {
        EnemyDestroyedEvent.Invoke();
        Destroy(gameObject);
    }

    private void ChooseTarget()
    {
        List<GameObject> targets = MapLocator.Instance.GetPylonsList();

        if (targets.Count == 0)
        {
            _pylonsExist = false;
            return;
        }

        GameObject target = targets[0];
        float minDist = Vector3.Distance(transform.position, target.transform.position);

        for (int i = 1;  i < targets.Count; i++)
        {
            float curDist = Vector3.Distance(transform.position, targets[i].transform.position);
            if (curDist < minDist)
            {
                target = targets[i];
                minDist = curDist;
            }
        }

        _destination = target;
        _navigator.SetDestination(_destination.transform.position);
    }
}

using UnityEngine;
using System.Collections;
using System;

public class GameManager : MonoBehaviour
{
    [SerializeField] private WaveManager _waveManager;

    [SerializeField] private float _initialDelay = 2.0f;
    [SerializeField] private float _sceneChangingDelay = 2.0f;

    [SerializeField] private bool _gameEndingAllowed = true;

    private bool _gameOver = false;

    private void Start()
    {
        MapLocator.Instance.NoPylonsLeftEvent.AddListener(OnNoPylonsLeft);
        StartCoroutine(DelayedActionCoroutine(() => _waveManager.OnSetActive(true), _initialDelay));
    }

    public void SetGameEndingAllowed(bool allowed = true)
    {
        _gameEndingAllowed = allowed;
    }

    public void OnNoPylonsLeft()
    {
        if (_gameOver || !_gameEndingAllowed)
        {
            return;
        }

        _gameOver = true;
        StartCoroutine(DelayedActionCoroutine(SetDefeat, _sceneChangingDelay));
    }

    public void OnNoWavesLeft()
    {
        if (_gameOver || !_gameEndingAllowed)
        {
            return;
        }

        var pylons = MapLocator.Instance.GetPylonsList();

        if (pylons.Count == 0)
        {
            OnNoPylonsLeft();
            return;
        }

        _gameOver = true;
        StartCoroutine(DelayedActionCoroutine(SetVictory, _sceneChangingDelay));
    }

    private void SetVictory()
    {
        SceneLoader.Instance.ToVictoryScreen();
    }

    private void SetDefeat()
    {
        SceneLoader.Instance.ToDefeatScreen();
    }

    private IEnumerator DelayedActionCoroutine(Action action, float delay)
    {
        yield return new WaitForSeconds(delay);
        action.Invoke();
    }
}

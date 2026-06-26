using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string _mainMenuName = "MainMenu";
    [SerializeField] private string _levelSceneName = "MainScene";
    [SerializeField] private string _defeatScreenName = "DefeatScreen";
    [SerializeField] private string _victoryScreenName = "VictoryScreen";

    public static SceneLoader Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new SceneLoader();
            }
            return _instance;
        }
    }

    private static SceneLoader _instance;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
    }

    public void ToMainMenu()
    {
        SceneManager.LoadScene(_mainMenuName);
    }

    public void ToMainLevel()
    {
        SceneManager.LoadScene(_levelSceneName);
    }

    public void ToDefeatScreen()
    {
        SceneManager.LoadScene(_defeatScreenName);
    }

    public void ToVictoryScreen()
    {
        SceneManager.LoadScene(_victoryScreenName);
    }

    public void QuitApplication()
    {
        Application.Quit();
    }
}

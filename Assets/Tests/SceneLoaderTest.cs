using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class SceneLoaderTest
{
    [SetUp]
    public void SetUp()
    {
        SceneManager.LoadScene(0);
    }

    [UnityTest]
    public IEnumerator SceneLoaderTestWithEnumeratorPasses()
    {
        Assert.IsNotNull(SceneLoader.Instance);
        SceneLoader.Instance.ToMainLevel();
        yield return new WaitForSeconds(1);
        Scene currentScene = SceneManager.GetActiveScene();
        Assert.IsTrue(currentScene.name == "MainScene");
    }
}

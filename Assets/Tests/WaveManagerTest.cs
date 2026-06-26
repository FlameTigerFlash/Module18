using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class WaveManagerTest
{
    private WaveManager _waveManager;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        SceneManager.LoadScene("TestScene_1");

        yield return new WaitForSeconds(1.0f);

        GameObject waveManagerObj = GameObject.FindGameObjectWithTag("WaveManager");

        Assert.IsNotNull(waveManagerObj, "Wave manager should exist and have tag <WaveManager>.");

        _waveManager = waveManagerObj.GetComponent<WaveManager>();

        Assert.IsNotNull(_waveManager, "Wave manager should exist and have component <WaveManager>.");
    }

    [UnityTest]
    public IEnumerator WaveManagerTestWithEnumeratorPasses()
    {

        _waveManager.OnSetActive(true);

        yield return new WaitForSeconds(0.5f);

        var enemies = MapLocator.Instance.GetEnemiesList();

        Assert.IsNotEmpty(enemies, "Enemies should spawn after the wave starts.");

        yield return null;
    }
}

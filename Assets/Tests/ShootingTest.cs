using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class ShootingTest
{
    private ShootAbility _shootAbility;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        SceneManager.LoadScene("TestScene_3");

        yield return new WaitForSeconds(1.0f);

        GameObject shootingNode = GameObject.Find("ShootingNode");

        Assert.IsNotNull(shootingNode, "A shooting node should be present in the scene.");

        _shootAbility = shootingNode.GetComponent<ShootAbility>();

        Assert.IsNotNull(_shootAbility, "The shooting node should have a ShootAbility component.");
    }

    [UnityTest]
    public IEnumerator ShootingTestWithEnumeratorPasses()
    {
        var enemies = MapLocator.Instance.GetEnemiesList();

        Assert.IsTrue(enemies.Count == 3, "Initially there should be 3 enemies.");

        _shootAbility.TryShoot();

        yield return new WaitForSeconds(1.0f);

        enemies = MapLocator.Instance.GetEnemiesList();

        Assert.IsTrue(enemies.Count == 2, "One of 3 enemies should disappear due to being shot.");

        yield return null;
    }
}

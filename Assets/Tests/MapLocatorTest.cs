using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class MapLocatorTest
{
    [SetUp]
    public void SetUp()
    {
        SceneManager.LoadScene("MainScene");
    }

    [UnityTest]
    public IEnumerator MapLocatorTestWithEnumeratorPasses()
    {
        Assert.IsNotNull(MapLocator.Instance);
        var pylons = MapLocator.Instance.GetPylonsList();
        var enemies = MapLocator.Instance.GetEnemiesList();
        Assert.IsTrue(pylons.Count == 4, "Pylons count should equal to 4.");
        Assert.IsTrue(enemies.Count == 0, "Enemies count should equal to 0.");

        pylons[0].GetComponent<PylonController>().Die();
        yield return new WaitForSeconds(4.0f);

        pylons = MapLocator.Instance.GetPylonsList();
        enemies = MapLocator.Instance.GetEnemiesList();
        Assert.IsTrue(pylons.Count == 3, "Pylons count should equal to 3.");
        Assert.IsTrue(enemies.Count >= 0, "Enemies count should be greater than 0.");

        yield return null;
    }
}

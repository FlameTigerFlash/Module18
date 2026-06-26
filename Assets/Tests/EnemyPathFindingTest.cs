using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class EnemyPathFindingTest
{

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        SceneManager.LoadScene("TestScene_2");

        yield return null;
    }

    [UnityTest]
    public IEnumerator WaveManagerTestWithEnumeratorPasses()
    {
        var pylons = MapLocator.Instance.GetPylonsList();
        var enemies = MapLocator.Instance.GetEnemiesList();

        Assert.IsTrue(pylons.Count == 4 && enemies.Count == 1, "Initially should exist 4 pylons and 1 enemy.");

        var studiedEnemy = enemies[0];
        var studiedEnemyPos = studiedEnemy.transform.position;

        float minDist = float.MaxValue;
        GameObject closestPylon = null;

        for (int i = 0; i < pylons.Count; i++)
        {
            var pylonPos = pylons[i].transform.position;
            var newDist = Vector3.Distance(studiedEnemyPos, pylonPos);

            if (newDist < minDist)
            {
                closestPylon = pylons[i];
                minDist = newDist;
            }
        }

        yield return new WaitForSeconds(3f);

        pylons = MapLocator.Instance.GetPylonsList();

        Assert.IsTrue(pylons.Count == 3, "One pylon should disappear.");
       
        Assert.IsFalse(pylons.Contains(closestPylon), "Enemies should locate their closest targets.");

        yield return null;
    }
}

using UnityEngine;

[CreateAssetMenu(fileName = "WaveConfig", menuName = "Scriptable Objects/WaveConfig")]
public class WaveConfig : ScriptableObject
{
    [Range(1.0f, 100.0f)] public float Interval = 1.0f;

    [Range(1, 100)] public int Number = 2;
}

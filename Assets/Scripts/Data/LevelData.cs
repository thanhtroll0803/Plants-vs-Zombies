
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ZombieEntry
{
    public ZombieType type;
    public float timeSpawn;
    public int countzombies;

}
[System.Serializable]
public class ZombieWave
{
    public List<ZombieType> type;
    public int countzombies;
    public float timeSpawn;
}

[CreateAssetMenu(fileName = "level", menuName = "level", order = 0)]
public class LevelData : ScriptableObject
{
    public string levelName;
    public float timeLevel;
    public int sunStart;
    public List<ZombieEntry> zombies;
    public List<ZombieWave> waves;
}
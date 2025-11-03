using UnityEngine;
using System.Collections.Generic;
public class SpawnWave : Singleton<SpawnWave>
{
    LevelData levelData;
    [SerializeField] private Transform[] spawnpos;
    [SerializeField] private Zombies[] zombiesPrefab;
    private float time;
    private List<ZombieEntry> zombies;
    private List<ZombieWave> waves;
    public void OnInit(LevelData level)
    {
        levelData = level;
        GameState.Ins.zombiemax = CalculateTotalZombies(levelData);
        zombies = new List<ZombieEntry>(levelData.zombies);
        waves = new List<ZombieWave>(levelData.waves);
        FlagDesign.Ins.OnInit(levelData.waves, levelData.timeLevel);
        time = 0f;
    }
    public void Update()
    {
        time += Time.deltaTime;
        CheckWave();
        CheckZombie();
    }
    private void CheckWave()
    {
        for (int i = waves.Count - 1; i >= 0; i--)
        {
            ZombieWave wave = waves[i];
            if (time >= wave.timeSpawn)
            {
                for (int j = 0; j < wave.countzombies; j++)
                {
                    int r = Random.Range(0, wave.type.Count);
                    Spawn(wave.type[r]);
                }
                waves.RemoveAt(i);
            }
        }
    }
    private void CheckZombie()
    {
        for (int i = zombies.Count - 1; i >= 0; i--)
        {
            ZombieEntry zom = zombies[i];
            if (time >= zom.timeSpawn && zom.countzombies > 0)
            {
                for (int j = 0; j < zom.countzombies; j++)
                {
                    Spawn(zom.type);

                }
                zombies.RemoveAt(i);
            }
        }
    }
    private void Spawn(ZombieType type)
    {
        int r = Random.Range(0, spawnpos.Length);
        float randomXOffset = Random.Range(-5f, 5f);
        Vector3 poss = new Vector3(spawnpos[r].position.x + randomXOffset, spawnpos[r].position.y, spawnpos[r].position.z);
        Zombies zombies = Instantiate(zombiesPrefab[GetZombieIndex(type)], poss, Quaternion.identity, transform);
        zombies.name = "zom";


    }
    private int CalculateTotalZombies(LevelData level)
    {
        int totalCount = 0;

        if (level.zombies != null)
        {
            foreach (ZombieEntry zom in level.zombies)
            {
                totalCount += zom.countzombies;
            }
        }
        if (level.waves != null)
        {
            foreach (ZombieWave wave in level.waves)
            {
                totalCount += wave.countzombies;
            }
        }

        return totalCount;
    }
    private int GetZombieIndex(ZombieType type)
    {
        switch (type)
        {
            case ZombieType.Normal:
                return 0;
            case ZombieType.Conehead:
                return 1;
            case ZombieType.Buckethead:
                return 2;
            default:
                return 0;
        }
    }
}
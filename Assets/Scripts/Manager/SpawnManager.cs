using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private Transform[] spawnpos;
    [SerializeField] private Zombies[] zombiesPrefab;
    [SerializeField] private float timeSpawn;
    [SerializeField] private float time;
    private void Update()
    {
        time += Time.deltaTime;
        if (time > timeSpawn)
        {   time-=timeSpawn;
            Spawn();

        }
    }
    private void Spawn()
    {    int r = Random.Range(0, spawnpos.Length);
        Vector3 poss= spawnpos[r].position;
        Zombies zombies = Instantiate(zombiesPrefab[2],poss,Quaternion.identity,transform);
        zombies.name = "zom";
       // zombies.transform.SetParent(transform);
       // Setposition(zombies);

    }
    private void Setposition(Zombies zom)
    {
       
    }
}

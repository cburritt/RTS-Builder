using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class zombieSpawner : MonoBehaviour
{

    [Header("Game Objects")]
    public GameObject[] zombies;
    public GameObject[] spawnpoints;


    [Header("Spawn Stats")]
    //how long before zombies start to spawn
    public float SpawnGracePeriod;
    //how long between each spawn
    public float spawnFrequency;
    //spawn timer
    private float spawnFrequencyElasped;
    //Diffulty multiplier, changes over time 
    public float difficulty;
    //how many zombies spawn per wave
    public float amountToSpawn;
    //how far away from town hall zombies will spawn
    public float spawnRadius;



    public void Update()
    {
        SpawnGracePeriod -= Time.deltaTime;
        spawnFrequencyElasped -= Time.deltaTime;
        if (spawnFrequencyElasped < 0 && SpawnGracePeriod <= 0)
        {
            spawnFrequencyElasped = spawnFrequency;
            SpawnInitialize();
        }
    }
    public void Spawn(GameObject zombie, GameObject spawnpoint)
    {
        GameObject zomb = Instantiate(zombie, spawnpoint.transform);

    }

    void SpawnInitialize()
    {
        for (int i = 0; i < (int)amountToSpawn; i++)
        {
            int zombieNum = Random.Range(0, zombies.Length);
            //refactor to use the radius
            int spawnPointNum = Random.Range(0, spawnpoints.Length);

            Spawn(zombies[zombieNum], spawnpoints[spawnPointNum]);
            

        }
        increaseDifficulty();

    }
    void increaseDifficulty()
    {
        amountToSpawn *= difficulty;
    }
}

using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    public EnemyPool pool;
    public int spawnCount = 3;
    public float respawnDelay = 2f;

    [Header("Belirli Spawn Noktalarý")]
    public List<Transform> spawnPoints = new List<Transform>();

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            int activeEnemies = 0;

            foreach (var enemy in FindObjectsOfType<PoolableEnemyV2>())
            {
                if (enemy.gameObject.activeSelf) activeEnemies++;
            }

            while (activeEnemies < spawnCount)
            {
                if (spawnPoints.Count == 0) break; // Spawn noktasý yoksa çýk

                // Rastgele bir spawn noktasý seç
                Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Count)];

                pool.GetFromPool(spawn.position, spawn.rotation);
                activeEnemies++;
            }

            yield return new WaitForSeconds(respawnDelay);
        }
    }
}

using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public float spawnRate = 3f;

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1f, spawnRate);
    }

    void SpawnEnemy()
    {
        float randomX = Random.Range(-8f, 8f);

        Vector3 spawnPos = new Vector3(randomX, 6f, 0);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
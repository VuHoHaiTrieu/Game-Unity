using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 1.5f;

    public float minX = -2.5f;
    public float maxX = 2.5f;
    public float spawnY = 6f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPos = new Vector3(randomX, spawnY, 0);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}

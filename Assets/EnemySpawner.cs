using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs; // 可以放多種敵人模板的清單
    public Transform player;
    public float spawnInterval = 2f;
    public float minDistance = 5f;
    public float maxDistance = 9f;

    private float timer = 0f;

    void Update()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0 || player == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        // 從清單裡隨機挑一種敵人（整數版 Random.Range 不包含最大值，所以不會超出陣列）
        int index = Random.Range(0, enemyPrefabs.Length);
        GameObject prefab = enemyPrefabs[index];

        Vector2 randomDir = Random.insideUnitCircle.normalized;
        float distance = Random.Range(minDistance, maxDistance);
        Vector3 spawnPos = player.position + (Vector3)(randomDir * distance);

        GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);

        EnemyChase chase = enemy.GetComponent<EnemyChase>();
        if (chase != null)
        {
            chase.target = player;
        }
    }
}
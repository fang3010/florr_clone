using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;    // 剛剛做好的 Enemy 模板
    public Transform player;          // 玩家的圓圈
    public float spawnInterval = 2f;  // 每幾秒生一隻
    public float minDistance = 5f;    // 最少離玩家多遠（避免貼臉生成）
    public float maxDistance = 9f;    // 最多離玩家多遠

    private float timer = 0f;

    void Update()
    {
        if (enemyPrefab == null || player == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        float distance = Random.Range(minDistance, maxDistance);
        Vector3 spawnPos = player.position + (Vector3)(randomDir * distance);

        // 1. 生成敵人，並用變數 enemy 接住它
        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        // 2. 把玩家的 Transform 交給它的 EnemyChase
        EnemyChase chase = enemy.GetComponent<EnemyChase>();
        if (chase != null)
        {
            chase.target = player;
        }
    }
}
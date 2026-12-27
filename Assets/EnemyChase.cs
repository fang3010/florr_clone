using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public Transform target;       // 要追的目標（玩家）
    public float moveSpeed = 2f;   // 敵人移動速度

    void Update()
    {
        if (target == null) return;

        // 算「從敵人指向玩家」的方向，一樣用 normalized 把長度縮成 1
        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;
    }
}
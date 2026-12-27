using System.Collections;
using UnityEngine;

public class Petal : MonoBehaviour
{
    public float respawnTime = 2f; // 碎掉後幾秒長回來
    private SpriteRenderer sr;
    private Collider2D col;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    public void BreakPetal()
    {
        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        // 只關外觀跟碰撞，不關掉整個物件，倒數才能繼續跑
        sr.enabled = false;
        col.enabled = false;

        yield return new WaitForSeconds(respawnTime);

        // 冷卻結束，重新長出來
        sr.enabled = true;
        col.enabled = true;
    }
}
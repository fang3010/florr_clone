using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int hp = 3; // 血量（打 3 下就爆）
    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color; // 記住原本的顏色
    }

    // 有東西穿過這個敵人的 Trigger 區域時，Unity 會自動呼叫這裡
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Petal"))
        {
            hp -= 1;

            // 通知撞到自己的那片花瓣進入冷卻重生
            Petal petal = other.GetComponent<Petal>();
            if (petal != null)
            {
                petal.BreakPetal();
            }

            if (hp <= 0)
            {
                Destroy(gameObject);
            }
            else
            {
                StartCoroutine(FlashWhite());
            }
        }

        else if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1);
            }
        }
    }

    IEnumerator FlashWhite()
    {
        sr.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        sr.color = originalColor;
    }
}
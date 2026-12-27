using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int hp = 5;                 // 玩家血量
    public float invincibleTime = 0.8f; // 受傷後的無敵時間（秒）

    private bool isInvincible = false;
    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return; // 無敵中就不扣血

        hp -= damage;
        Debug.Log("玩家受傷！剩餘血量：" + hp);

        if (hp <= 0)
        {
            Debug.Log("遊戲結束！");
            gameObject.SetActive(false); // 血量歸零先讓角色消失
        }
        else
        {
            StartCoroutine(HurtRoutine());
        }
    }

    IEnumerator HurtRoutine()
    {
        isInvincible = true;
        sr.color = Color.red; // 閃紅一下提示受傷
        yield return new WaitForSeconds(0.15f);
        sr.color = originalColor;

        yield return new WaitForSeconds(invincibleTime - 0.15f);
        isInvincible = false;
    }
}
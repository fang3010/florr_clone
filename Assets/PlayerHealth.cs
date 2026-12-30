using System.Collections;
using UnityEngine;



public class PlayerHealth : MonoBehaviour
{
    public int maxHp = 5;                // 最大血量
    public int hp = 5;                   // 目前血量
    public float invincibleTime = 0.8f;  // 受傷後的無敵時間
    public Transform hpBarFill;          // 綠色血條
    public GameManager gameManager;      // ← 移到這裡！（在 class 的大括號裡面）

    private float originalBarScaleX;
    private bool isInvincible = false;
    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        hp = maxHp;

        if (hpBarFill != null)
        {
            originalBarScaleX = hpBarFill.localScale.x;
        }
        UpdateHealthBar();
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        hp -= damage;
        UpdateHealthBar();

        if (hp <= 0)
        {
            if (gameManager != null)
                gameManager.ShowGameOver();

            gameObject.SetActive(false);
        }
        else
        {
            StartCoroutine(HurtRoutine());
        }
    }


    public void Heal(int amount)
    {
        // 補血但不會超過 maxHp
        hp = Mathf.Min(hp + amount, maxHp);
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (hpBarFill == null) return;

        float ratio = Mathf.Clamp01((float)hp / maxHp);
        Vector3 s = hpBarFill.localScale;
        hpBarFill.localScale = new Vector3(originalBarScaleX * ratio, s.y, s.z);
    }

    IEnumerator HurtRoutine()
    {
        isInvincible = true;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        sr.color = originalColor;

        yield return new WaitForSeconds(invincibleTime - 0.15f);
        isInvincible = false;
    }
}
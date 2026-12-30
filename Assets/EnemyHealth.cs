using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHp = 3;          // 最大血量
    public int hp = 3;             // 目前血量
    public Transform hpBarFill;    // 敵人血條

    public int scoreValue = 1; // 打爆這隻給幾分與經驗值

    public GameObject healOrbPrefab;
    [Range(0f, 1f)] public float dropChance = 0.3f; // 0.3 代表 30% 機率掉球

    private float originalBarScaleX;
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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Petal"))
        {
            hp -= 1;
            UpdateHealthBar();

            Petal petal = other.GetComponent<Petal>();
            if (petal != null)
            {
                petal.BreakPetal();
            }

            if (hp <= 0)
            {
                if (GameManager.instance != null)
                {
                    GameManager.instance.AddScore(scoreValue);
                }

                if (healOrbPrefab != null && Random.value <= dropChance)
                {
                    Instantiate(healOrbPrefab, transform.position, Quaternion.identity);
                }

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

    void UpdateHealthBar()
    {
        if (hpBarFill == null) return;

        float ratio = Mathf.Clamp01((float)hp / maxHp);
        Vector3 s = hpBarFill.localScale;
        hpBarFill.localScale = new Vector3(originalBarScaleX * ratio, s.y, s.z);
    }

    IEnumerator FlashWhite()
    {
        sr.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        sr.color = originalColor;
    }
}
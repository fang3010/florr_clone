using UnityEngine;

public class HealOrb : MonoBehaviour
{
    public int healAmount = 1; // 撿一顆回幾滴血

    void Start()
    {
        Destroy(gameObject, 10f); // 10 秒沒撿就自動消失，避免滿地都是球
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);
            }
            Destroy(gameObject);
        }
    }
}
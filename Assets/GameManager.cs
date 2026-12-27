using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // 為了控制 TextMeshPro 文字

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // 讓敵人模板可以直接呼叫

    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;
    public PetalOrbit petalOrbit;

    private int score = 0;
    private int level = 1;
    private int xp = 0;
    private int xpToNextLevel = 3; // 打爆 3 隻升第一級

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        xp += amount;

        if (xp >= xpToNextLevel)
        {
            xp -= xpToNextLevel;
            level += 1;
            xpToNextLevel += 2; // 每一級需要打的怪稍微變多

            if (petalOrbit != null)
            {
                petalOrbit.AddPetal(); // 升級多長一片花瓣！
            }
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}  Lv.{level} ({xp}/{xpToNextLevel})";
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
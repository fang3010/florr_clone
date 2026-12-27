using UnityEngine;
using UnityEngine.SceneManagement; // 為了重載場景

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel;

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f; // 暫停遊戲世界（敵人停止移動與生成）
    }

    public void RestartGame()
    {
        // 一定要先恢復時間流速，不然重開後畫面會是定格的！
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
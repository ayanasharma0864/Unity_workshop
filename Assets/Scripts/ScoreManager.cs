using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public int lives = 3;

    int score;
    bool gameOver;

    void Awake() { Instance = this; Time.timeScale = 1f; }
    void Start() { UpdateUI(); }

    public void AddScore(int amount)
    {
        if (gameOver) return;
        score += amount;
        UpdateUI();
    }

    public void LoseLife()
    {
        if (gameOver) return;
        lives--;
        UpdateUI();
        if (lives <= 0)
        {
            gameOver = true;
            Invoke(nameof(Restart), 1.5f);
        }
    }

    void Restart() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Score: " + score;
        if (livesText) livesText.text = "Lives: " + lives;
    }
}

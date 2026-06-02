using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private const string HighScoreKey = "TETRIS_HIGH_SCORE";

    [Header("Score Data")]
    public int score;
    public int lines;
    public int level = 1;
    public int highScore;

    [Header("Game State")]
    public bool isGameOver;
    public bool isPaused;

    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI linesText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI highScoreText;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        isPaused = false;

        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateUI();
    }

    public void AddScoreByClearedLines(int clearedLines)
    {
        if (clearedLines <= 0 || isGameOver)
        {
            return;
        }

        int addScore = 0;

        switch (clearedLines)
        {
            case 1:
                addScore = 100;
                break;

            case 2:
                addScore = 300;
                break;

            case 3:
                addScore = 500;
                break;

            case 4:
                addScore = 800;
                break;
        }

        score += addScore * level;
        lines += clearedLines;

        int oldLevel = level;
        level = Mathf.Max(1, lines / 10 + 1);

        if (level > oldLevel && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButton();
        }

        UpdateHighScoreIfNeeded();
        UpdateUI();
    }

    public void AddSoftDropScore()
    {
        if (isGameOver)
        {
            return;
        }

        score += 1;
        UpdateHighScoreIfNeeded();
        UpdateUI();
    }

    public void AddHardDropScore(int droppedCells)
    {
        if (isGameOver)
        {
            return;
        }

        score += droppedCells * 2;
        UpdateHighScoreIfNeeded();
        UpdateUI();
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;
        UpdateHighScoreIfNeeded();
        Time.timeScale = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (finalScoreText != null)
        {
            finalScoreText.text =
                $"SCORE: {score}\nBEST: {highScore}\nLINES: {lines}\nLEVEL: {level}";
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
        }

        Debug.Log("GAME OVER");
    }

    public void TogglePause()
    {
        if (isGameOver)
        {
            return;
        }

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButton();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ResetHighScore()
    {
        PlayerPrefs.DeleteKey(HighScoreKey);
        PlayerPrefs.Save();

        highScore = 0;
        UpdateUI();
    }

    private void UpdateHighScoreIfNeeded()
    {
        if (score <= highScore)
        {
            return;
        }

        highScore = score;
        PlayerPrefs.SetInt(HighScoreKey, highScore);
        PlayerPrefs.Save();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"SCORE\n{score}";
        }

        if (linesText != null)
        {
            linesText.text = $"LINES\n{lines}";
        }

        if (levelText != null)
        {
            levelText.text = $"LEVEL\n{level}";
        }

        if (highScoreText != null)
        {
            highScoreText.text = $"BEST\n{highScore}";
        }
    }
}
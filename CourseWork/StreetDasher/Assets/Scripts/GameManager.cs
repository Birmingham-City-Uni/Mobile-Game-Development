using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    // References to the UI panels for main menu, pause, and game over
    public GameObject mainMenuPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject pauseButton;

    [Header("Score")]
    public ScoreManager scoreManager;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;

    private bool isGameOver = false;
    private bool isPlaying = false;
    private bool isPaused = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Start at the main menu
        Time.timeScale = 0f;
        // Ensure the correct panels are active at the start

        mainMenuPanel.SetActive(true);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        pauseButton.SetActive(false);
    }

    public void StartGame() 
    {
        isPlaying = true;
        isPaused = false;
        // Hide the main menu and pause panels, show the pause button

        mainMenuPanel.SetActive(false);
        pausePanel.SetActive(false);
        pauseButton.SetActive(true);
        // Resume the game time
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        if (!isPlaying || isGameOver)
            return;

        isPaused = true;
        pausePanel.SetActive(true);
        pauseButton.SetActive(false);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        pausePanel.SetActive(false);
        pauseButton.SetActive(true);

        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        isPlaying = false;
        isPaused = false;

        // Save the high score if a new record was reached
        scoreManager.SaveHighScore();

        // Display the score from this run
        finalScoreText.text =
            "Final Score: " + scoreManager.CurrentScore;

        // Display the highest score achieved
        highScoreText.text =
            "Best Score: " + scoreManager.HighScore;

        pausePanel.SetActive(false);
        pauseButton.SetActive(false);
        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
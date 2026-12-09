using UnityEngine;
using TMPro;



public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public float pointsPerSecond = 10f;

    private float score = 0f;
    private int highScore;

    public int CurrentScore
    {
        get { return Mathf.FloorToInt(score); }
    }

    public int HighScore
    {
        get { return highScore; }
    }

    void Start()
    {
        // Load previously saved high score
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        UpdateScoreText();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        score += pointsPerSecond * Time.deltaTime;
        UpdateScoreText();
    }

    public void SaveHighScore()
    {
        if (CurrentScore > highScore)
        {
            highScore = CurrentScore;

            PlayerPrefs.SetInt("HighScore", highScore); // Save the new high score to PlayerPrefs
            PlayerPrefs.Save();

            Debug.Log("New High Score: " + highScore);
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + CurrentScore;
        }
    }
}
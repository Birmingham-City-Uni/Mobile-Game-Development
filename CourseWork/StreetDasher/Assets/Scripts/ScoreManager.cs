using UnityEngine;
using TMPro;



public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    public float pointsPerSecond = 10f;

    private float score = 0f;
    // Property to get the current score as an integer
    public int CurrentScore
    {
        get { return Mathf.FloorToInt(score); }
    }

    void Start() 
    {
        UpdateScoreText();
        // Ensure the score text is visible at the start of the game

    }

    void Update()
    {
        // Stops scoring when the game is paused
        if (Time.timeScale == 0f)
            return;

        score += pointsPerSecond * Time.deltaTime;

        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        // Update the score text UI with the current score
        if (scoreText != null)
        {
            scoreText.text = "Score: " + CurrentScore;
            
        }
    }
}

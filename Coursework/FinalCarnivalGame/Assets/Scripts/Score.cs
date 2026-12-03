using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{

    public GameObject gameOverOverlay;
    public GameObject gameOverText;
    public GameObject gameOverButton;
    public GameObject gameOverScore;
    public TMP_Text gameOverScore_UI;

    public static Score Instance;

    public TMP_Text Score_UI;
    public TMP_Text Ball_UI;

    public int Balls;
    private int Ball_Score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverButton.SetActive(false);
        gameOverOverlay.SetActive(false);
        gameOverText.SetActive(false);
        gameOverScore.SetActive(false);
        Ball_Score = 0;
        Score_UI.text = "Score: " + Ball_Score;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void addScore()
    {
        Ball_Score++;
        Score_UI.text = "Score: " + Ball_Score;
    }

    public void gameOver()
    {
        gameOverButton.SetActive(true);
        gameOverOverlay.SetActive(true);
        gameOverText.SetActive(true);
    }

    private void Awake()
    {
       Instance = this;
    }

}

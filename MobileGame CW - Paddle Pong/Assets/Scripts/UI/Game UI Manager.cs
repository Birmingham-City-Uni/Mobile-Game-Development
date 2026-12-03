using TMPro;
using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    [Header("Script References")]
    PlayerManager playerManager;
    PlayerHealth PlayerHealth;


    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Player finding
        GameObject player = GameObject.Find("Player");
        playerManager = player.GetComponent<PlayerManager>();
        PlayerHealth = playerManager.GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        //Score Text
        if (playerManager != null)
        {
            scoreText.text = "Score: " + playerManager.playerScore.ToString();
        }
    }

    void RecentrePlayer()
    {
        if (playerManager != null)
        {
            playerManager.transform.position = new Vector3(playerManager.transform.position.x, 0f, playerManager.transform.position.z);
        }
    }
}

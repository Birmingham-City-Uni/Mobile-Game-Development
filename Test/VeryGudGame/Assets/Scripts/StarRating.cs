using UnityEngine;

public class StarRating : MonoBehaviour
{
	public float StarScoreReal = 0f;
	public float StarScore;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		
	}

	// Update is called once per frame
	public void Update()
	{
		StarScore = Mathf.Round(StarScoreReal);
		if (StarScore >= 10)
		{
			//Invoke("LoadGameWon", 1.2f);
		}
	}

	void LoadGameWon()
	{
		//SceneManager.LoadScene("GameWon");
	}
}

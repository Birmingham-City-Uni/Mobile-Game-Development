using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth: MonoBehaviour
{
	public int PlayerHP = 6;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{

	}

	// Update is called once per frame
	public void Update()
	{
		if (PlayerHP <= 0)
		{
			//Invoke("LoadGameOver", 1.2f);
		}
	}

	void LoadGameOver()
	{
		//SceneManager.LoadScene("GameOver");
	}
}
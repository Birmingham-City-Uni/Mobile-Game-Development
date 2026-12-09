using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.Rendering;

public class UserInterface : MonoBehaviour
{
    public int Health;
    public PlayerHealth HP;
	public StarRating ss;
    public Image Heart1, Heart2, Heart3;
	public Image Star1, Star2, Star3, Star4, Star5;
    public Sprite HeartFull, HeartHalf, HeartEmpty;
	public Sprite StarFull, StarHalf, StarEmpty;
	public TextMeshProUGUI MoneyText;
	public RecievingDrinks mt;
	public float MoneyDisplayText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HP = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
		ss = GameObject.FindWithTag("Player").GetComponent<StarRating>();
		mt = GameObject.FindWithTag("Customer").GetComponent<RecievingDrinks>();
    }

    // Update is called once per frame
    void Update()
    {
		MoneyDisplayText = mt.Money;

		MoneyText.text = "£ " + (MoneyDisplayText.ToString());	

        int Health = HP.PlayerHP;
		float Star = ss.StarScore;

		//Limits Health
        Health = Health < 6 ? Health : 6;
		Health = Health < 0 ? 0 : Health;

		//Limits Stars
        Star = Star < 10 ? Star : 10;
		Star = Star < 0 ? 0 : Star;

        // Code to Display Hearts
		if (Health == 6)
		{
			Heart1.sprite = HeartFull;
			Heart2.sprite = HeartFull;
			Heart3.sprite = HeartFull;
		}
		if (Health == 5)
		{
			Heart1.sprite = HeartFull;
			Heart2.sprite = HeartFull;
			Heart3.sprite = HeartHalf;
		}
		if (Health == 4)
		{
			Heart1.sprite = HeartFull;
			Heart2.sprite = HeartFull;
			Heart3.sprite = HeartEmpty;
		}
		if (Health == 3)
		{
			Heart1.sprite = HeartFull;
			Heart2.sprite = HeartHalf;
			Heart3.sprite = HeartEmpty;
		}
		if (Health == 2)
		{
			Heart1.sprite = HeartFull;
			Heart2.sprite = HeartEmpty;
			Heart3.sprite = HeartEmpty;
		}
		if (Health == 1)
		{
			Heart1.sprite = HeartHalf;
			Heart2.sprite = HeartEmpty;
			Heart3.sprite = HeartEmpty;
		}
		if (Health == 0)
		{
			Heart1.sprite = HeartEmpty;
			Heart2.sprite = HeartEmpty;
			Heart3.sprite = HeartEmpty;
		}


		// Code to Display Stars
		if (Star == 10)
		{
			Star1.sprite = StarFull;
			Star2.sprite = StarFull;
			Star3.sprite = StarFull;
			Star4.sprite = StarFull;
			Star5.sprite = StarFull;
		}
		if (Star == 9)
		{
			Star1.sprite = StarFull;
			Star2.sprite = StarFull;
			Star3.sprite = StarFull;
			Star4.sprite = StarFull;
			Star5.sprite = StarHalf;
		}
		if (Star == 8)
		{
			Star1.sprite = StarFull;
			Star2.sprite = StarFull;
			Star3.sprite = StarFull;
			Star4.sprite = StarFull;
			Star5.sprite = StarEmpty;
		}
		if (Star == 7)
		{
			Star1.sprite = StarFull;
			Star2.sprite = StarFull;
			Star3.sprite = StarFull;
			Star4.sprite = StarHalf;
			Star5.sprite = StarEmpty;
		}
		if (Star == 6)
		{
			Star1.sprite = StarFull;
			Star2.sprite = StarFull;
			Star3.sprite = StarFull;
			Star4.sprite = StarEmpty;
			Star5.sprite = StarEmpty;
		}
		if (Health == 5)
		{
			Star1.sprite = StarFull;
			Star2.sprite = StarFull;
			Star3.sprite = StarHalf;
			Star4.sprite = StarEmpty;
			Star5.sprite = StarEmpty;
		}
		if (Star == 4)
		{
			Star1.sprite = StarFull;
			Star2.sprite = StarFull;
			Star3.sprite = StarEmpty;
			Star4.sprite = StarEmpty;
			Star5.sprite = StarEmpty;
		}
		if (Star == 3)
		{
			Star1.sprite = StarFull;
			Star2.sprite = StarHalf;
			Star3.sprite = StarEmpty;
			Star4.sprite = StarEmpty;
			Star5.sprite = StarEmpty;
		}
		if (Star == 2)
		{
			Star1.sprite = StarFull;
			Star2.sprite = StarEmpty;
			Star3.sprite = StarEmpty;
			Star4.sprite = StarEmpty;
			Star5.sprite = StarEmpty;
		}
		if (Star == 1)
		{
			Star1.sprite = StarHalf;
			Star2.sprite = StarEmpty;
			Star3.sprite = StarEmpty;
			Star4.sprite = StarEmpty;
			Star5.sprite = StarEmpty;
		}
		if (Star == 0)
		{
			Star1.sprite = StarEmpty;
			Star2.sprite = StarEmpty;
			Star3.sprite = StarEmpty;
			Star4.sprite = StarEmpty;
			Star5.sprite = StarEmpty;
		}
        
    }
}

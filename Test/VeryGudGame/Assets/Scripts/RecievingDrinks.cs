using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;

public class RecievingDrinks : MonoBehaviour
{
    public AudioSource MoneyRecieving;
    public AudioClip MoneySound;
    public TouchInput hd2;
    public float TimerDuration = 10f;
    private float Timer;
    public SpawnCustomers ca;
    public PlayerHealth HP;
    public StarRating ss;
    public float Money = 0f;

    private void Start()
    {
        hd2 = GameObject.FindWithTag("Player").GetComponent<TouchInput>();
        ca = GameObject.FindWithTag("CustomerSpawner").GetComponent<SpawnCustomers>();
        Timer = TimerDuration;
        HP = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
        ss = GameObject.FindWithTag("Player").GetComponent<StarRating>();
    }

    private void Update()
    {
        if (Timer > 0)
        {
            Timer -= Time.deltaTime;
            Debug.Log(Timer);
        }

        //Checking if Time is Up
        if (Timer < 0)
        {
            Timer = 0;
            Debug.Log("The customer gets tired of waiting and leaves");
            Destroy(this.gameObject);
            ca.CustomerAmount -= ca.CustomerAmount;
            HP.PlayerHP = HP.PlayerHP - 1;;
            ss.StarScoreReal = ss.StarScoreReal - 1;
            Debug.Log("Player Loses Respect with Customers and gets review bombed");
            Debug.Log(HP.PlayerHP);
        }
    }

    private void Awake()
    {
        //This Plays at the Wrong Time, ngl u Should Fix This Silly Man
        MoneyRecieving = GetComponent<AudioSource>();
    }
    protected void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && hd2.HoldingDrink == true)
        {
            MoneyRecieving.PlayOneShot(MoneySound);
            Debug.Log("Serves Drink");
            Handheld.Vibrate();
            hd2.HoldingDrink = false;
            Destroy(this.gameObject);
            ca.CustomerAmount -= ca.CustomerAmount;
            ss.StarScoreReal = ss.StarScoreReal + (0.1f * (TimerDuration - Timer));
            Money = Money + 3.95f;
            Debug.Log(Money);
            Debug.Log(ss.StarScoreReal);
        }

    }
}

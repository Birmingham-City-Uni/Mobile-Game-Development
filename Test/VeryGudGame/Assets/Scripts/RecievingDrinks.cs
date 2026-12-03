using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;

public class RecievingDrinks : MonoBehaviour
{
    public AudioSource MoneyRecieving;
    public AudioClip MoneySound;
    public TouchInput hd2;
    public float TimerDuration = 15;
    private float Timer;
    public SpawnCustomers ca;

    private void Start()
    {
        hd2 = GameObject.FindWithTag("Player").GetComponent<TouchInput>();
        ca = GameObject.FindWithTag("CustomerSpawner").GetComponent<SpawnCustomers>();
        Timer = TimerDuration;
    }

    private void Update()
    {
        if (Timer > 0)
        {
            Timer -= Time.deltaTime;
            Debug.Log(Timer);
        }

        //Checking if time is up
        if (Timer < 0)
        {
            Timer = 0;
            Debug.Log("The customer gets tired of waiting and leaves");
            Destroy(this.gameObject);
            ca.CustomerAmount -= ca.CustomerAmount;
        }
    }

    private void Awake()
    {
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
        }

    }
}

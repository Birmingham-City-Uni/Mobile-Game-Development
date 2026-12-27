using System;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

// This Script handles the dots currency, which allows players to buy round temporary upgrades!
public class DotsManager : MonoBehaviour
{

    public float Dots;
    int DotsRounded;
    public float DotMultipler;
    [SerializeField] TextMeshProUGUI DotsUI;


    void Start()
    {
        DisplayDots();
    }

    // This function calculates the dots to be awarded to the player based off the predetermined outcome
    public void CalculateDots(int Outcome) 
    {
        Dots = Dots + (Outcome * DotMultipler);
        DotsRounded = Mathf.RoundToInt(Dots);
    }

    public void SubtractDots(int Num)
    {
        Dots = Dots - Num;
        DotsRounded = Mathf.RoundToInt(Dots);
    }

    public void DisplayDots()
    {
        DotsUI.text = $"£{DotsRounded}";
    }

    public void ResetDots()
    {
        Dots = 0;
        DotsRounded = Mathf.RoundToInt(Dots);
        DisplayDots();
    }
}

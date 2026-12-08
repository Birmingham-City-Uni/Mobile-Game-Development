using TMPro;
using UnityEngine;

public class DotsManager : MonoBehaviour
{

    public float Dots;
    int DotsRounded;
    public float DotMultipler;
    [SerializeField] TextMeshProUGUI DotsUI;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Dots = SaveManager.Data.Dots;
        DisplayDots();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // This function calculates the dots to be awarded to the player based off the predetermined outcome
    public void CalculateDots(int Outcome) 
    {
        Dots = Dots + (Outcome * DotMultipler);
        DotsRounded = Mathf.RoundToInt(Dots);

        SaveManager.Change(data => data.Dots = DotsRounded);
    }

    public void SubtractDots(int Num)
    {
        Dots = Dots - Num;
        DotsRounded = Mathf.RoundToInt(Dots);
        SaveManager.Change(data => data.Dots = DotsRounded);
    }

    public void DisplayDots()
    {
        DotsUI.text = $"£{DotsRounded}";
    }

    public void ResetDots()
    {
        Dots = 0;
        DotMultipler = 1;
        DotsRounded = Mathf.RoundToInt(Dots);
        SaveManager.Change(data => data.Dots = DotsRounded);
        DisplayDots();
    }
}

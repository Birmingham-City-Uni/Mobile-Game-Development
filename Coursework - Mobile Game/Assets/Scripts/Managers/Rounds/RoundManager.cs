using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class RoundManager : MonoBehaviour
{

    [SerializeField] RoundsSO[] Tier1Rounds;
    RoundsSO CurrentRound;
    int CurrentRoundIndex;
    int SixesRolled;
    int RollsUsed;
    int RollsRemaining;
    [SerializeField] TextMeshProUGUI RollsUI;
    [SerializeField] TextMeshProUGUI SixesUI;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        CurrentRoundIndex = 0;
        CurrentRound = Tier1Rounds[CurrentRoundIndex];

        NewRound();
    }

    void NewRound()
    {
        SixesRolled = 0;
        RollsUsed = 0;
        RollsRemaining = CurrentRound.MaxRolls;

        RollsUI.text = RollsRemaining.ToString();
        Update6Text();
    }

    public void ProcessRoll(int Result)
    {
        if (RollsUsed == CurrentRound.MaxRolls)
        {
            NewRound();
            return;
        }

        RollsUsed++;
        RollsRemaining--;

        if (Result == 6)
        {
            SixesRolled++;
        }

        RollsUI.text = RollsRemaining.ToString();

        if (SixesRolled >= CurrentRound.TargetSixes)
        {
            CurrentRoundIndex++;

            if (CurrentRoundIndex >= Tier1Rounds.Length)
            {
                Debug.Log("All rounds completed!");
                return;
            }

            CurrentRound = Tier1Rounds[CurrentRoundIndex];
            NewRound();
        }
        
    }

    public void Update6Text()
    {
        SixesUI.text = SixesRolled.ToString() + "/10";
    }
}

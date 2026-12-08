using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class RoundManager : MonoBehaviour
{

    [SerializeField] RoundsSO[] Tier1Rounds;
    RoundsSO CurrentRound;
    int CurrentRoundIndex;
    int CurrentTierIndex = 0;
    int SixesRolled;
    int RollsUsed;
    int RollsRemaining;
    [SerializeField] TextMeshProUGUI RollsUI;
    [SerializeField] TextMeshProUGUI SixesUI;
    [SerializeField] TextMeshProUGUI TierRoundText;
    [SerializeField] RoundUpgradeManager RoundUpgradeManager;
    [SerializeField] DotsManager DotsManager;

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

        TierRoundText.text = $"Tier {CurrentTierIndex + 1} Round {CurrentRoundIndex + 1}";

        RollsUI.text = RollsRemaining.ToString();
        Update6Text();
        RoundUpgradeManager.ResetUpgrades();

    }

    public void ProcessRoll(int Result)
    {
        if (RollsUsed == CurrentRound.MaxRolls)
        {
            NewRound();
            DotsManager.ResetDots();
            return;
        }

        RollsUsed++;
        RollsRemaining--;

        if (Result == 6)
        {
            SixesRolled++;
        }

        if (Result == 12)
        {
            SixesRolled += 2;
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
            DotsManager.ResetDots();
        }
        
    }

    public void Update6Text()
    {
        SixesUI.text = SixesRolled.ToString() + "/10";
    }

    public void AddRolls()
    {
        RollsRemaining += 2;
        RollsUI.text = RollsRemaining.ToString();
    }
}

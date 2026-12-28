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
    [SerializeField] TierUpgradeManager TierUpgradeManager;
    [SerializeField] CoinsManager CoinsManager;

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

    // This script takes the predetermined roll and calculates everything the round needs such as how many rolls left, how many sixes theyve rolled and if it should be a new round or not!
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

        if (Result == 12)
        {
            SixesRolled += 2;
        }

        RollsUI.text = RollsRemaining.ToString();

        if (SixesRolled >= CurrentRound.TargetSixes)
        {
            CoinsManager.AddCoins(CurrentRound.CoinsRewarded);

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

    public void AddRolls()
    {
        RollsRemaining += 2;
        RollsUI.text = RollsRemaining.ToString();
    }

 
}

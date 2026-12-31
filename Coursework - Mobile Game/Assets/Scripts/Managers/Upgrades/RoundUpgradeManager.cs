using TMPro;
using UnityEngine;

public class RoundUpgradeManager : MonoBehaviour
{
    [SerializeField] DotsManager DotsManager;
    [SerializeField] RoundManager RoundManager;

    [Header("Weighted Dots")]
    public float WeightedDotsMultiplier = 1f;
    float WeightedDotsIncrease = 0.08f;
    public float SixChance;
    public TextMeshProUGUI WeightedDotsMultiplierUI;
    public int WeightedDotsCost = 20;
    float WeightedDotsCostMultiplier = 1.3f;
    public TextMeshProUGUI WeightedDotsCostUI;


    [Header("Spare Rolls")]
    public int ExtraRolls = 0;
    int ExtraRollsIncrease = 2;
    public TextMeshProUGUI SpareRollsIncreaseUI;
    public int SpareRollsCost = 40;
    float SpareRollsCostMultiplier = 1.35f;
    public TextMeshProUGUI SpareRollsCostUI;


    [Header("Tip Over")]
    public int TipOverPercentage = 0;
    int TipOverIncrease = 1;
    public TextMeshProUGUI TipOverPercentageUI;
    public int TipOverCost = 75;
    float TipOverCostMultiplier = 1.45f;
    public TextMeshProUGUI TipOverCostUI;


    [Header("Twin Six")]
    public int TwinSixPercentage = 0;
    int TwinSixIncrease = 1;
    public TextMeshProUGUI TwinSixPercentageUI;
    public int TwinSixCost = 90;
    float TwinSixCostMultiplier = 1.5f;
    public TextMeshProUGUI TwinSixCostUI;


    [Header("Dots Boost")]
    public float DotsBoostMultiplier = 1f;
    float DotsBoostIncrease = 0.5f;
    public TextMeshProUGUI DotsBoostMultiplierUI;
    public int DotsBoostCost = 15;
    float DotsBoostCostMultiplier = 1.22f;
    public TextMeshProUGUI DotsBoostCostUI;

    private void Awake()
    {
        SixChance = 100f / 6f * WeightedDotsMultiplier;
        UpdateUpgradeUI();
    }

    public void WeightedDots()
    {
        if (DotsManager.Dots >= WeightedDotsCost)
        {
            WeightedDotsMultiplier += WeightedDotsIncrease;
            SixChance = 100f / 6f * WeightedDotsMultiplier;

            DotsManager.SubtractDots(WeightedDotsCost);
            DotsManager.DisplayDots();

            WeightedDotsCost = Mathf.RoundToInt(WeightedDotsCost * WeightedDotsCostMultiplier);
            UpdateUpgradeUI();
        }
    }

    public void SpareRolls()
    {
        if (DotsManager.Dots >= SpareRollsCost)
        {
            ExtraRolls += ExtraRollsIncrease;

            DotsManager.SubtractDots(SpareRollsCost);
            DotsManager.DisplayDots();

            SpareRollsCost = Mathf.RoundToInt(SpareRollsCost * SpareRollsCostMultiplier);
            RoundManager.AddRolls();
            UpdateUpgradeUI();
        }
    }

    public void TipOver()
    {
        if (DotsManager.Dots >= TipOverCost)
        {
            TipOverPercentage += TipOverIncrease;

            DotsManager.SubtractDots(TipOverCost);
            DotsManager.DisplayDots();

            TipOverCost = Mathf.RoundToInt(TipOverCost * TipOverCostMultiplier);
            UpdateUpgradeUI();
        }
    }

    public void TwinSix()
    {
        if (DotsManager.Dots >= TwinSixCost)
        {
            TwinSixPercentage += TwinSixIncrease;

            DotsManager.SubtractDots(TwinSixCost);
            DotsManager.DisplayDots();

            TwinSixCost = Mathf.RoundToInt(TwinSixCost * TwinSixCostMultiplier);
            UpdateUpgradeUI();
        }
    }

    public void DotsBoost()
    {
        if (DotsManager.Dots >= DotsBoostCost)
        {
            DotsBoostMultiplier += DotsBoostIncrease;
            DotsManager.DotMultipler = DotsBoostMultiplier;

            DotsManager.SubtractDots(DotsBoostCost);
            DotsManager.DisplayDots();

            DotsBoostCost = Mathf.RoundToInt(DotsBoostCost * DotsBoostCostMultiplier);
            UpdateUpgradeUI();
        }  

    }

    public void ResetUpgrades()
    {
        WeightedDotsMultiplier = 1f;
        SixChance = 100f / 6f * WeightedDotsMultiplier;
        ExtraRolls = 0;
        TipOverPercentage = 0;
        TwinSixPercentage = 0;
        DotsBoostMultiplier = 1f;
        DotsManager.ResetDots();
        UpdateUpgradeUI();
    }

    public void UpdateUpgradeUI()
    {
        WeightedDotsMultiplierUI.text = $"x{SixChance:F2}%";
        WeightedDotsCostUI.text = $"£{WeightedDotsCost}";

        SpareRollsIncreaseUI.text = $"+{ExtraRolls}";
        SpareRollsCostUI.text = $"£{SpareRollsCost}";

        TipOverPercentageUI.text = $"{TipOverPercentage}%";
        TipOverCostUI.text = $"£{TipOverCost}";

        TwinSixPercentageUI.text = $"{TwinSixPercentage}%";
        TwinSixCostUI.text = $"£{TwinSixCost}";

        DotsBoostMultiplierUI.text = $"x{DotsBoostMultiplier:F1}";
        DotsBoostCostUI.text = $"£{DotsBoostCost}";
    }

}

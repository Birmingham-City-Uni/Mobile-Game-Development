using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class RoundManager : MonoBehaviour
{

    [SerializeField] ScriptableObject[] Tier1Rounds;
    ScriptableObject CurrentRound;
    int CurrentRoundIndex;
    int SixesRolled;
    int RollsUsed;
    [SerializeField] TextMeshProUGUI RollsUI;
    [SerializeField] TextMeshProUGUI SixesUI;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentRoundIndex = 0;
        CurrentRound = Tier1Rounds[CurrentRoundIndex];
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SartRound()
    {

    }

    public void ProcessRoll(int Result)
    {

    }
}

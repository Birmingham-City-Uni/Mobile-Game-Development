using System.Collections;
using UnityEngine;


/// <summary>
/// This script is responsible for managing the animations of the dice, the predetermined outcomes and resetting the dice to its original position.

public class RollManager : MonoBehaviour
{
    [SerializeField] DotsManager DotsManager;
    [SerializeField] GameObject Dice; 
    [SerializeField] AnimationClip[] RollAnimations;
    [SerializeField] PredeterminedRoll PredeterminedRoll;
    [SerializeField] RoundManager RoundManager;

    AnimationClip SelectedAnimation;

    Vector3 StartPos = new Vector3(0, -85, 0); 
    Vector3 StartRotation = new Vector3(270, 0, 0); 
    public bool isRolling = false;
    int Outcome;

    private void Awake()
    {
        Dice.transform.localPosition = StartPos;
        Dice.transform.localEulerAngles = StartRotation;

        Dice.GetComponent<Animator>().enabled = false;
    }


    // This function generates a predetermined outcome and then displays the roll animation based off that outcome
    public void PlayRollAnimation()
    {
        isRolling = true;
        Outcome = PredeterminedRoll.Roll();
        if (Outcome < 1 || Outcome > RollAnimations.Length)
        {
            Debug.LogError("Invalid outcome: " + Outcome);
            return;
        }

        if (Outcome == 1)
        {
            SelectedAnimation = RollAnimations[Random.Range(0, 10)];
        }

        else if (Outcome == 2)
        {
            SelectedAnimation = RollAnimations[Random.Range(10, 20)];
        }

        else if (Outcome == 3)
        {
            SelectedAnimation = RollAnimations[Random.Range(20, 30)];
        }

        else if (Outcome == 4)
        {
            SelectedAnimation = RollAnimations[Random.Range(30, 40)];
        }

        else if (Outcome == 5)
        {
            SelectedAnimation = RollAnimations[Random.Range(40, 50)];
        }

        else if (Outcome == 6)
        {
            SelectedAnimation = RollAnimations[Random.Range(50, 60)];
        }

        else if (Outcome == 12)
        {
            SelectedAnimation = RollAnimations[Random.Range(50, 60)];
        }

        Animator DiceAnimator = Dice.GetComponent<Animator>(); 

        Dice.GetComponent<Animator>().enabled = true; 
        DiceAnimator.Play(SelectedAnimation.name, 0, 0f);

        StartCoroutine(WaitToReset(SelectedAnimation.length));
    }


    // Resets dice position after roll animation. CURRENTLY DOES NOT WORK NEEDS FIXING!!!!!!
    public void ResetDice()
    {
        isRolling = false;
        Dice.transform.localPosition = StartPos; 
        Dice.transform.localEulerAngles = StartRotation; 
    }

    IEnumerator WaitToReset(float Duration)
    {
        yield return new WaitForSeconds(Duration);

        DotsManager.CalculateDots(Outcome);
        RoundManager.ProcessRoll(Outcome);

        RoundManager.Update6Text();
        DotsManager.DisplayDots();

        ResetDice(); 
    }
}

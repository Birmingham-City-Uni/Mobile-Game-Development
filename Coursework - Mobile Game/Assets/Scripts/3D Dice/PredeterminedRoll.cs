using UnityEngine;

public class PredeterminedRoll : MonoBehaviour
{
    int Outcome;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int Roll()
    {
        Outcome = Random.Range(1, 7);
        return Outcome;
    }

}

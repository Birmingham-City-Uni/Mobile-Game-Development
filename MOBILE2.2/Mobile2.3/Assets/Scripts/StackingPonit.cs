using UnityEngine;

public class StackingPonit : MonoBehaviour
{

    public BlockColour[] stack = new BlockColour[4];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public enum BlockColour
    {
        Empty, 
        Red, 
        Blue, 
        Green 
    }

    public BlockColour[,] stacks = new BlockColour[3, 4];
}

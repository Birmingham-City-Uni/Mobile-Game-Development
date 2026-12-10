using UnityEngine;

public class StackingPonit : MonoBehaviour
{

    public BlockColour[] stack = new BlockColour[3];
    public Transform[] snapPositions = new Transform[3];


    public enum BlockColour
    {
        Empty, 
        Red, 
        Blue, 
        Green 
    }

    public BlockColour[,] stacks = new BlockColour[3, 3];

  
    public int GetNextEmptySlot()
    {
        for (int i = 0; i < stack.Length; i++)
        {
            if (stack[i] == BlockColour.Empty)
            {
                return i;
            }
        }

        return -1;
    }
    public int GetTopBlock()
    {
        for (int i = stack.Length - 1; i >= 0; i--)
        {
            if (stack[i] != BlockColour.Empty)
            {
                return i;
            }
        }
        return -1;
    }
}

//using Unity.VisualScripting.ReorderableList;
using UnityEngine;
using UnityEngine.EventSystems;

public class MoveBlocks : MonoBehaviour
    , IPointerDownHandler, IPointerUpHandler, IDragHandler
{

    public Vector3 startPos;
    //public float snapDistance = 50f;

    public BlockColour blockColour;
    public StackingPoint currentpole;
    public int currentSlot;

    // what colur, pole, slot



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        startPos = transform.position;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        StackingPoint targetPole = FindNearestPole();

        int slot = targetPole.getNextEmptySlot();

        transform.position = targetPole.snapPositions[slot].position;

        currentpole.stack[slot] = blockColour.Empty;
        //rmoving block

        targetPole.stack[slot] = blockColour;
        //add to new pole yay:)

        currentpole = targetPole;
        currentSlot = slot;

        Debug.Log("Block dropped");
        // snap to closest pole position
        // check if pole is full
        // if full, snap back to startPos
        // if not full, snap to closest pole position
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }


public StackingPoint FindNearestPole()
    {
        StackingPonit[] poles = FindObjectsOfType<StackingPonit>(FindObjectsSortMode.None);

        StackingPonit nearestPole = null;

        float nearestDistance = 200f;

        foreach (StackingPonit pole in poles)
        {
            float distance = Vector3.Distance(transform.position, pole.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestPole = pole;
            }
        }
        return nearestPole;
    }








}



//v old way but i aint a pussy v

// invisable buttons on the poles to set move location
// click button = set that block as the movable
// click another button to place (to the pos set by button in the pole)

// dif script cheak blocks below? for completion
// when completion, haptic feed back



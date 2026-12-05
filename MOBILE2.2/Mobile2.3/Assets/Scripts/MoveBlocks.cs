//using Unity.VisualScripting.ReorderableList;
using UnityEngine;
using UnityEngine.EventSystems;

public class MoveBlocks : MonoBehaviour
    , IPointerDownHandler, IPointerUpHandler, IDragHandler
{

    public Vector3 startPos;
    public float snapDistance = 50f;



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
        Debug.Log("Block dropped");
        // snap to closest pole position
        // check if pole is full
        // if full, snap back to startPos
        // if not full, snap to closest pole position
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }











    // vv old way i was going to do it but i aint a pussy vv

    //public bool blockUp;
    //public bool move;
    //public Vector2 moveToPos;

    // make 2d array to contain slots on pole and ammount of poles. locatiopns on pole eather empty or full (specify animal full of)


    //void posMoveTo()
    //{
    //    // move to pos = button location
    //    // height = pos in array
    //    //if no more slots on the pole, go back down
    //    // if pole is full of same animal, firework animation(?) and add haptic feedback

    //}

    //void MoveTo()
    //{
    //    if (blockUp == true)
    //    {
    //        //block up set amount  based on where he is in a pole
    //        if (move == true)
    //        {
    //            // block pos = space to move to
    //        }
    //    }

}




// invisable buttons on the poles to set move location
// click button = set that block as the movable
// click another button to place (to the pos set by button in the pole)

// dif script cheak blocks below? for completion
// when completion, haptic feed back



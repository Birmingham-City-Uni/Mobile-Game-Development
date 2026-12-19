using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float laneDistance = 2f;
    public float moveSpeed = 12f;

    [Header("Swipe Controls")]
    public float minimumSwipeDistance = 50f;

    private Rigidbody2D rb;
    private int currentLane = 1;
    private float playerY;

    private Vector2 touchStartPosition; // Store the starting position of the touch
    private int activeFingerId = -1; // Track the finger ID of the active touch for swipe detection

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerY = transform.position.y;
    }

    void Update()
    {
        // Disable input during menus, pause and game over
        if (Time.timeScale == 0f)
            return;

        // Keyboard controls for Unity testing
        if (Input.GetKeyDown(KeyCode.A) ||
            Input.GetKeyDown(KeyCode.LeftArrow))
        {
            ChangeLane(-1);
        }

        if (Input.GetKeyDown(KeyCode.D) ||
            Input.GetKeyDown(KeyCode.RightArrow))
        {
            ChangeLane(1);
        }

        // Touchscreen controls
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            // Only process the touch if it's the first finger that started the swipe
            if (touch.phase == TouchPhase.Began &&
                activeFingerId == -1)
            {
                activeFingerId = touch.fingerId;
                touchStartPosition = touch.position;
            }

            if (touch.fingerId != activeFingerId)
                continue;

            if (touch.phase == TouchPhase.Ended)
            {// Calculate the swipe distance and direction
                Vector2 swipe =
                    touch.position - touchStartPosition;

                if (Mathf.Abs(swipe.x) >= minimumSwipeDistance &&
                    Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                {
                    ChangeLane(swipe.x > 0 ? 1 : -1);
                }

                activeFingerId = -1;
            }
            else if (touch.phase == TouchPhase.Canceled)
            {
                activeFingerId = -1;
            }
        }
    }

    void ChangeLane(int direction)
    {
        // Update the current lane based on the direction (-1 for left, 1 for right)
        currentLane = Mathf.Clamp(
            currentLane + direction, 0, 2
        );
    }

    void FixedUpdate()
    {
        // Disable movement during menus, pause and game over
        if (Time.timeScale == 0f)
            return;

        float targetX = (currentLane - 1) * laneDistance;

        Vector2 targetPosition = new Vector2(
            targetX,
            playerY
        );

        rb.MovePosition(Vector2.MoveTowards( 
            rb.position,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        ));
    }
}
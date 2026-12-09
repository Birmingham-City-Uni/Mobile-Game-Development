using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
 
public class TouchReader : MonoBehaviour
{
    void OnEnable() => EnhancedTouchSupport.Enable();
    void OnDisable() => EnhancedTouchSupport.Disable();
    public GameObject swipeMarker;

    void Update()
    {
        foreach (var touch in Touch.activeTouches)
        {
            if (touch.phase == TouchPhase.Began)
                Debug.Log($"Finger {touch.finger.index} down");
            CheckSwipe(touch);
        }
    }
    const float MinSwipeDp = 50f;     // how far
    const float MaxSwipeTime = 0.4f;  // how fast

    private void CheckSwipe(Touch touch)
    {
        if (touch.phase != TouchPhase.Ended)
        {
            return;
        }

        Vector2 delta = touch.screenPosition - touch.startScreenPosition;

        float dpi = Screen.dpi > 0 ? Screen.dpi : 160f;
        float distanceDp = delta.magnitude / (dpi / 160f);
        float time = (float)(touch.time - touch.startTime);

        if (distanceDp < MinSwipeDp || time > MaxSwipeTime)
        {
            return;
        }

        Vector2 direction;

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            direction = delta.x > 0 ? Vector2.right : Vector2.left;
        }
        else
        {
            direction = delta.y > 0 ? Vector2.up : Vector2.down;
        }

        OnSwipe(touch, direction);
    }

    private void OnSwipe(Touch touch, Vector2 direction)
    {
        Camera mainCamera = Camera.main;


        Vector3 startScreenPosition = touch.startScreenPosition;
        Vector3 endScreenPosition = touch.screenPosition;

        float cameraDistance = -mainCamera.transform.position.z;

        startScreenPosition.z = cameraDistance;
        endScreenPosition.z = cameraDistance;

        Vector3 startWorldPosition = mainCamera.ScreenToWorldPoint(startScreenPosition);

        Vector3 endWorldPosition = mainCamera.ScreenToWorldPoint(endScreenPosition);

        startWorldPosition.z = 0f;
        endWorldPosition.z = 0f;

        Instantiate(swipeMarker, startWorldPosition, Quaternion.identity);
        Instantiate(swipeMarker, endWorldPosition, Quaternion.identity);

        Debug.Log($"Swipe direction: {direction}");
    }
}

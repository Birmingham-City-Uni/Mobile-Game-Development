using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.Tilemaps;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class TouchReader : MonoBehaviour
{
    void OnEnable() => EnhancedTouchSupport.Enable();
    void OnDisable() => EnhancedTouchSupport.Disable();
    public GameObject swipeMarker;
    const float MinSwipeDp = 50f;
    const float MaxSwipeTime = 0.6f;
    private List<GridTile> selectedTiles = new();
    private string selectedIngredient;
    void Update()
    {
        foreach (var touch in Touch.activeTouches)
        {
            if (touch.phase == TouchPhase.Began)
                Debug.Log($"Finger {touch.finger.index} down");
            CheckSwipe(touch);
        }
        if (selectedTiles.Count >= 3)
        {
            Debug.Log("Three matching tiles selected!");
            foreach (GridTile selectedTile in selectedTiles)
            {
                selectedTile.tileSelected = false;
                selectedTile.RemoveIngredient();
            }
            ClearSelection();
            return;
        }
    }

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

        if (distanceDp < MinSwipeDp)
        {
            GetClickedObj(touch.screenPosition);
            return;
        }
        if (time > MaxSwipeTime)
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

        float cameraLocation = -mainCamera.transform.position.z;

        startScreenPosition.z = cameraLocation;
        endScreenPosition.z = cameraLocation;

        Vector3 startWorldPosition = mainCamera.ScreenToWorldPoint(startScreenPosition);
        Vector3 endWorldPosition = mainCamera.ScreenToWorldPoint(endScreenPosition);
        startWorldPosition.z = 0f;
        endWorldPosition.z = 0f;

        Instantiate(swipeMarker, startWorldPosition, Quaternion.identity); // spawns a marker where the players swipe begins and ends for dev use
        Instantiate(swipeMarker, endWorldPosition, Quaternion.identity);
    }
    private void GetClickedObj(Vector2 screenPosition)
    {
        Camera mainCamera = Camera.main;
        Vector3 clickPosition = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -mainCamera.transform.position.z)); // gets the location of where the player clicks on the screen
        Collider2D hitCollider = Physics2D.OverlapPoint(clickPosition); // gets any collider2Ds that are overlapping where the player pressed
        if (hitCollider != null) //detects if the player clicks on anything with a collider and returns the items name
        {

            GameObject clickedObject = hitCollider.gameObject;
            GameObject parentObject = clickedObject.transform.parent.gameObject;

            Debug.Log("Clicked " + clickedObject.name);
            Debug.Log("Parent " + parentObject.name);

            GridTile gridTile = clickedObject.GetComponentInParent<GridTile>();


            if (gridTile != null)
            {
                TrySelectTile(gridTile);
            }
        }
    }
        private void TrySelectTile(GridTile tile)
    {

        if (selectedTiles.Contains(tile) && selectedTiles.Count == 1)
        {
            ClearSelection();
            return;
        }
        if (selectedTiles.Contains(tile))
        {
            ClearSelection();
            return;
        }

        if (selectedTiles.Count == 0)
        {
            selectedIngredient = tile.ingredientName;
            tile.tileSelected = true;
            selectedTiles.Add(tile);
            return;
        }
        if (tile.ingredientName == selectedIngredient && selectedTiles.Count < 3)
        {
            tile.tileSelected = true;
            selectedTiles.Add(tile);
            return;
        }
        

        if (tile.ingredientName != selectedIngredient)
        {
            ClearSelection();
            return;
        }

        if (selectedTiles.Count >= 3)
        {
            Debug.Log("selected 3 matching tiles");
            CollectIngredients();
            foreach (GridTile selectedTile in selectedTiles)
            {
                selectedTile.tileSelected = false;
                selectedTile.RemoveIngredient();
            }
            ClearSelection();
            return;
        }
    }
    private void ClearSelection()
    {

        foreach (GridTile selectedTile in selectedTiles)
        {
            selectedTile.tileSelected = false;
        }
        selectedTiles.Clear();
        selectedIngredient = null;
    }
    private void CollectIngredients()
    {
        if (selectedIngredient == "Flour" && GameData.needsFlour)
        {

        }
    }


    // next need to do if the player clicks on an ingredient for a duration of time, highlights it (do something with the grid box?) and add it to a list of items last selected, limit of three before list and highlighting resets
    // some sort of get parent, set parent gameobject opacity or something
    // if next object clicked = previous objetc name then select as well
    // if clicked 3, combine to make thingy
    // drag should be able to move items to bottom screen box if held down longer than swipe
}


using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class TouchReader : MonoBehaviour // functions as a merge screen manager and a touch reader, need to seperate scripts in the future
{
    void OnEnable() => EnhancedTouchSupport.Enable();
    void OnDisable() => EnhancedTouchSupport.Disable();
    public GameObject swipeMarker;
    const float MinSwipeDp = 50f;
    const float MaxSwipeTime = 0.6f;


    private List<GridTile> selectedTiles = new();
    private string selectedIngredient;
    private List<string> craftedIngredients = new();


    public GameObject bakeButton;
    public GameObject mergeCanvas;
    public GameObject winCanvas;
    public TMP_Text craftedText;


    void Start()
    {
        ClearHasIngredients();
        craftedIngredients.Clear();
    }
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
            CraftMerge();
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

        if (selectedTiles.Count == 0) //stores info for the selection
        {
            selectedIngredient = tile.ingredientName;
            tile.tileSelected = true;
            selectedTiles.Add(tile);
            return;
        }
        if (tile.ingredientName == selectedIngredient && selectedTiles.Count < 3) // adds to tile count if selection matches previous selection & we've previously selected something
        {
            tile.tileSelected = true;
            selectedTiles.Add(tile);
            return;
        }
        if (tile.ingredientName != selectedIngredient) // resets if next selection doesn't match the previous one
        {
            ClearSelection();
            return;
        }
        if (selectedTiles.Count >= 3) // since tile count only goes up when selecting matching ingredients, all that needs to be checked before merging items is whether or not the count is 3
        {
            CraftMerge();
        }
    }
    private void CraftMerge()
    {
        Handheld.Vibrate();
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

        craftedIngredients.Add(selectedIngredient);
        Debug.Log(
        "Crafted ingredients: " + string.Join(", ", craftedIngredients));
        UpdateCraftedText();
        if (selectedIngredient == "Flour" && GameData.needsFlour)
        {
            GameData.hasFlour = true;
        }
        if (selectedIngredient == "Yeast" && GameData.needsYeast)
        {
            GameData.hasYeast = true;
        }
        if (selectedIngredient == "Egg" && GameData.needsEgg)
        {
            GameData.hasEgg = true;
        }
        if (selectedIngredient == "Milk" && GameData.needsMilk)
        {
            GameData.hasMilk = true;
        }
        if (selectedIngredient == "Butter" && GameData.needsButter)
        {
            GameData.hasButter = true;
        }
        if (selectedIngredient == "Sugar" && GameData.needsSugar)
        {
            GameData.hasSugar = true;
        }
        if (selectedIngredient == "Chocolate" && GameData.needsChocolate)
        {
            GameData.hasChocolate = true;
        }
        if (selectedIngredient == "Strawberry" && GameData.needsStrawberry)
        {
            GameData.hasStrawberry = true;
        }
        if (selectedIngredient == "Apple" && GameData.needsApple)
        {
            GameData.hasApple = true;
        }
        CheckWin();
    }
    private void CheckWin()
    {
        if (GameData.hasFlour == GameData.needsFlour &&
            GameData.hasYeast == GameData.needsYeast &&
            GameData.hasEgg == GameData.needsEgg &&
            GameData.hasMilk == GameData.needsMilk &&
            GameData.hasButter == GameData.needsButter &&
            GameData.hasSugar == GameData.needsSugar &&
            GameData.hasChocolate == GameData.needsChocolate &&
            GameData.hasStrawberry == GameData.needsStrawberry &&
            GameData.hasApple == GameData.needsApple)
        {
            BakeButton();
        }
        else { Debug.Log("not won yet"); }
    }
    private void ClearHasIngredients()
    {
        GameData.hasFlour = false;
        GameData.hasYeast = false;
        GameData.hasEgg = false;
        GameData.hasMilk = false;
        GameData.hasButter = false;
        GameData.hasSugar = false;
        GameData.hasChocolate = false;
        GameData.hasStrawberry = false;
        GameData.hasApple = false;
    }

    public void BakeButton()
    {
        Handheld.Vibrate();
        bakeButton.SetActive(true);
    }
    public void LoadWin()
    {
        winCanvas.SetActive(true);
        mergeCanvas.SetActive(false);
        GameData.gameWon = true;
    }

    public void UpdateCraftedText()
    {
        string ingredientsText = string.Join(", ", craftedIngredients);

        Debug.Log("Crafted ingredients:\n" + ingredientsText);

        craftedText.SetText($"Crafted:\n{ingredientsText}");
    }
    // drag should be able to move items to bottom screen box if held down longer than swipe
}


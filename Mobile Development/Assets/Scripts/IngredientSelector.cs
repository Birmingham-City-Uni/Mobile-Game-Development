using UnityEngine;

public class IngredientSelector : MonoBehaviour
{
<<<<<<< Updated upstream
    public bool flipFlop;
=======
    public GameObject bakeButton;
    public GameObject mergeCanvas;
    public GameObject winCanvas;
    public bool selectedFlour;
    public bool selectedYeast;
    public bool selectedEgg;
>>>>>>> Stashed changes

    void Start()
    {
        selectedEgg = false;
        selectedFlour = false;
        selectedYeast = false;
    }
    void Update()
    {
<<<<<<< Updated upstream
        if (GameData.selectedIngredients == GameData.ingredientNumber)
        {
            Debug.Log($"ababa");
=======
        if (GameData.needsFlour == selectedFlour)
        {
            if (GameData.needsYeast == selectedYeast)
            {
                if (GameData.needsEgg == selectedEgg)
                {
                    BakeButton();
                }
            }
>>>>>>> Stashed changes
        }
    }
    public void SetFlour()
    {
<<<<<<< Updated upstream
        flipFlop = !flipFlop;
        if (flipFlop == false)
        {
            if (GameData.needsFlour == true)
            {
                GameData.selectedIngredients--;
            }
            Debug.Log($"unselected");
        }
        if (flipFlop == true)
        {
            if (GameData.needsFlour == true)
            {
                GameData.selectedIngredients++;
            }
            Debug.Log($"selected");
        }
    }
    public void SetYeast()
    {
        flipFlop = !flipFlop;
        if (flipFlop == false)
        {
            if (GameData.needsYeast == true)
            {
                GameData.selectedIngredients--;
            }
            Debug.Log($"unselected");
        }
        if (flipFlop == true)
        {
            if (GameData.needsYeast == true)
            {
                GameData.selectedIngredients++;
            }
            Debug.Log($"selected");
        }
    }
    public void SetEgg()
    {
        flipFlop = !flipFlop;
        if (flipFlop == false)
        {
            if (GameData.needsEgg == true)
            {
                GameData.selectedIngredients--;
            }
            Debug.Log($"unselected");
        }
        if (flipFlop == true)
        {
            if (GameData.needsEgg == true)
            {
                GameData.selectedIngredients++;
            }
            Debug.Log($"selected");
        }
    }
=======
        selectedFlour = !selectedFlour;
    }
    public void SetYeast()
    {
        selectedYeast = !selectedYeast;
    }
    public void SetEgg()
    {
        selectedEgg = !selectedEgg;
    }
    public void BakeButton()
    {
        bakeButton.SetActive(true);
       
    }
    public void LoadWin()
    {
        winCanvas.SetActive(true);
        mergeCanvas.SetActive(false);
        GameData.gameWon = true;
    }
>>>>>>> Stashed changes
}

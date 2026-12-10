using UnityEngine;
using UnityEngine.UI;

public class IngredientSelector : MonoBehaviour
{
    public GameObject bakeButton;
    public GameObject mergeCanvas;
    public GameObject winCanvas;
    public bool selectedFlour;
    public bool selectedYeast;
    public bool selectedEgg;
    void Start()
    {
        Debug.Log($"Needs: Flour={GameData.needsFlour}, Yeast={GameData.needsYeast}, Egg={GameData.needsEgg} | \" +\r\n        $\"Selected: Flour={selectedFlour}, Yeast={selectedYeast}, Egg={selectedEgg} | \" +\r\n ");
        selectedEgg = false;
        selectedFlour = false;
        selectedYeast = false;
    }
    void Update()
    {
        if (GameData.needsFlour == selectedFlour)
        {
            if (GameData.needsYeast == selectedYeast)
            {
                if (GameData.needsEgg == selectedEgg)
                {
                    BakeButton();
                }
            }
        }
    }
    public void SetFlour()
    {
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

}

using UnityEngine;
using UnityEngine.UI;

public class IngredientSelector : MonoBehaviour
{
    public bool flipFlop;
    public GameObject bakeButton;
    public GameObject mergeCanvas;
    public GameObject winCanvas;
    public bool selectedFlour;
    public bool selectedYeast;
    public bool selectedEgg;
    void Start()
    {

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
    public void SetFlour() // in the future seperat the set ingredients script from the bake button & win script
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

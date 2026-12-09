using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class GridTile : MonoBehaviour
{
    public List<GameObject> spawnedIngredients = new();
    //use gamedata to check upgrades owned and update ingredients list in start
    void Start()
    { // starting ingredients: Flour, Yeast, Egg   Upgrade 1: Milk, Sugar, Butter   Upgrade 2: Chocolate, Strawberry, Apple
        // items are removed from spawn list depending on what upgrade the player has, which changes their ingredient options
        Debug.Log("list length" + spawnedIngredients.Count);
        if (GameData.upgradeNum == 0)
        {
            spawnedIngredients.RemoveRange(3, spawnedIngredients.Count - 3);
        }
        if (GameData.upgradeNum == 1)
        {
            spawnedIngredients.RemoveRange(6, spawnedIngredients.Count - 6);
        }
        Initialise();
    }

    void Update()
    {
        
    }
    private void Initialise()
    {
        int ingredientToUse = Random.Range(0, spawnedIngredients.Count);
        GameObject ingredient = Instantiate(spawnedIngredients[ingredientToUse], transform.position, Quaternion.identity);
        ingredient.transform.parent = this.transform;
        ingredient.name = spawnedIngredients[ingredientToUse].name; //this.gameObject.name + " "
    }
}

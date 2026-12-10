using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class GridTile : MonoBehaviour
{
    public List<GameObject> spawnedIngredients = new();
    private SpriteRenderer spriteRenderer;
    public GameObject ingredient;
    public int gridSpaceX = 9;
    public int gridSpaceY = 9;
    public string ingredientName;
    public bool tileSelected = false ;
    //use gamedata to check upgrades owned and update ingredients list in start
    void Start()
    { // starting ingredients: Flour, Yeast, Egg   Upgrade 1: Milk, Sugar, Butter   Upgrade 2: Chocolate, Strawberry, Apple
        // items are removed from spawn list depending on what upgrade the player has, which changes their ingredient options
        spriteRenderer = GetComponent<SpriteRenderer>();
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
        if (tileSelected)
        {
            spriteRenderer.color = Color.lightBlue;
            //transform.localScale = Vector3.one * 1.1f;
        }
        if (!tileSelected)
        {
            spriteRenderer.color = Color.white;
            //transform.localScale = Vector3.one;
        }
    }
    private void Initialise()
    {
        int ingredientToUse = Random.Range(0, spawnedIngredients.Count);
        ingredientName = spawnedIngredients[ingredientToUse].name;
        ingredient = Instantiate(spawnedIngredients[ingredientToUse], transform.position, Quaternion.identity);
        ingredient.transform.parent = this.transform;
        ingredient.name = ingredientName; //this.gameObject.name + " "
    }
    public void RemoveIngredient()
    {
        if(ingredient == null)
        {
            return;
        }

        Destroy(ingredient);
        ingredient = null;
        ingredientName = null;
        Initialise();
    }
}

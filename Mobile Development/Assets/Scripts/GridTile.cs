using UnityEngine;

public class GridTile : MonoBehaviour
{
    public GameObject[] ingredients;
    void Start()
    {
        Initialise();
    }

    void Update()
    {
        
    }
    private void Initialise()
    {
        int ingredientToUse = Random.Range(0, ingredients.Length);
        GameObject ingredient = Instantiate(ingredients[ingredientToUse], transform.position, Quaternion.identity);
        ingredient.transform.parent = this.transform;
        ingredient.name = this.gameObject.name;
    }
}

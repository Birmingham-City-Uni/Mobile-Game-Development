using UnityEngine;

public class GridBoard : MonoBehaviour
{
    public int width;
    public int height;
    private float tileSpacer = 0.8f;
    public GameObject tilePrefab;
    private GridTile[,] allTiles;

    void Start()
    {
        allTiles = new GridTile[width, height];
        SetUp();
    }
    private void SetUp()
    {
        Debug.Log("setting up");
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Vector2 tilePosition = (Vector2)transform.position + new Vector2(i*tileSpacer, j*tileSpacer);
                Debug.Log("placing tile");
                GameObject backgroundTile = Instantiate(tilePrefab, tilePosition, Quaternion.identity);
                backgroundTile.transform.parent = this.transform;
                backgroundTile.name = "(" + i + ", " + j + ")";
            }
        }
    }

    void Update()
    {
        
    }
}

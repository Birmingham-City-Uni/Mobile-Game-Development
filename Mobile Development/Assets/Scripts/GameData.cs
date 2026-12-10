using UnityEngine;
using UnityEngine.UI;

public class GameData : MonoBehaviour
{
    [Header("Gameplay Variables")]
    public static int playerMoney = 0;
    public static int upgradeNum = 0;
    public static bool gameWon = false;
    public static bool hasFlour;
    public static bool hasYeast;
    public static bool hasEgg;
    public static bool hasMilk;
    public static bool hasButter;
    public static bool hasSugar;
    public static bool hasChocolate;
    public static bool hasStrawberry;
    public static bool hasApple;

    [Header("Order Variables")]
    public static Sprite orderImage;
    public static string orderName;
    public static int orderPrice = 0;
    public static int ingredientNumber;
    public static int selectedIngredients;
    public static bool needsFlour;
    public static bool needsYeast;
    public static bool needsEgg;
    public static bool needsMilk;
    public static bool needsButter;
    public static bool needsSugar;
    public static bool needsChocolate;
    public static bool needsStrawberry;
    public static bool needsApple;
}

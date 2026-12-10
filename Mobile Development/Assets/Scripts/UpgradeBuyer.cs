using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradeBuyer : MonoBehaviour
{
    public TMP_Text upgradetext;
    public GameObject button;
    public TMP_Text coinstext;
    void Start()
    {
        
    }

    void Update()
    {
        if (GameData.upgradeNum == 0)
        {
            upgradetext.text = "upgrade 1 - more ingredients - 2000 coins";
        }
        if (GameData.upgradeNum == 1)
        {
            upgradetext.text = "upgrade 2 - all ingredients - 5000 coins";
        }
        if (GameData.upgradeNum == 2)
        {
            upgradetext.text = "all upgrades bought";
            button.SetActive(false);
        }
        coinstext.text = GameData.playerMoney.ToString();
    }
    public void ClickButton()
    {
        if (GameData.upgradeNum == 0 && GameData.playerMoney >= 2000)
        {
            GameData.playerMoney = GameData.playerMoney - 2000;
            GameData.upgradeNum = 1;

            SaveSystem.SaveGame();
        }
        if (GameData.upgradeNum == 1 && GameData.playerMoney >= 5000)
        {
            GameData.playerMoney = GameData.playerMoney - 5000;
            GameData.upgradeNum = 2;
            SaveSystem.SaveGame();
        }
        else { return; }

    }
}

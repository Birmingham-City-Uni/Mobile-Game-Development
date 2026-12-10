using System;
using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    private const string SaveName = "gameData";

    private static readonly string SaveDirectory =
        Application.persistentDataPath;

    private static string PathFor(string fileName)
    {
        return Path.Combine(SaveDirectory, fileName);
    }

    public static void SaveGame()
    {
        SaveData data = new SaveData
        {
            playerMoney = GameData.playerMoney,
            upgradeNum = GameData.upgradeNum,
            gameWon = GameData.gameWon,

            hasFlour = GameData.hasFlour,
            hasYeast = GameData.hasYeast,
            hasEgg = GameData.hasEgg,
            hasMilk = GameData.hasMilk,
            hasButter = GameData.hasButter,
            hasSugar = GameData.hasSugar,
            hasChocolate = GameData.hasChocolate,
            hasStrawberry = GameData.hasStrawberry,
            hasApple = GameData.hasApple,

            orderName = GameData.orderName,
            orderPrice = GameData.orderPrice,
            ingredientNumber = GameData.ingredientNumber,
            selectedIngredients = GameData.selectedIngredients,

            needsFlour = GameData.needsFlour,
            needsYeast = GameData.needsYeast,
            needsEgg = GameData.needsEgg,
            needsMilk = GameData.needsMilk,
            needsButter = GameData.needsButter,
            needsSugar = GameData.needsSugar,
            needsChocolate = GameData.needsChocolate,
            needsStrawberry = GameData.needsStrawberry,
            needsApple = GameData.needsApple
        };

        string json = JsonUtility.ToJson(data, true);
        Write(SaveName, json);

        Debug.Log("saved game");
    }

    public static void LoadGame()
    {
        SaveData data = Read(SaveName);

        GameData.playerMoney = data.playerMoney;
        GameData.upgradeNum = data.upgradeNum;
        GameData.gameWon = data.gameWon;

        GameData.hasFlour = data.hasFlour;
        GameData.hasYeast = data.hasYeast;
        GameData.hasEgg = data.hasEgg;
        GameData.hasMilk = data.hasMilk;
        GameData.hasButter = data.hasButter;
        GameData.hasSugar = data.hasSugar;
        GameData.hasChocolate = data.hasChocolate;
        GameData.hasStrawberry = data.hasStrawberry;
        GameData.hasApple = data.hasApple;

        GameData.orderName = data.orderName;
        GameData.orderPrice = data.orderPrice;
        GameData.ingredientNumber = data.ingredientNumber;
        GameData.selectedIngredients = data.selectedIngredients;

        GameData.needsFlour = data.needsFlour;
        GameData.needsYeast = data.needsYeast;
        GameData.needsEgg = data.needsEgg;
        GameData.needsMilk = data.needsMilk;
        GameData.needsButter = data.needsButter;
        GameData.needsSugar = data.needsSugar;
        GameData.needsChocolate = data.needsChocolate;
        GameData.needsStrawberry = data.needsStrawberry;
        GameData.needsApple = data.needsApple;

        Debug.Log("Game loaded.");
    }

    private static void Write(string name, string json)
    {
        Directory.CreateDirectory(SaveDirectory);

        string finalPath = PathFor(name + ".json");
        string temporaryPath = PathFor(name + ".tmp");
        string backupPath = PathFor(name + ".bak");

        try
        {
            File.WriteAllText(temporaryPath, json);

            if (File.Exists(finalPath))
            {
                if (File.Exists(backupPath))
                {
                    File.Delete(backupPath);
                }

                File.Replace(
                    temporaryPath,
                    finalPath,
                    backupPath);
            }
            else
            {
                File.Move(temporaryPath, finalPath);
            }
        }
        catch (Exception exception)
        {
            Debug.LogError($"error {exception.Message}");

            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private static SaveData Read(string name)
    {
        string[] possibleFiles =
        {
            name + ".json",
            name + ".bak"
        };

        foreach (string fileName in possibleFiles)
        {
            string path = PathFor(fileName);

            try
            {
                if (!File.Exists(path))
                {
                    continue;
                }

                string json = File.ReadAllText(path);
                SaveData data = JsonUtility.FromJson<SaveData>(json);

                if (data != null)
                {
                    return data;
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning(
                    $"couldnt read {fileName}: " +
                    exception.Message);
            }
        }

        Debug.Log("no valid save found");
        return new SaveData();
    }

    [Serializable]
    private class SaveData
    {
        public int playerMoney;
        public int upgradeNum;
        public bool gameWon;

        public bool hasFlour;
        public bool hasYeast;
        public bool hasEgg;
        public bool hasMilk;
        public bool hasButter;
        public bool hasSugar;
        public bool hasChocolate;
        public bool hasStrawberry;
        public bool hasApple;

        public string orderName;
        public int orderPrice;
        public int ingredientNumber;
        public int selectedIngredients;

        public bool needsFlour;
        public bool needsYeast;
        public bool needsEgg;
        public bool needsMilk;
        public bool needsButter;
        public bool needsSugar;
        public bool needsChocolate;
        public bool needsStrawberry;
        public bool needsApple;
    }
    public static void DeleteSaveData()
    {
        string[] saveFiles ={
        PathFor(SaveName + ".json"),
        PathFor(SaveName + ".bak"),
        PathFor(SaveName + ".tmp")};

        foreach (string filePath in saveFiles)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    }

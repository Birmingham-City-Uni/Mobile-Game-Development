using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public enum GameState {
    TitleScreen,
    Paused,
    Running,
    Loading,
    Saving
}

public class GameManager : MonoBehaviour
{
    public static GameManager Singleton;
    public GameState gameState;
    
    public SaveData currentSave;
    private SaveData defaultSave;

    void Awake() {
        if (Singleton) {Destroy(gameObject); return;}
        Singleton = this;
        DontDestroyOnLoad(gameObject); //persist
    }

    void Start() {
        defaultSave = currentSave; // set default to the one in inspector
        
        if (SystemInfo.supportsAccelerometer) {
            InputSystem.EnableDevice(Accelerometer.current);
        }

        LoadGame();
    }

    public void SaveGame() {
        GameState previousState = gameState;
        gameState = GameState.Saving;

        string jsonData = JsonUtility.ToJson(currentSave);
        string filePath = Application.persistentDataPath + "/saveData.json";
        System.IO.File.WriteAllText(filePath, jsonData);

        gameState = previousState;
    }

    public void NewGame() {
        currentSave = defaultSave;
        SaveGame();
    }

    public SaveData LoadGame() {
        GameState previousState = gameState;
        gameState = GameState.Loading;

        string filePath = Application.persistentDataPath + "/saveData.json";

        if (System.IO.File.Exists(filePath)) {
            string jsonData = System.IO.File.ReadAllText(filePath);
            if (jsonData!="") {
                currentSave = JsonUtility.FromJson<SaveData>(jsonData);
            }
        }

        gameState = previousState;
        return currentSave;
    }
}

[System.Serializable]
public struct SaveData {
    public string version;

    public SaveData(string Version) {
        version = Version;
    } 
}
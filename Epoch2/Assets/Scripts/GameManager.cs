using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro;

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

    public GameObject settingsMenu;
    public Image tiltControlsImage;
    public TMP_Text fovText;

    void Awake() {
        if (Singleton) {Destroy(gameObject); return;}
        Singleton = this;
        DontDestroyOnLoad(gameObject); //persist
    }

    void Start() {
        defaultSave = currentSave; // set default to the one in inspector
        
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

    public void ToggleTiltControls() {
        saveData.tiltControls = !saveData.tiltControls;
        tiltControlsImage.color = saveData.tiltControls ? new Color(0.3f,0.82f,0.3f,1f) : new Color(0.82f,0.3f,0.3f,1f);
    }

    public void UpdateFOV() {
        
    }

    public void CloseSettings() {
        settingsMenu.SetActive(false);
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

        fovText.SetText("{0}",saveData.fov);
        tiltControlsImage.color = tiltControls ? new Color(0.3f,0.82f,0.3f,1f) : new Color(0.82f,0.3f,0.3f,1f);

        gameState = previousState;
        return currentSave;
    }
}

[System.Serializable]
public struct SaveData {
    public string version;
    public bool tiltControls; // is tilt controls enabled
    public int fov;

    public SaveData(string Version, bool TiltControls, int FOV) {
        version = Version;
        tiltControls = TiltControls;
        fov = FOV;
    } 
}
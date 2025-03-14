using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;
    [SerializeField] private string fileName;
    private GameData gameData;
    private List<ISaveManager> saveManagers;
    private FileDataHandler dataHandler;

    private void Start() {
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        saveManagers = FindAllSaveManagers();
        LoadGame();
    }
    private void Awake() {
    
        if (instance == null) {
            instance = this;
        } else {
            Destroy(gameObject);
        }
    }

    public void NewGame() {
        gameData = new GameData();
    }

    public void LoadGame() {
        gameData = dataHandler.Load();
        if (this.gameData == null) {
            Debug.Log("No saved data found");
            NewGame();
        }

        foreach(ISaveManager saveManager in saveManagers) {
            saveManager.LoadData(gameData);
        }

        Debug.Log("Loaded currency " + gameData.currency);
    }

    public void SaveGame() {

        foreach(ISaveManager saveManager in saveManagers) {
            saveManager.SaveData(ref gameData);
        }
        dataHandler.Save(gameData);
        
    }

    private void OnApplicationQuit() {
        SaveGame();
    }

    private List<ISaveManager> FindAllSaveManagers() {
        IEnumerable<ISaveManager> saveManagers = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<ISaveManager>();
        return new List<ISaveManager>(saveManagers);
    }
}

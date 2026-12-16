using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Collections;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;
    public static bool isLoaded = false;
    [SerializeField] private bool encrypt;
    [SerializeField] private string fileName;
    private GameData gameData;
    private List<ISaveManager> saveManagers;
    private FileDataHandler dataHandler;
    private bool chapter;

    [ContextMenu("Delete Save Data")]
    public void DeleteSaveData() {
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encrypt);
        dataHandler.Delete();
    }

    private void Awake() {
    
        if (instance == null) {
            instance = this;
            isLoaded = false;
            if (Ashfall.ChapterSession.Active)
                gameObject.AddComponent<Ashfall.ChapterDirector>();
        } else {
            Destroy(gameObject);
        }

    }

    private void Start() {
        chapter = Ashfall.ChapterSession.Active;
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encrypt);
        // Delay finding save managers to ensure all objects are initialized
        StartCoroutine(DelayedStart());
    }

    private IEnumerator DelayedStart() {
        // Wait for a few frames to ensure all objects are initialized
        yield return new WaitForSeconds(0.1f); // Wait for 0.1 seconds
        
        // Try to find any UI_SkillTreeSlot to verify UI initialization
        var skillSlots = FindObjectsByType<UI_SkillTreeSlot>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Debug.Log($"Found {skillSlots.Length} UI_SkillTreeSlot objects");
        
        if (skillSlots.Length == 0) {
            Debug.LogWarning("No UI_SkillTreeSlot found - UI might not be initialized yet");
            yield return new WaitForSeconds(0.1f); // Wait additional time
        }
        
        saveManagers = FindAllSaveManagers();
        LoadGame();
    }

    public void NewGame() {
        gameData = new GameData();
    }

    public void LoadGame() {
        gameData = chapter ? Ashfall.ChapterSession.StartingData() : dataHandler.Load();
        if (this.gameData == null) {
            Debug.Log("No saved data found");
            NewGame();
        }
        foreach(ISaveManager saveManager in saveManagers) {
            saveManager.LoadData(gameData);
        }

        Debug.Log("Loaded currency " + gameData.currency);
        isLoaded = true;
    }

    public void SaveGame() {
        if (chapter || gameData == null || saveManagers == null || !isLoaded) return;

        foreach(ISaveManager saveManager in saveManagers) {
            saveManager.SaveData(ref gameData);
        }
        dataHandler.Save(gameData);
        
    }

    private void OnApplicationQuit() {
        SaveGame();
    }

    private List<ISaveManager> FindAllSaveManagers() {
        IEnumerable<ISaveManager> saveManagers = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).OfType<ISaveManager>();
        var managerList = new List<ISaveManager>(saveManagers);
        
        // Debug log to see what managers were found
        Debug.Log($"Found {managerList.Count} save managers (including inactive):");
        foreach (var manager in managerList) {
            var mb = manager as MonoBehaviour;
            Debug.Log($"- {manager.GetType().Name} on GameObject: {mb?.gameObject.name} (active: {mb?.gameObject.activeInHierarchy})");
        }
        
        return managerList;
    }

    public bool HasSavedData() {
        if (dataHandler.Load() != null) {
            return true;
        }

        return false;
    }
}

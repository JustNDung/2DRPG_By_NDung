using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour, ISaveManager
{
    public static GameManager instance;
    private Transform player;
    private Ashfall.CastleVaults vaults;
    private Vector3 SavePosition => vaults && vaults.enabled ? vaults.SavePosition : player.position;
    [SerializeField] private Checkpoint[] checkpoints;

    [Header("Lost currency")]
    [SerializeField] private GameObject lostCurrencyPrefab;
    // private GameObjectPooling lostCurrencyPool;
    // [SerializeField] private int lostCurrencyPoolSize = 5;
    public int lostCurrencyAmount;
    [SerializeField] private float lostCurrencyX;
    [SerializeField] private float lostCurrencyY;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // lostCurrencyPool = new GameObjectPooling(lostCurrencyPrefab, lostCurrencyPoolSize);
    }

    private void Start() {
        player = PlayerManager.instance.player.transform;
        if (!Ashfall.ChapterSession.Active) vaults = gameObject.AddComponent<Ashfall.CastleVaults>();
    }
    public void RestartGame()
    {
        SaveManager.instance.SaveGame();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadData(GameData gameData)
    {
        LoadLostCurrency(gameData);

        checkpoints = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None);

        foreach (KeyValuePair<string, bool> pair in gameData.checkpoints)
        {
            foreach (Checkpoint checkpoint in checkpoints)
            {
                if (checkpoint.checkpointId == pair.Key)
                {
                    if (pair.Value)
                    {
                        checkpoint.ActivateCheckpoint();
                    }
                }
            }
        }

        foreach (Checkpoint checkpoint in checkpoints)
        {
            if (gameData.closestCheckpointId == checkpoint.checkpointId)
            {
                player.position = checkpoint.transform.position;
            }
        }
    }

    private void LoadLostCurrency(GameData gameData)
    {
        lostCurrencyAmount = gameData.lostCurrencyAmount;
        lostCurrencyX = gameData.lostCurrencyX;
        lostCurrencyY = gameData.lostCurrencyY;

        if (lostCurrencyAmount > 0) {
            GameObject newLostCurrency = Instantiate(lostCurrencyPrefab, new Vector2(lostCurrencyX, lostCurrencyY), Quaternion.identity);
            newLostCurrency.GetComponent<LostCurrencyController>().currency = lostCurrencyAmount;
        }

        lostCurrencyAmount = 0;
    }

    public void SaveData(ref GameData gameData)
    {
        gameData.lostCurrencyX = SavePosition.x;
        gameData.lostCurrencyY = SavePosition.y;
        gameData.lostCurrencyAmount = lostCurrencyAmount;

        if (FindClosestCheckpoint() != null) {
            gameData.closestCheckpointId = FindClosestCheckpoint().checkpointId;
        }
        
        gameData.checkpoints.Clear();
        foreach(Checkpoint checkpoint in checkpoints) {
            gameData.checkpoints.Add(checkpoint.checkpointId, checkpoint.activated);
        }
    }

    private Checkpoint FindClosestCheckpoint() {
        float closestDistance = Mathf.Infinity;
        Checkpoint closestCheckpoint = null;    

        foreach (var checkpoint in checkpoints) {
            float distanceToCheckpoint = Vector2.Distance(checkpoint.transform.position, SavePosition);

            if (distanceToCheckpoint < closestDistance && checkpoint.activated) {
                closestDistance = distanceToCheckpoint;
                closestCheckpoint = checkpoint;
            }
        }

        return closestCheckpoint;
    }

    public void PauseGame(bool pause) {
        if (pause) {
            Time.timeScale = 0;
        } else {
            Time.timeScale = 1;
        }
    }
}

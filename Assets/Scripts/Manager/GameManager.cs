using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour, ISaveManager
{
    public static GameManager instance;
    [SerializeField] private Checkpoint[] checkpoints;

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
    }

    private void Start() {
        
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadData(GameData gameData)
    {
        checkpoints = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None);
        foreach(KeyValuePair<string, bool> pair in gameData.checkpoints) {
            foreach(Checkpoint checkpoint in checkpoints) {
                if (checkpoint.checkpointId == pair.Key) {
                    if (pair.Value) {
                        checkpoint.ActivateCheckpoint();
                    }
                }
            }
        }
    }

    public void SaveData(ref GameData gameData)
    {
        gameData.checkpoints.Clear();
        checkpoints = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None);
        foreach(Checkpoint checkpoint in checkpoints) {
            gameData.checkpoints.Add(checkpoint.checkpointId, checkpoint.activated);
        }
    }
}

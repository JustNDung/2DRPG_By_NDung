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
        SaveManager.instance.SaveGame();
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

        foreach(Checkpoint checkpoint in checkpoints) {
            if (gameData.closestCheckpointId == checkpoint.checkpointId) {
                PlayerManager.instance.player.transform.position = checkpoint.transform.position;
            }
        }
    }

    public void SaveData(ref GameData gameData)
    {
        gameData.closestCheckpointId = FindClosestCheckpoint().checkpointId;
        gameData.checkpoints.Clear();
        foreach(Checkpoint checkpoint in checkpoints) {
            gameData.checkpoints.Add(checkpoint.checkpointId, checkpoint.activated);
        }
    }

    private Checkpoint FindClosestCheckpoint() {
        float closestDistance = Mathf.Infinity;
        Checkpoint closestCheckpoint = null;    

        foreach (var checkpoint in checkpoints) {
            float distanceToCheckpoint = Vector2.Distance(checkpoint.transform.position, PlayerManager.instance.player.transform.position);

            if (distanceToCheckpoint < closestDistance && checkpoint.activated) {
                closestDistance = distanceToCheckpoint;
                closestCheckpoint = checkpoint;
            }
        }

        return closestCheckpoint;
    }
}

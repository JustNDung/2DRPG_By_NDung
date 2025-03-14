using UnityEngine;

public interface ISaveManager 
{
    void LoadData(GameData gameData);
    void SaveData(ref GameData gameData);
}

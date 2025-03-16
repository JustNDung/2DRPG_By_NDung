using UnityEngine;
using System;
using System.IO;

/// <summary>
/// Handles saving and loading game data to/from a JSON file.
/// </summary>
public class FileDataHandler
{
    private string dataDirPath = "";
    private string dataFileName = "";

    /// <summary>
    /// Initializes a new instance of the FileDataHandler class.
    /// </summary>
    /// <param name="dataDirPath">The directory path where the file will be stored.</param>
    /// <param name="dataFileName">The name of the data file.</param>
    public FileDataHandler(string dataDirPath, string dataFileName)
    {
        this.dataDirPath = dataDirPath;
        this.dataFileName = dataFileName;
    }

    /// <summary>
    /// Saves the game data to a JSON file.
    /// </summary>
    /// <param name="gameData">The game data to save.</param>
    public void Save(GameData gameData)
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName); // Create a full path for file
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)); // Ensure directory exists
            string dataToStore = JsonUtility.ToJson(gameData, true); // Convert to JSON
            
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(dataToStore);
                }
            } // Write to file
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to save data to file: " + fullPath + "\n" + e);
        }
    }

    /// <summary>
    /// Loads the game data from a JSON file.
    /// </summary>
    /// <returns>The loaded GameData object, or null if loading fails.</returns>
    public GameData Load()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);
        GameData loadData = null;
        if (File.Exists(fullPath))
        {
            try
            {
                string dataToLoad = "";
                using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                } // Read from file
                loadData = JsonUtility.FromJson<GameData>(dataToLoad); // Convert from JSON
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to load data from file: " + fullPath + "\n" + e);
            }
        }
        return loadData;
    }

    public void Delete() {
        string fullPath = Path.Combine(dataDirPath, dataFileName);

        if (File.Exists(fullPath)) {
            File.Delete(fullPath);
        }
    }
}

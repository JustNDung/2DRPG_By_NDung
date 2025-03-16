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
    private bool encrypt = false;
    private string codeword = "vaicalonditconbagianhamay";

    /// <summary>
    /// Initializes a new instance of the FileDataHandler class.
    /// </summary>
    /// <param name="dataDirPath">The directory path where the file will be stored.</param>
    /// <param name="dataFileName">The name of the data file.</param>
    public FileDataHandler(string dataDirPath, string dataFileName, bool encrypt)
    {
        this.dataDirPath = dataDirPath;
        this.dataFileName = dataFileName;
        this.encrypt = encrypt;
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

            if (encrypt) {
                Debug.Log("Encrypting");
                dataToStore = EncryptDecrypt(dataToStore);
            }
            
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
                if (encrypt) {
                    dataToLoad = EncryptDecrypt(dataToLoad);
                }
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

    /// <summary>
    /// Encrypts or decrypts the given data using a simple XOR cipher with a repeating codeword.
    /// </summary>
    /// <param name="data">The data to be encrypted or decrypted.</param>
    /// <returns>The encrypted or decrypted result as a string.</returns>
    private string EncryptDecrypt(string data) {
        string result = "";
        for (int i = 0; i < data.Length; i++) {
            result += (char)(data[i] ^ codeword[i % codeword.Length]);
        }
        return result;
    }
}

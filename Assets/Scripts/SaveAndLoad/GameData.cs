using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class GameData 
{
    public int currency;
    public SerializableDictionary<string, bool> skillTree;
    public SerializableDictionary<string, int> inventory;
    public List<string> equimentId;
    public SerializableDictionary<string, bool> checkpoints;

    public GameData() {
        this.currency = 0;
        inventory = new SerializableDictionary<string, int>();
        skillTree = new SerializableDictionary<string, bool>();
        equimentId = new List<string>();
        checkpoints = new SerializableDictionary<string, bool>();
    }
}

using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class Inventory : MonoBehaviour, ISaveManager
{
    public static Inventory instance;
    [SerializeField] private List<ItemData> startingEquipment;
    public List<InventoryItem> equipment;
    public Dictionary<ItemData_Equipment, InventoryItem> equipmentDictionary;

    public List<InventoryItem> inventory;
    public List<InventoryItem> stash;
    public Dictionary<ItemData, InventoryItem> inventoryDictionary;
    public Dictionary<ItemData, InventoryItem> stashDictionary;

    [Header("Inventory UI")] 
    [SerializeField] private Transform inventorySlotParent;
    [SerializeField] private Transform stashSlotParent;
    [SerializeField] private Transform equipmentSlotParent;
    [SerializeField] private Transform statSlotParent;

    private UI_ItemSlot[] inventoryItemSlots;
    private UI_ItemSlot[] stashItemSlots;
    private UI_EquipmentSlot[] equipmentSlots;
    private UI_StatSlot[] statSlots;

    [Header("Item cooldown")]
    public float flaskCooldown {get; private set;}
    public float FlaskRemaining => Mathf.Max(0, lastTimeFlaskUsed + flaskCooldown - Time.time);
    private float armorCooldown;
    private float lastTimeFlaskUsed;
    private float lastTimeUseArmor;
    
    [Header("Database")]
    public List<ItemData> itemDatabase;
    public List<InventoryItem> loadedItem;
    public List<ItemData_Equipment> loadedEquipment;
    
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

    private void Start()
    {
        equipment = new List<InventoryItem>();
        inventory = new List<InventoryItem>();
        stash = new List<InventoryItem>();

        equipmentDictionary = new Dictionary<ItemData_Equipment, InventoryItem>();
        inventoryDictionary = new Dictionary<ItemData, InventoryItem>();
        stashDictionary = new Dictionary<ItemData, InventoryItem>();

        inventoryItemSlots = inventorySlotParent.GetComponentsInChildren<UI_ItemSlot>();
        stashItemSlots = stashSlotParent.GetComponentsInChildren<UI_ItemSlot>();
        equipmentSlots = equipmentSlotParent.GetComponentsInChildren<UI_EquipmentSlot>();
        statSlots = statSlotParent.GetComponentsInChildren<UI_StatSlot>();
        // Find all the component and add all of it into array.
    }

    private void AddStartingEquipment()
    {   
        Debug.Log("Load starting equipment data");
        foreach(ItemData_Equipment item in loadedEquipment) {
            EquipItem(item);
        }

        if (loadedItem.Count > 0) {
            foreach (InventoryItem item in loadedItem) {
                for (int i = 0; i < item.stackSize; i++) {
                    AddItem(item.data);
                }
            }
            return;
        }

        for (int i = 0; i < startingEquipment.Count; i++)
        {
            if (startingEquipment[i] != null) {
                AddItem(startingEquipment[i]);
            }
        }
    }

    /// <summary>
    /// Equip an item into the player's equipment.
    /// </summary>
    /// <param name="item">The item to be equipped.</param>
    /// <remarks>
    /// If the player already has an item equipped with the same type of the item to be equipped, it will be unequipped and placed into the inventory.
    /// </remarks>
    public void EquipItem(ItemData item)
    {
        // Can not equip an equipment which is the same type as an equipment player has equipped.
        ItemData_Equipment newEquipment = item as ItemData_Equipment;
        InventoryItem newItem = new InventoryItem(newEquipment);
        ItemData_Equipment oldEquipment = null;

        foreach (KeyValuePair<ItemData_Equipment, InventoryItem> _equipment in equipmentDictionary)
        {
            if (_equipment.Key.equipmentType == newEquipment.equipmentType)
            {
                oldEquipment = _equipment.Key;
            }
        }

        if (oldEquipment != null)
        {
            UnequipItem(oldEquipment);
            AddItem(oldEquipment);
            // Unequip item which exists with the same item type
        }
        
        equipment.Add(newItem);
        equipmentDictionary.Add(newEquipment, newItem);
        newEquipment.AddModifiers();
        RemoveItem(item);
        UpdateUISlot();
    }

    public void UnequipItem(ItemData_Equipment itemToRemove)
    {
        if (equipmentDictionary.TryGetValue(itemToRemove, out InventoryItem value))
        {
            equipment.Remove(value);
            equipmentDictionary.Remove(itemToRemove);
            itemToRemove.RemoveModifiers();
        }
    }

    // TODO
    // Optimizing Update UiSlot
    private void UpdateUISlot()
    {
        for (int i = 0; i < inventoryItemSlots.Length; i++)
        {
            inventoryItemSlots[i].CleanUpSlot();
        }

        for (int i = 0; i < stashItemSlots.Length; i++)
        {
            stashItemSlots[i].CleanUpSlot();
        }

        for (int i = 0; i < inventory.Count; i++)
        {
            inventoryItemSlots[i].UpdateSlot(inventory[i]);
        }

        for (int i = 0; i < stash.Count; i++)
        {
            stashItemSlots[i].UpdateSlot(stash[i]);
        }

        for (int i = 0; i < equipmentSlots.Length; i++)
        {
            foreach (KeyValuePair<ItemData_Equipment, InventoryItem> _equipment in equipmentDictionary)
            {
                if (_equipment.Key.equipmentType == equipmentSlots[i].equipmentType)
                {
                    equipmentSlots[i].UpdateSlot(_equipment.Value);
                }
            }
        }

        UpdateStatsUI();
    }

    public void UpdateStatsUI()
    {
        for (int i = 0; i < statSlots.Length; i++)
        {
            // Update info stats in character UI
            statSlots[i].UpdateStatValueUI();
        }
    }

    public void AddItem(ItemData itemData)
    {
        switch (itemData.itemType)
        {
            case ItemType.Equipment:
            if (CanAddItem())
                AddToInventory(itemData);
                break;
            case ItemType.Material:
                AddToStash(itemData);
                break;
        }
        UpdateUISlot();
    }

    public bool CanAddItem() {
        if (inventory.Count >= inventoryItemSlots.Length) {
            Debug.Log("No more space");
            return false;
        }

        return true;
    }
    // TODO 
    // Optimizing these 3 function to shorter function.
    private void AddToInventory(ItemData itemData)
    {
        if (inventoryDictionary.TryGetValue(itemData, out InventoryItem value))
        {
            value.AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(itemData);
            inventory.Add(newItem);
            inventoryDictionary.Add(itemData, newItem);
        }
        // Update UI slot from here
    }
    
    private void AddToStash(ItemData itemData)
    {
        if (stashDictionary.TryGetValue(itemData, out InventoryItem value))
        {
            value.AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(itemData);
            stash.Add(newItem);
            stashDictionary.Add(itemData, newItem);
        }
        // Update UI slot from here
    }

    public void RemoveItem(ItemData itemData)
    {
        if (inventoryDictionary.TryGetValue(itemData, out InventoryItem inventoryValue))
        {
            if (inventoryValue.stackSize <= 1)
            {
                inventory.Remove(inventoryValue);
                inventoryDictionary.Remove(itemData);
            }
            else
            {
                inventoryValue.RemoveStack(); 
            }
        }
        
        if (stashDictionary.TryGetValue(itemData, out InventoryItem stashValue))
        {
            if (stashValue.stackSize <= 1)
            {
                stash.Remove(stashValue);
                stashDictionary.Remove(itemData);
            }
            else
            {
                stashValue.RemoveStack(); 
            }
        }
        
        UpdateUISlot();
    }

    
    /// <summary>
    /// Check if the player can craft a certain item.
    /// </summary>
    /// <param name="itemToCraft">The item to craft.</param>
    /// <param name="materials">The materials required to craft the item.</param>
    /// <returns>True if the player can craft the item, false otherwise.</returns>
    public bool CanCraft(ItemData_Equipment itemToCraft, List<InventoryItem> materials)
    {
        List<InventoryItem> materialsToRemove = new List<InventoryItem>();
        for (int i = 0; i < materials.Count; i++)
        {
            if (stashDictionary.TryGetValue(materials[i].data, out InventoryItem value)) {
                // Add this to used materials
                if (value.stackSize < materials[i].stackSize) {
                    return false;
                } else {
                    materialsToRemove.Add(value);
                }
            } else {
                return false;
            }
        }
        // Remove used materials
        for (int i = 0; i < materialsToRemove.Count; i++) {
            RemoveItem(materialsToRemove[i].data);
        }

        AddItem(itemToCraft);
        return true;
    }

    public List<InventoryItem> GetEquipmentList() => equipment;
    public List<InventoryItem> GetStashList() => stash;

    public ItemData_Equipment GetEquipment(EquipmentType equipmentType) {

        ItemData_Equipment equipedItem = null;

        foreach (KeyValuePair<ItemData_Equipment, InventoryItem> _equipment in equipmentDictionary)
        {
            if (_equipment.Key.equipmentType == equipmentType)
            {
                equipedItem = _equipment.Key;
            }
        }
        return equipedItem;
    }

    public void UseFlask() {

        ItemData_Equipment flask = GetEquipment(EquipmentType.Flask);

        if (flask == null) {
            Debug.Log("No flask equipped"); 
            return;
        }

        bool canUseFlask = Time.time > lastTimeFlaskUsed  + flaskCooldown;

        if (canUseFlask) {
            flaskCooldown = flask.itemCoolDown;
            flask.Effect(null);
            lastTimeFlaskUsed = Time.time;
        } else {
            Debug.Log("Flask is on cooldown");
        }

    }

    public bool CanUseArmor() {
        ItemData_Equipment currentArmor = GetEquipment(EquipmentType.Armor);
        if (Time.time > lastTimeUseArmor + armorCooldown) {
            armorCooldown = currentArmor.itemCoolDown;
            lastTimeUseArmor = Time.time;
            return true;
        }
        Debug.Log("Armor is on cooldown");
        return false;
    }

    /// <summary>
    /// Loads the player's inventory data from the provided game data.
    /// </summary>
    /// <param name="gameData">The game data containing the inventory information to load.</param>
    /// <remarks>
    /// This method retrieves the item database and iterates through the inventory data in the game data.
    /// For each item entry, it matches the item ID with the database, creates a new inventory item with the 
    /// specified stack size, and adds it to the loaded items list.
    /// </remarks>
    public void LoadData(GameData gameData)
    {
        Debug.Log("Load inventory data");

        foreach(KeyValuePair<string, int> pair in gameData.inventory) {
            foreach(var item in itemDatabase) {
                if (item != null && item.itemId == pair.Key) {
                    InventoryItem newItem = new InventoryItem(item);
                    newItem.stackSize = pair.Value;

                    loadedItem.Add(newItem);
                }
            }
        }

        foreach(string itemId in gameData.equimentId) {
            foreach(var item in itemDatabase) {
                if (item != null && item.itemId == itemId) {
                    loadedEquipment.Add(item as ItemData_Equipment);
                }
            }
        }

        AddStartingEquipment(); // Add equipment after loading data
    }

    public void SaveData(ref GameData gameData)
    {
        gameData.inventory.Clear();
        gameData.equimentId.Clear();

        foreach(KeyValuePair<ItemData, InventoryItem> pair in inventoryDictionary) {
            gameData.inventory.Add(pair.Key.itemId, pair.Value.stackSize);
        }

        foreach(KeyValuePair<ItemData, InventoryItem> pair in stashDictionary) {
            gameData.inventory.Add(pair.Key.itemId, pair.Value.stackSize);
        }

        foreach(KeyValuePair<ItemData_Equipment, InventoryItem> pair in equipmentDictionary) {
            gameData.equimentId.Add(pair.Key.itemId);
        }

    }

    #if UNITY_EDITOR
    [ContextMenu("Fill up item database")]
    private void FillUpItemDatabase() {
        itemDatabase = new List<ItemData>(GetItemDatabase());
    }
    /// <summary>
    /// Loads all ItemData assets from the "Assets/ItemData/Items" directory and returns them in a list.
    /// </summary>
    /// <returns>A list of all item data assets in the "Assets/ItemData/Items" directory.</returns>
    private List<ItemData> GetItemDatabase() {
        List<ItemData> itemDatabase = new List<ItemData>();
        string[] assetNames = AssetDatabase.FindAssets("", new[] {"Assets/ItemData/Items"});

        foreach(string SOName in assetNames) {
            var SOPath = AssetDatabase.GUIDToAssetPath(SOName);
            var itemData = AssetDatabase.LoadAssetAtPath<ItemData>(SOPath);
            itemDatabase.Add(itemData);
        }     

        return itemDatabase;
    }
    #endif
}

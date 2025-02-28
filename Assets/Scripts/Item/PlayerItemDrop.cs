using System.Collections.Generic;
using UnityEngine;

public class PlayerItemDrop : ItemDrop
{
    [Header("Player's drop")]
    [SerializeField] private float chanceToLoseItem;
    [SerializeField] private float chanceToLoseMaterial;

    /// <summary>
    /// Generates a random amount of items to be dropped from the player's inventory
    /// when they die. The chance of an item being dropped is determined by the
    /// <see cref="chanceToLoseItem"/> and <see cref="chanceToLoseMaterial"/> fields.
    /// </summary>
    public override void GenerateDrop() {
        Inventory inventory = Inventory.instance;

        List<InventoryItem> stashItems = inventory.GetStashList();
        List<InventoryItem> inventoryItems = inventory.GetEquipmentList();
        List<InventoryItem> itemsToUnequip = new List<InventoryItem>();
        List<InventoryItem> materialsToDrop = new List<InventoryItem>();

        foreach (InventoryItem item in inventoryItems) {
            if (Random.Range(0f, 100f) < chanceToLoseItem) {
                DropItem(item.data);
                itemsToUnequip.Add(item);
            }
        }

        foreach (InventoryItem item in stashItems) {
            if (Random.Range(0f, 100f) < chanceToLoseMaterial) {
                DropItem(item.data);
                materialsToDrop.Add(item);
            }
        }

        foreach (InventoryItem item in itemsToUnequip) {
            inventory.UnequipItem(item.data as ItemData_Equipment);
        }

        foreach (InventoryItem item in materialsToDrop) {
            inventory.RemoveItem(item.data);
        }
    }
    // Hàm trên chỉ làm rơi những item ở khi trang bị hoặc material item chứ không rơi item trong inventory.
}

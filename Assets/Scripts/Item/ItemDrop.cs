using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    [SerializeField] private int amountOfItems;
    [SerializeField] private ItemData[] possibleDrop;
    private List<ItemData> dropList = new List<ItemData>();
    [SerializeField] private ItemData itemData;
    [SerializeField] private GameObject dropPrefab;

    /// <summary>
    /// Generates a random amount of items to be dropped.
    /// Checks all items in possibleDrop and adds them to dropList if the dropChance is higher than a random number.
    /// Then, for the amount specified in amountOfItems, it randomly selects an item from dropList and drops it via DropItem.
    /// </summary>
    public virtual void GenerateDrop() {
        dropList.Clear();
        
        foreach (var item in possibleDrop) {
            if (Random.Range(0, 100) <= item.dropChance) {
                dropList.Add(item);
            }
        }

        int itemsToDrop = Mathf.Min(amountOfItems, dropList.Count);
        for (int i = 0; i < itemsToDrop; i++) {
            int randomIndex = Random.Range(0, dropList.Count);
            DropItem(dropList[randomIndex]);
            dropList.RemoveAt(randomIndex);
        }
    }

    public void DropItem(ItemData _itemData)
    {
        GameObject drop = Instantiate(dropPrefab, transform.position, Quaternion.identity);
        Vector2 randomVelocity = new Vector2(Random.Range(-5f, 5f), Random.Range(15f, 20f));
        drop.GetComponent<ItemObject>().SetupItem(_itemData, randomVelocity);
    }


}

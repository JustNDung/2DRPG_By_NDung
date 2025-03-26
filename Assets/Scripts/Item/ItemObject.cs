
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Vector2 velocity;
    [SerializeField] private string inventoryFullText = "Inventory is full!";

    private void SetupVisual() {
        if (itemData == null) return;
        GetComponent<SpriteRenderer>().sprite = itemData.icon;
        gameObject.name = "Item object - " + itemData.itemName;
    }

    public void SetupItem(ItemData itemData, Vector2 velocity) {
        this.itemData = itemData;
        rb.linearVelocity = velocity;
        SetupVisual();
    }

    public void PickupItem()
    {
        if (!Inventory.instance.CanAddItem() && itemData.itemType == ItemType.Equipment) {
            Debug.Log("Pick up item!");
            rb.linearVelocity = new Vector2(0, 7);
            PlayerManager.instance.player.entityFX.CreatePopUpText(inventoryFullText);
            return;
        }

        AudioManager.instance.PlaySFX(18, transform);
        Inventory.instance.AddItem(itemData);
        Destroy(gameObject);
    }
}

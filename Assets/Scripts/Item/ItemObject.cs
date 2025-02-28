
using System;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Vector2 velocity;

    private void OnValidate() {

        if (itemData != null) {
            return;
        }
        
        GetComponent<SpriteRenderer>().sprite = itemData.icon;
        gameObject.name = "Item object - " + itemData.itemName;
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.M)) {
            rb.linearVelocity = velocity;
        }
    }

    public void SetupItem(ItemData itemData, Vector2 velocity) {
        this.itemData = itemData;
        this.velocity = velocity;
    }

    public void PickupItem()
    {
        Inventory.instance.AddItem(itemData);
        Destroy(gameObject);
    }
}

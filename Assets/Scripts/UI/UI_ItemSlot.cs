using TMPro;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_ItemSlot : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private Image itemImage;
    [SerializeField] private TextMeshProUGUI itemText;

    public InventoryItem item; 
    
    public void UpdateSlot(InventoryItem newItem)
    {
        item = newItem;
        itemImage.color = Color.white;
        if (item != null)
        {
            itemImage.sprite = item.data.icon;

            if (item.stackSize > 1)
            {
                itemText.text = item.stackSize.ToString();
            }
            else
            {
                itemText.text = "";
            }
        }
    }

    public void CleanUpSlot()
    {
        item = null;
        itemImage.sprite = null;
        itemImage.color = Color.clear;

        itemText.text = "";
    }

    /// <summary>
    /// Called when this item slot is clicked. If the left control key is held down, the item is removed from the inventory.
    /// If the item is an equipment, it is equipped.
    /// </summary>
    /// <param name="eventData">The pointer event data.</param>
    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (item == null) return;
        if (Input.GetKey(KeyCode.LeftControl)) {
            Inventory.instance.RemoveItem(item.data);
            return;
        }
        if (item.data.itemType == ItemType.Equipment)
        {
            //Debug.Log("Equip item");
            Inventory.instance.EquipItem(item.data);
        }
    }
}

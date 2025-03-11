using TMPro;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_ItemSlot : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] protected Image itemImage;
    [SerializeField] protected TextMeshProUGUI itemText;
    protected UI ui;

    public InventoryItem item; 

    protected virtual void Start() {
        ui = GetComponentInParent<UI>();
    }
    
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

        ui.itemToolTip.HideToolTip();
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        if (item == null) {
            return;
        }

        Vector2 mousePosition = Input.mousePosition;
        float xOffset = 0;
        float yOffset = 0;
        
        if (mousePosition.x > 600) {
            xOffset = -300;
        } else {
            xOffset = 300;
        }

        if (mousePosition.y > 600) {
            yOffset = -300;
        } else {
            yOffset = 300;
        }

        ui.itemToolTip.ShowToolTip(item.data as ItemData_Equipment);
        ui.itemToolTip.transform.position = new Vector2(mousePosition.x + xOffset, mousePosition.y + yOffset);
    }

    public virtual void OnPointerExit(PointerEventData eventData)
    {
        if (item == null) {
            return;
        }
        ui.itemToolTip.HideToolTip();
    }
}

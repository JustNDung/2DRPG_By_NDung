using UnityEngine;
using UnityEngine.EventSystems;
public class UI_CraftSlot : UI_ItemSlot
{
    [SerializeField] private int initialFontSize = 24;
    [SerializeField] private int maxTextLength = 12;
    protected override void Start() {
        base.Start();
    }

    public void SetupCraftSlot(ItemData_Equipment itemData) {
        if (itemData == null) return;   
        item.data = itemData;

        itemImage.sprite = itemData.icon; 
        itemText.text = itemData.name;

        if (itemText.text.Length > maxTextLength) {
            itemText.fontSize *= .7f;   
        } else {
            itemText.fontSize = initialFontSize;
        }
    }

    public override void OnPointerDown(PointerEventData eventData) {
        ui.craftWindow.SetupCraftWindow(item.data as ItemData_Equipment);
    }

}
 
using UnityEngine;
using UnityEngine.EventSystems;
public class UI_CraftSlot : UI_ItemSlot
{
    protected override void Start() {
        base.Start();
    }

    public void SetupCraftSlot(ItemData_Equipment itemData) {
        if (itemData == null) return;   
        item.data = itemData;

        itemImage.sprite = itemData.icon;
        itemText.text = itemData.name;
    }

    public override void OnPointerDown(PointerEventData eventData) {
        ItemData_Equipment _itemToCraft = item.data as ItemData_Equipment;

        if (_itemToCraft != null) {
            Inventory.instance.CanCraft(_itemToCraft, _itemToCraft.craftingMaterials);
        }
    }

}

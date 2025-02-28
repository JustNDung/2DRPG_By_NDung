using UnityEngine;
using UnityEngine.EventSystems;
public class UI_CraftSlot : UI_ItemSlot
{
    private void OnEnable() {
        UpdateSlot(item);
    }

    public override void OnPointerDown(PointerEventData eventData) {
        ItemData_Equipment _itemToCraft = item.data as ItemData_Equipment;

        if (_itemToCraft != null) {
            Inventory.instance.CanCraft(_itemToCraft, _itemToCraft.craftingMaterials);
        }
    }

}

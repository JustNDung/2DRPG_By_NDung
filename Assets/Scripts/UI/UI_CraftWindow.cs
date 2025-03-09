using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftWindow : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemDescription;
    [SerializeField] private Image itemIcon;  
    [SerializeField] private Image[] materialImage;
    [SerializeField] private Button craftButton;

    public void SetupCraftWindow(ItemData_Equipment itemData) {
        craftButton.onClick.RemoveAllListeners();

        for (int i = 0; i < materialImage.Length; i++) {
            materialImage[i].color = Color.clear;
            materialImage[i].GetComponentInChildren<TextMeshProUGUI>().color = Color.clear;
        }

        for (int i = 0; i < itemData.craftingMaterials.Count; i++) {
            materialImage[i].sprite = itemData.craftingMaterials[i].data.icon;
            materialImage[i].color = Color.white;

            TextMeshProUGUI materialSlotText = materialImage[i].GetComponentInChildren<TextMeshProUGUI>();
            materialSlotText.color = Color.white;
            materialSlotText.text = itemData.craftingMaterials[i].stackSize.ToString(); 
        }

        itemIcon.sprite = itemData.icon;
        itemName.text = itemData.name;
        itemDescription.text = itemData.GetDescription();

        craftButton.onClick.AddListener(() => Inventory.instance.CanCraft(itemData, itemData.craftingMaterials));
    }
}

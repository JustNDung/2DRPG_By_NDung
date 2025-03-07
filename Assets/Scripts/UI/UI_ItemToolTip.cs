using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class UI_ItemToolTip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemDescriptionText;
    [SerializeField] private TextMeshProUGUI itemTypeText;
    [SerializeField] private int maxNumberOfLetters = 16;
    [SerializeField] private int initialFontSize = 32;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ShowToolTip(ItemData_Equipment item) {
        if (item == null) {
            return;
        }
        itemNameText.text = item.name;
        itemTypeText.text = item.equipmentType.ToString();
        itemDescriptionText.text = item.GetDescription();

        if (itemNameText.text.Length > maxNumberOfLetters) {
            itemNameText.fontSize *= .07f;
        } else {
            itemNameText.fontSize = initialFontSize;
        }

        gameObject.SetActive(true);
    }

    public void HideToolTip() {
        itemNameText.fontSize = initialFontSize;
        gameObject.SetActive(false); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

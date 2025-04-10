using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_StatSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private string statName;
    [SerializeField] private StatType statType;
    [SerializeField] private TextMeshProUGUI statValueText;
    [SerializeField] private TextMeshProUGUI statNameText;

    [TextArea]
    [SerializeField] private string statDescription;

    private UI ui;

    /// <summary>
    /// Validates and updates the GameObject's name and the associated UI text with the stat name.
    /// This is called in the Unity Editor when any serialized field is modified.
    /// </summary>
    private void OnValidate() {
        gameObject.name = "Stat - " + statName;

        if (statNameText != null) statNameText.text = statName;
    }

    private void Start() {
        UpdateStatValueUI();
        ui = GetComponentInParent<UI>();
    }
    public void UpdateStatValueUI() {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        if (playerStats != null) {
            statValueText.text = playerStats.GetStat(statType).GetValue().ToString();

            if (statType == StatType.Health) {
                statValueText.text = playerStats.GetMaxHp().ToString();
            }

            if (statType == StatType.PhysicalDamage) {
                statValueText.text = (playerStats.physicalDamage.GetValue() + playerStats.strength.GetValue()).ToString();
            }

            if (statType == StatType.MagicalDamage) {
                statValueText.text = (playerStats.magicalDamage.GetValue() 
                + playerStats.intelligence.GetValue() * playerStats.magicDamageIncreasePerIntelligence).ToString();
            }

            if (statType == StatType.CritPower) {
                statValueText.text = (playerStats.critPower.GetValue() + playerStats.strength.GetValue()).ToString();
            }

            if (statType == StatType.CritChance) {
                statValueText.text = (playerStats.critChance.GetValue() + playerStats.agility.GetValue()).ToString();   
            }

            if (statType == StatType.Evasion) {
                statValueText.text = (playerStats.evasion.GetValue() + playerStats.agility.GetValue()).ToString();
            }

            if (statType == StatType.MagicResistance) {
                statValueText.text = (playerStats.magicResistance.GetValue() + playerStats.intelligence.GetValue() * 3).ToString();
            }

        }
    }

    public void OnPointerEnter(PointerEventData eventData) {
        ui.statToolTip.ShowStatDescription(statDescription);
    }

    public void OnPointerExit(PointerEventData eventData) {
        ui.statToolTip.HideStatDescription();
    }
}

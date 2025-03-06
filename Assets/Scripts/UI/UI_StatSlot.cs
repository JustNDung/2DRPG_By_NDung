using TMPro;
using UnityEngine;

public class UI_StatSlot : MonoBehaviour
{
    [SerializeField] private string statName;
    [SerializeField] private StatType statType;
    [SerializeField] private TextMeshProUGUI statValueText;
    [SerializeField] private TextMeshProUGUI statNameText;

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
    }
    public void UpdateStatValueUI() {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        if (playerStats != null) {
            statValueText.text = playerStats.GetStat(statType).GetValue().ToString();
        }
    }
}

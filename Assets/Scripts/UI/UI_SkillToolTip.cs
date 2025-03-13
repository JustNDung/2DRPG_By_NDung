using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_SkillToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI skillText;
    [SerializeField] private TextMeshProUGUI skillNameText; 
    [SerializeField] private int defaultNameFontSize;

    public void ShowToolTip(string skillDescription, string skillName) {
        skillText.text = skillDescription;
        skillNameText.text = skillName;

        AdjustPostion();
        AdjustFontSize(skillNameText);

        gameObject.SetActive(true);
    }

    public void HideToolTip() {
        skillNameText.fontSize = defaultNameFontSize;
        gameObject.SetActive(false);
    }
}

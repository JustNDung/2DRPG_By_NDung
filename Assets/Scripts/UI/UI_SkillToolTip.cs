using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_SkillToolTip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI skillText;
    [SerializeField] private TextMeshProUGUI skillNameText; 

    public void ShowToolTip(string skillDescription, string skillName) {
        skillText.text = skillDescription;
        skillNameText.text = skillName;

        gameObject.SetActive(true);
    }

    public void HideToolTip() {
        gameObject.SetActive(false);
    }
}

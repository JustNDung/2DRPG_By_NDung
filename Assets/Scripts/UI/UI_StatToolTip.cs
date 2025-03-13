using TMPro;
using UnityEngine;

public class UI_StatToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI description;
    public void ShowStatDescription(string statDescription) {
        description.text = statDescription;
        AdjustPostion();

        gameObject.SetActive(true);
    }

    public void HideStatDescription() {
        description.text = "";

        gameObject.SetActive(false);
    }
}

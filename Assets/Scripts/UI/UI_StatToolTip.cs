using TMPro;
using UnityEngine;

public class UI_StatToolTip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI description;
    public void ShowStatDescription(string statDescription) {
        description.text = statDescription;

        gameObject.SetActive(true);
    }

    public void HideStatDescription() {
        description.text = "";

        gameObject.SetActive(false);
    }
}

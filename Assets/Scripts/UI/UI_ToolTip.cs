using TMPro;
using UnityEngine;

public class UI_ToolTip : MonoBehaviour
{

    [SerializeField] private float xLimit = 960;
    [SerializeField] private float yLimit = 540;
    [SerializeField] private float xOffset = 150;
    [SerializeField] private float yOffset = 150;
    [SerializeField] private int maxLengthTextPerLine = 12;
    [SerializeField] private float textMutiplier = .8f;

    public void AdjustPostion() {
        Vector2 mousePosition = Input.mousePosition;

        float xOffset = 0;
        float yOffset = 0;
        
        if (mousePosition.x > xLimit) {
            xOffset = -this.xOffset;
        } else {
            xOffset = this.xOffset;
        }

        if (mousePosition.y > yLimit) {
            yOffset = -this.yOffset;
        } else {
            yOffset = this.yOffset;
        }

        transform.position = new Vector2(mousePosition.x + xOffset, mousePosition.y + yOffset);
    }

    public void AdjustFontSize(TextMeshProUGUI text) {
        if (text.text.Length > maxLengthTextPerLine) {
            text.fontSize *= textMutiplier;
        }
    }
}

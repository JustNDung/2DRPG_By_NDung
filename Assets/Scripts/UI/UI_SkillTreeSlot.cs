using UnityEngine;
using UnityEngine.UI;

public class UI_SkillTreeSlot : MonoBehaviour
{
    public bool unlocked;

    [SerializeField] private string skillName;
    [TextArea]
    [SerializeField] private string skillDescription;
    [SerializeField] private Color lockedSkillColor;
    [SerializeField] private UI_SkillTreeSlot[]shouldBeUnlocked;
    [SerializeField] private UI_SkillTreeSlot[] shouldBeLocked;
    [SerializeField] private Image skillImage;

    private void OnValidate() {
        gameObject.name = "SkillTreeSlot_UI - " + skillName;
    }
    private void Start() {
        skillImage = GetComponent<Image>();
        skillImage.color = lockedSkillColor;
        GetComponent<Button>().onClick.AddListener(() => UnlockSkillSlot());
    }

    public void UnlockSkillSlot() {
        for (int i = 0; i < shouldBeUnlocked.Length; i++) {
            if (!shouldBeUnlocked[i].unlocked) {
                Debug.Log("Cannot unlock skill");
                return;
            }
        }

        for (int i = 0; i < shouldBeLocked.Length; i++) {
            if (shouldBeLocked[i].unlocked) {
                Debug.Log("Cannot unlock skill");
                return;
            }
        }

        unlocked = true;
        skillImage.color = Color.white;
    }
}

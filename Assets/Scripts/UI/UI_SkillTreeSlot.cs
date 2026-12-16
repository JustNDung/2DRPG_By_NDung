using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_SkillTreeSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISaveManager
{
    private UI ui;
    public bool unlocked;
    [SerializeField] private int skillPrice;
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

    private void Awake() {
        GetComponent<Button>().onClick.AddListener(() => UnlockSkillSlot());
    }
    private void Start() {
        Debug.Log("Started skill tree slot");
        skillImage = GetComponent<Image>();
        ui = GetComponentInParent<UI>();

        skillImage.color = lockedSkillColor;

        if (unlocked) {
            skillImage.color = Color.white;
        }
    }

    public void UnlockSkillSlot() {
        if (unlocked || Ashfall.ChapterSession.Active) {
            return;
        }
        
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

        if (!PlayerManager.instance.HaveEnoughMoney(skillPrice)) return;
        unlocked = true;
        skillImage.color = Color.white;
    }

    /// <summary>
    /// Called when the pointer enters this UI object. Shows a skill tooltip at the mouse position with an offset to avoid overlap.
    /// Choose the offset based on the mouse position.
    /// </summary>
    /// <param name="eventData">The pointer event data.</param>
    public void OnPointerEnter(PointerEventData eventData) {
        ui.skillToolTip.ShowToolTip(skillDescription, skillName, skillPrice);
    }

    public void OnPointerExit(PointerEventData eventData) {
        ui.skillToolTip.HideToolTip();
    }

    public void LoadData(GameData gameData)
    {
        Debug.Log("Loaded skill tree"); 
        if (gameData.skillTree.TryGetValue(skillName, out bool value)) {
            unlocked = value;
            if (skillImage) skillImage.color = unlocked ? Color.white : lockedSkillColor;
        }
    }

    public void SaveData(ref GameData gameData)
    {
        Debug.Log("Saved skill tree");
        if (gameData.skillTree.TryGetValue(skillName, out bool value)) {
            gameData.skillTree.Remove(skillName);
            gameData.skillTree.Add(skillName, unlocked);
        } else {
            gameData.skillTree.Add(skillName, unlocked);
        }
    }
}

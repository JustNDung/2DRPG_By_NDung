using UnityEngine;
using UnityEngine.UI;

public class Dodge_Skill : Skill
{
    [Header("Dodge")]
    [SerializeField] private UI_SkillTreeSlot unlockDodgeButton;
    [SerializeField] private float evasionAmount = 10f;
    public bool dodgeUnlocked;
    [Header("Mirage dodge")]
    [SerializeField] private UI_SkillTreeSlot unlockMirageDodgeButton;
    public bool dodgeMirageUnlocked;
    protected override void Start() {
        base.Start();

        unlockDodgeButton.GetComponent<Button>().onClick.AddListener(() => UnlockDodge());
        unlockMirageDodgeButton.GetComponent<Button>().onClick.AddListener(() => UnlockMirageDodge());
    }

    protected override void CheckUnlock() {
        // Skip initial unlock check, will be handled by button click
        UnlockDodge();
        UnlockMirageDodge();
    }
    
    private void UnlockDodge() {
        if (unlockDodgeButton.unlocked && !dodgeUnlocked && Inventory.instance != null) {
            player.characterStats.evasion.AddModifier(evasionAmount);
            Inventory.instance.UpdateStatsUI();
            dodgeUnlocked = true;
        }
    }

    private void UnlockMirageDodge() {
        if (unlockMirageDodgeButton.unlocked && !dodgeMirageUnlocked) {
            dodgeMirageUnlocked = true;
        }
    }

    public void CreateMirageOnDodge() {
        if (dodgeMirageUnlocked) {
            SkillManager.instance.clone.CreateClone(player.transform, new Vector2(2, 0) * player.facingDirection);
        }
    }   
}

using UnityEngine;
using UnityEngine.UI;

public class Parry_Skill : Skill
{
    [Header("Parry")]
    [SerializeField] private UI_SkillTreeSlot parryUnlockButton;
    public bool parryUnlocked { get; private set; }
    [Header("Parry restore")]
    [SerializeField] private UI_SkillTreeSlot restoreUnlockButton;
    [Range(0f, 1f)]    
    [SerializeField] private float restoreHealthPercentage;
    public bool restoreUnlocked { get; private set; }
    [Header("Parry with mirage")]
    [SerializeField] private UI_SkillTreeSlot parryMirageUnlockButton;
    public bool parryMirageUnlocked { get; private set; }

    protected override void Start()
    {
        base.Start();
        parryUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockParry());
        restoreUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockRestore());
        parryMirageUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockParryMirage());
    }

    public override void UseSkill()
    {
        base.UseSkill();
        if (restoreUnlocked) {
            float restoreAmount = player.characterStats.GetMaxHp() * restoreHealthPercentage;
            player.characterStats.IncreaseHealthBy(restoreAmount);
        }
    }

    protected override void CheckUnlock()
    {
        base.CheckUnlock();
        UnlockParry();
        UnlockRestore();
        UnlockParryMirage();
    }

    private void UnlockParry() {
        if (parryUnlockButton.unlocked) {
            parryUnlocked = true;
        }
    }

    private void UnlockRestore() {
        if (restoreUnlockButton.unlocked) {
            restoreUnlocked = true;
        }
    }

    private void UnlockParryMirage() {
        if (parryMirageUnlockButton.unlocked) {
            parryMirageUnlocked = true;
        }
    }

    public void MakeMirageOnParry(Transform respawnTransform) {
        if (parryMirageUnlocked) {
            SkillManager.instance.clone.CreateCloneWithDelay(respawnTransform);
        }
    }
}

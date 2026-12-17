using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Crystal_Skill : Skill
{
    [SerializeField] private float crystalDuration;
    [SerializeField] private GameObject crystalPrefab;
    private GameObject currentCrystal;
    public bool HasAnchor => currentCrystal;
    public event System.Action<Vector3> Cast;
    public event System.Action<Vector3, Vector3> Blink;

    [Header("Crystal mirage")]
    [SerializeField] private UI_SkillTreeSlot unlockCloneInsteadOfCrystalButton;
    [SerializeField] private bool cloneInsteadOfCrystal;
    [Header("Crystal simple")]
    [SerializeField] private UI_SkillTreeSlot unlockCrystalButton;
    public bool crystalUnlocked { get; private set; }
    
    [Header("Explosive crystal")] 
    [SerializeField] private UI_SkillTreeSlot unlockExplodeButton;
    [SerializeField] private bool canExplode;

    [Header("Moving crystal")] 
    [SerializeField] private UI_SkillTreeSlot unlockMovingCrystalButton;
    [SerializeField] private bool canMoveToEnemy;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float attackCheckRadius = 25f;

    [Header("Multi stacking crystal")] 
    [SerializeField] private UI_SkillTreeSlot unlockMuiltiStackButton;
    [SerializeField] private int amountOfStacks;
    [SerializeField] private bool canUseMultiStacks;
    [SerializeField] private float multiStackCooldown;
    [SerializeField] private float useTimeWindow;
    [SerializeField] private List<GameObject> crystalLeft = new List<GameObject>();

    protected override void Start() {
        base.Start();

        unlockCrystalButton.GetComponent<Button>().onClick.AddListener(() => UnlockCrystal());
        unlockCloneInsteadOfCrystalButton.GetComponent<Button>().onClick.AddListener(() => UnlockCloneInsteadOfCrystal());
        unlockExplodeButton.GetComponent<Button>().onClick.AddListener(() => UnlockExplode());
        unlockMovingCrystalButton.GetComponent<Button>().onClick.AddListener(() => UnlockMovingCrystal());
        unlockMuiltiStackButton.GetComponent<Button>().onClick.AddListener(() => UnlockMultiStack());
    }

    #region Unlock Skill Region

    protected override void CheckUnlock()
    {
        base.CheckUnlock();
        UnlockCrystal();
        UnlockCloneInsteadOfCrystal();
        UnlockExplode();
        UnlockMovingCrystal();
        UnlockMultiStack();
    }
    private void UnlockCrystal() {
        if (unlockCrystalButton.unlocked) {
            crystalUnlocked = true;
        }
    }

    private void UnlockCloneInsteadOfCrystal() {
        if (unlockCloneInsteadOfCrystalButton.unlocked) {
            cloneInsteadOfCrystal = true;
        }
    }

    private void UnlockExplode() {
        if (unlockExplodeButton.unlocked) {
            canExplode = true;
        }
    }

    private void UnlockMovingCrystal() {
        if (unlockMovingCrystalButton.unlocked) {
            canMoveToEnemy = true;
        }
    }

    private void UnlockMultiStack() {
        if (unlockMuiltiStackButton.unlocked) {
            canUseMultiStacks = true;
            RefillCrystal();
        }
    }
    #endregion
    
    public override void UseSkill()
    {
        base.UseSkill();

        if (CanUseMultiStacks())
        {
            return;
        }
        
        if (currentCrystal == null)
        {
            if (CanUseSkill())
            {
                CreateCrystal();
                Cast?.Invoke(player.transform.position);
            }
        }
        else
        {
            if (canMoveToEnemy)
            {
                return;
            }
            // Dịch chuyển player :
            Vector2 playerPos = player.transform.position;
            player.transform.position = currentCrystal.transform.position;
            currentCrystal.transform.position = playerPos;
            Blink?.Invoke(playerPos, player.transform.position);

            if (cloneInsteadOfCrystal)
            {
                SkillManager.instance.clone.CreateClone(currentCrystal.transform, Vector3.zero);
                Destroy(currentCrystal);
            }
            else
            {
                currentCrystal.GetComponent<Crystal_Skill_Controller>()?.FinishCrystal();
            }
        }
    }

    public void DiscardAnchor()
    {
        if (currentCrystal) Destroy(currentCrystal);
        currentCrystal = null;
    }

    public void CreateCrystal()
    {
        currentCrystal = Instantiate(crystalPrefab, player.transform.position, Quaternion.identity);
        Crystal_Skill_Controller crystalSkillController = currentCrystal.GetComponent<Crystal_Skill_Controller>();
        crystalSkillController.SetupCrystal(Ashfall.ChapterSession.Recall ? 6 : crystalDuration, canExplode
            , canMoveToEnemy, moveSpeed, FindClosestEnemy(currentCrystal.transform, attackCheckRadius)
            , player
        ); 
    }
    
    public void CurrentCrystalChooseRandomTarget()
    {
        if (currentCrystal != null)
        {
            currentCrystal.GetComponent<Crystal_Skill_Controller>()?.ChooseRandomEnemy();
        }
    }

    private bool CanUseMultiStacks()
    {
        if (canUseMultiStacks)
        {
            if (cooldownTimer > 0) return true;
            if (crystalLeft.Count > 0)
            {
                if (crystalLeft.Count == amountOfStacks)
                {
                    Invoke("ResetAbility", useTimeWindow);
                }
                GameObject crystalToSpawn = crystalLeft[crystalLeft.Count - 1];
                GameObject newCrystal = Instantiate(crystalToSpawn, player.transform.position, Quaternion.identity);
                Cast?.Invoke(player.transform.position);
                
                crystalLeft.Remove(crystalToSpawn);
                newCrystal.GetComponent<Crystal_Skill_Controller>().SetupCrystal(crystalDuration, canExplode 
                    , canMoveToEnemy, moveSpeed, FindClosestEnemy(newCrystal.transform, attackCheckRadius)
                    , player
                );
                if (crystalLeft.Count == 0)
                {
                    CancelInvoke(nameof(ResetAbility));
                    ResetAbility();
                }
            }
            return true;
        }

        return false;
    }
    
    private void RefillCrystal()
    {
        int amountToAdd = amountOfStacks - crystalLeft.Count;
        for (int i = 0; i < amountToAdd; i++)
        {
            crystalLeft.Add(crystalPrefab);
        }
    }

    private void ResetAbility()
    {
        if (cooldownTimer > 0)
        {
            return;
        }
        cooldown = cooldownTimer = multiStackCooldown;
        RefillCrystal();
    }
}

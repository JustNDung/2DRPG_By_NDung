
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Clone_Skill : Skill
{
    [Header("Clone info")]
    [SerializeField] private float attackMultiplier;
    [SerializeField] private GameObject clonePrefab;
    private Transform cloneParent;
    [SerializeField] private int clonePoolSize;
    private GameObjectPooling clonePool;
    [SerializeField] private float cloneDuration;
    [Header("Aggresive clone")]
    [SerializeField] private UI_SkillTreeSlot aggresiveCloneUnlockButton;
    [SerializeField] private float aggresiveCloneAttackMultiplier;
    public bool canApplyOnHitEffect { get; private set; }

    [Header("Clone attack")]
    [SerializeField] private UI_SkillTreeSlot cloneAttackUnlockButton;
    [SerializeField] private float cloneAttackMultiplier;
    [SerializeField] private bool canAttack;
    [SerializeField] private float attackCheckRadius = 25f;
    [SerializeField] private float cloneDelay = 0.4f;
    [Header("Mutiple clone")]
    [SerializeField] private UI_SkillTreeSlot mutipleCloneUnlockButton;
    [SerializeField] private float mutipleCloneAttackMultiplier;
    [SerializeField] private bool canDuplicateClone;
    [SerializeField] private float createCloneRate = 35f;
    [Header("Crystal instead of clone")]
    [SerializeField] private UI_SkillTreeSlot crystalInsteadOfCloneUnlockButton;
    public bool crystalInsteadOfClone;

    protected override void Start()
    {
        base.Start(); 

        cloneAttackUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockCloneAttack());
        mutipleCloneUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockMutipleClone());
        crystalInsteadOfCloneUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockCrystalInsteadOfClone());
        aggresiveCloneUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockAggresiveClone());

        cloneParent = new GameObject("PlayerCloneHolder").transform;
        clonePool = new GameObjectPooling(clonePrefab, clonePoolSize, cloneParent);
    }

    #region Unlock region

    protected override void CheckUnlock()
    {
        base.CheckUnlock();
        UnlockCloneAttack();
        UnlockMutipleClone();
        UnlockCrystalInsteadOfClone();
        UnlockAggresiveClone();
    }

    private void UnlockCloneAttack() {
        if (cloneAttackUnlockButton.unlocked) {
            canAttack = true;
            attackMultiplier = cloneAttackMultiplier;
        }
    }

    private void UnlockMutipleClone() {
        if (mutipleCloneUnlockButton.unlocked) {
            canDuplicateClone = true;
            attackMultiplier = mutipleCloneAttackMultiplier;
        }
    }

    private void UnlockCrystalInsteadOfClone() {
        if (crystalInsteadOfCloneUnlockButton.unlocked) {
            crystalInsteadOfClone = true;
        }
    }

    private void UnlockAggresiveClone() {
        if (aggresiveCloneUnlockButton.unlocked) {
            canApplyOnHitEffect = true;
            attackMultiplier = aggresiveCloneAttackMultiplier;
        }  
    }

    #endregion

    public void CreateClone(Transform clonePosition, Vector3 offset)
    {
        if (crystalInsteadOfClone)
        {
            SkillManager.instance.crystal.CreateCrystal();
            return;
        }
        GameObject clone = clonePool.GetAndReturnAfter();
        clone.GetComponent<Clone_Skill_Controller>().SetupClone(clonePosition, cloneDuration
            , canAttack, offset
            , FindClosestEnemy(clone.transform, attackCheckRadius), canDuplicateClone
            , createCloneRate
            , player
            , attackMultiplier
        );
    }
    
    
    public void CreateCloneWithDelay(Transform clonePosition)
    {
        StartCoroutine(CloneDelayCoroutine(clonePosition, new Vector3(2 * player.facingDirection, 0)));
    }

    private IEnumerator CloneDelayCoroutine(Transform clonePosition, Vector3 offset)
    {
        yield return new WaitForSeconds(cloneDelay);
        CreateClone(clonePosition, offset);
    }
}

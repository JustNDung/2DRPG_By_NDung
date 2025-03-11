using System;
using System.Collections;
using UnityEngine;

public class Clone_Skill : Skill
{
    [Header("Clone info")]
    [SerializeField] private GameObject clonePrefab;
    [SerializeField] private int clonePoolSize;
    [SerializeField] private float cloneDuration;
    [SerializeField] private bool canAttack;
    [SerializeField] private float attackCheckRadius = 25f;
    [SerializeField] private float cloneDelay = 0.4f;
    [Header("Clone duplication")]
    [SerializeField] private bool canDuplicateClone;
    [SerializeField] private float createCloneRate = 35f;
    [Header("Crystal instead of clone")]
    public bool crystalInsteadOfClone;
    
    private GameObjectPooling clonePool;

    protected override void Start()
    {
        base.Start(); 
        clonePool = new GameObjectPooling(clonePrefab, clonePoolSize);
    }

    public void CreateClone(Transform clonePosition, Vector3 offset)
    {
        if (crystalInsteadOfClone)
        {
            SkillManager.instance.crystal.CreateCrystal();
            return;
        }
        GameObject clone = clonePool.Get();
        clone.GetComponent<Clone_Skill_Controller>().SetupClone(clonePosition, cloneDuration
            , canAttack, offset
            , FindClosestEnemy(clone.transform, attackCheckRadius), canDuplicateClone
            , createCloneRate
            , player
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

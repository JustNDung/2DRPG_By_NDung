using UnityEngine;
using System.Collections;

public class Skill : MonoBehaviour
{
    public float cooldown;
    public float cooldownTimer;
    protected Player player;
    [SerializeField] protected string cooldownText = "Cooldown";

    protected virtual void Start()
    {
        StartCoroutine(WaitForSaveAndInit());
    }

    protected virtual IEnumerator WaitForSaveAndInit()
    {
        while (!SaveManager.isLoaded)
        {
            yield return null; // Wait one frame
        }
        
        Debug.Log("Check unlock after load complete");
        player = PlayerManager.instance.player;
        CheckUnlock();
    }

    protected virtual void Update()
    {
        cooldownTimer -= Time.deltaTime;
    }

    protected virtual void CheckUnlock() {

    }

    public virtual bool CanUseSkill()
    {
        if (cooldownTimer <= 0)
        {
            // UseSkill();
            cooldownTimer = cooldown;
            return true;
        }

        player.playerFX.CreatePopUpText(cooldownText);
        
        return false;
    }

    public virtual void UseSkill()
    {
        // TODO: Do some skill specific things
    }
    
    protected virtual Transform FindClosestEnemy(Transform checkTransform, float attackDetectedRadius)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(checkTransform.position, attackDetectedRadius);
        
        float closestDistance = Mathf.Infinity;
        Transform closestEnemy = null;

        foreach (var hit in colliders)
        {
            if (hit.TryGetComponent(out Enemy enemy) && !enemy.GetComponent<EnemyStats>().isDead)
            {
                float distanceToEnemy = Vector2.Distance(checkTransform.position, hit.transform.position);

                if (distanceToEnemy < closestDistance)
                {
                    closestEnemy = hit.transform;
                }
            }
        }

        return closestEnemy;
    }
}

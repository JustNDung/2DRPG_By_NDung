using UnityEngine;

public abstract class MultiPhaseSkillSO : ScriptableObject
{

    public float cooldown = 5f;
    public float pressWindow = 2f;
    public int totalPhases = 2;
    protected Player player;
    [SerializeField] protected string cooldownText = "Cooldown";

    protected virtual void CheckUnlock() {

    }
    
    protected virtual Transform FindClosestEnemy(Transform checkTransform, float attackDetectedRadius)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(checkTransform.position, attackDetectedRadius);
        
        float closestDistance = Mathf.Infinity;
        Transform closestEnemy = null;

        foreach (var hit in colliders)
        {
            if (hit.TryGetComponent(out Enemy enemy))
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
    // Định nghĩa các phase riêng biệt
    public abstract void OnPhase(int phaseIndex, GameObject owner);
}

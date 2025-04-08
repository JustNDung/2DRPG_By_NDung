using UnityEngine;

[CreateAssetMenu(menuName = "Ailments/Shock")]
public class ShockEffect : AilmentEffect
{

    [SerializeField] private float shockedDetectedRadius = 25f;
    [SerializeField] private GameObject shockStrikePrefab;
    [SerializeField] private float shockDamage;
    [SerializeField] private float shockDamagePercent = 0.1f;
    public override bool CanApply(GameObject target)
    {
        var handler = target.GetComponent<StatusHandler>();
        return handler != null && !handler.HasAilment(ailmentType);
    }

    public override void ApplyInitialEffect(GameObject target, GameObject source)
    {
        // Apply the initial shock effect with a source (e.g., visual effects, sound, etc.)
        target.GetComponent<EntityFX>()?.ShockFxFor(duration);
        HitNearestTargetWithShockStrike(source);
    }

    public override void TickEffect(GameObject target)
    {
        
    }

    public override void EndEffect(GameObject target)
    {
        
    }

    private void HitNearestTargetWithShockStrike(GameObject source)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(source.transform.position, shockedDetectedRadius);
        
        float closestDistance = Mathf.Infinity;
        Transform closestEnemy = null;

        foreach (var hit in colliders)
        {
            if (hit.TryGetComponent(out Enemy enemy) && Vector2.Distance(source.transform.position, hit.transform.position) > 1)
            {
                float distanceToEnemy = Vector2.Distance(source.transform.position, hit.transform.position);

                if (distanceToEnemy < closestDistance)
                {
                    closestDistance = distanceToEnemy;
                    closestEnemy = hit.transform;
                }
            }
        }

        if (closestEnemy != null)
        {
            GameObject newShockStrike = Instantiate(shockStrikePrefab, source.transform.position, Quaternion.identity);
            newShockStrike.GetComponent<ShockStrike_Controller>().SetupThunder(shockDamage
                , closestEnemy.GetComponent<CharacterStats>()
            );
        }
    }
    
    
}

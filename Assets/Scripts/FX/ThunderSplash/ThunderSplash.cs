using UnityEngine;

public class ThunderSplash : MonoBehaviour
{
    [SerializeField] private float damageInterval = 0.2f;

    private AilmentApplier ailmentApplier;
    [SerializeField] private float thunderSplashLifeTime = 0.5f;
    private CharacterStats sourceStats; // Stats of the entity that created the thunder splash

    private void Awake()
    {
        ailmentApplier = GetComponent<AilmentApplier>();
        
        if (ailmentApplier == null)
        {
            Debug.LogError("AilmentApplier not found on ThunderSplash.");
        }
    }

    public void SetupThunderSplash(Vector3 thunderPos, CharacterStats sourceStats)
    {
        transform.position = thunderPos;
        this.sourceStats = sourceStats;
        PoolManager.Instance.Return("ThunderSplashPool", gameObject, thunderSplashLifeTime);
    }

    private void AttackTrigger() {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 2f, LayerMask.GetMask("Player"));
        foreach (Collider2D collider in colliders)
        {
            if (collider.TryGetComponent(out Player player))
            {
                sourceStats.DoDamage(player.GetComponent<CharacterStats>());
                ailmentApplier.ApplyTo(collider.gameObject);
            }
        }
    }

   
}

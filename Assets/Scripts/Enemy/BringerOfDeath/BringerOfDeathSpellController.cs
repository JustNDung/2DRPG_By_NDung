using UnityEngine;

public class BringerOfDeathSpellController : MonoBehaviour
{
    [SerializeField] private Transform check;
    [SerializeField] private Vector2 boxSize;
    [SerializeField] private LayerMask whatIsPlayer;
    private CharacterStats myStats;
    private AilmentApplier ailmentApplier;

    private void Awake()
    {
        ailmentApplier = GetComponent<AilmentApplier>();
        if (ailmentApplier == null)
        {
            Debug.LogError("AilmentApplier not found on BringerOfDeathSpellController.");
        }  
    }

    public void SetupSpell(CharacterStats stats) {
        myStats = stats;
    }
    private void DoDamageTrigger()
    {
        Collider2D[] detectedObjects = Physics2D.OverlapBoxAll(check.position, boxSize, whatIsPlayer);   

        foreach (var detectedObject in detectedObjects) {
            if (detectedObject.TryGetComponent(out Player player)) {

                detectedObject.GetComponent<Entity>().SetupKnockbackDir(transform);
                if (myStats && !player.characterStats.isInvincible && !player.characterStats.isDead)
                {
                    myStats.DoDamage(player.GetComponent<CharacterStats>());
                    if (ailmentApplier) ailmentApplier.ApplyTo(player.gameObject);
                }

            }
        }
    }

    private void OnDrawGizmos() 
    {
        Gizmos.DrawWireCube(check.position, boxSize);
    }

    private void SelfDestroy() {
        Destroy(gameObject);
    }
}

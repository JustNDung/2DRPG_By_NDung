using UnityEngine;

public class Explosion1_Controller : MonoBehaviour
{
    private Animator anim;
    private CharacterStats myStats;
    private float growSpeed = 15f;
    private float maxSize = 6f;
    private float explosionRadius;
    private bool canGrow = true;
    [SerializeField] private string explode = "Explode";
    private float physical, magical;
    private bool detonated;

    // Update is called once per frame
    void Update()
    {
        if (canGrow) {
            transform.localScale = Vector2.Lerp(transform.localScale
                , new Vector2(maxSize, maxSize), growSpeed * Time.deltaTime
            );
        }

        if (canGrow && maxSize - transform.localScale.x < 0.5f) {
            canGrow = false;
            anim.SetTrigger(explode);
        }

    }

    public void SetupExplosion(CharacterStats stats, float growSpeed, float maxSize
    , float explosionRadius, Transform explPos)
    {
        anim = GetComponent<Animator>();
        myStats = stats;
        // Shady can disappear before the blast reaches its damage frame.
        physical = stats.physicalDamage.GetValue() + stats.strength.GetValue();
        magical = stats.magicalDamage.GetValue() + stats.intelligence.GetValue() * stats.magicDamageIncreasePerIntelligence;
        canGrow = true;
        detonated = false;
        transform.localScale = Vector3.one * .1f;
        anim.Rebind();
        this.growSpeed = growSpeed;
        this.maxSize = maxSize;
        this.explosionRadius = explosionRadius;
        transform.position = explPos.position;

    }

    private void AnimationExplodeEvent()
    {
        if (detonated) return;
        detonated = true;
        Collider2D[] detectedObjects = Physics2D.OverlapCircleAll( 
            transform.position
            , explosionRadius
        );   
        foreach (var detectedObject in detectedObjects)
        {
            if (detectedObject.TryGetComponent(out CharacterStats targetStats))
            {
                if (targetStats.isDead || targetStats.isInvincible || targetStats == myStats) continue;
                if (myStats) myStats.DoDamage(targetStats);
                else
                {
                    targetStats.GetComponent<Entity>().SetupKnockbackDir(transform);
                    targetStats.TakeDamage(Mathf.Max(0, physical - targetStats.armor.GetValue()) +
                        Mathf.Max(0, magical - targetStats.magicResistance.GetValue()));
                }
            }
        }
    }

    private void SelfDestroy() {
        PoolManager.Instance.Return("Explosion1Pool", gameObject, 0.1f);
    }
}

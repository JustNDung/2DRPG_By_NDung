using UnityEngine;

public class Explosion1_Controller : MonoBehaviour
{
    private Animator anim;
    private CharacterStats myStats;
    private float growSpeed = 15f;
    private float maxSize = 6f;
    private float explosionRadius;
    private bool canGrow = true;
    private GameObjectPooling explosionPool;
    [SerializeField] private string explode = "Explode";
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (canGrow) {
            transform.localScale = Vector2.Lerp(transform.localScale
                , new Vector2(maxSize, maxSize), growSpeed * Time.deltaTime
            );
        }

        if (maxSize - transform.localScale.x < 0.5f) {
            canGrow = false;
            anim.SetTrigger(explode);
        }

    }

    public void SetupExplosion(CharacterStats stats, float growSpeed, float maxSize
    , float explosionRadius, GameObjectPooling explosionPool, Transform explPos)
    {
        anim = GetComponent<Animator>();
        myStats = stats;
        this.growSpeed = growSpeed;
        this.maxSize = maxSize;
        this.explosionRadius = explosionRadius;
        this.explosionPool = explosionPool;
        transform.position = explPos.position;

    }

    private void AnimationExplodeEvent()
    {
        Collider2D[] detectedObjects = Physics2D.OverlapCircleAll( 
            transform.position
            , explosionRadius
        );   
        foreach (var detectedObject in detectedObjects)
        {
            if (detectedObject.TryGetComponent(out CharacterStats targetStats))
            {
                detectedObject.GetComponent<Entity>().SetupKnockbackDir(transform);
                if (myStats.GetComponent<IDamageDealer>() != null)
                {
                    myStats.DoDamage(targetStats);
                }
            }
        }
    }

    private void SelfDestroy() {
        explosionPool.Return(gameObject, 0);
    }
}

using UnityEngine;

public class Clone_Skill_Controller : MonoBehaviour
{
    private Player player;
    private SpriteRenderer spriteRenderer;
    private Animator anim;
    [SerializeField] private float colorLosingSpeed;
    private float cloneTimer;
    private float attackMultiplier;
    private Color originalColor;
    [SerializeField] private Transform attackCheck;
    [SerializeField] private float attackCheckRadius = 0.8f;
    private Transform closestEnemy;
    
    private bool canDuplicateClone;
    private int facingDirection = 1;
    private float createCloneRate;

    [SerializeField] private string attackNumber = "AttackNumber";
    [SerializeField] private int minAttackNumber = 1;
    [SerializeField] private int maxAttackNumber = 3;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        cloneTimer -= Time.deltaTime;

        if (cloneTimer < 0)
        {
            spriteRenderer.color = new Color(1, 1, 1, spriteRenderer.color.a - colorLosingSpeed * Time.deltaTime);
            if (spriteRenderer.color.a <= 0)
            {
                PoolManager.Instance.Return("PlayerClonePool", gameObject, 0);
            }
        }
    }
    public void SetupClone(Transform newTransform, float cloneDuration, bool canAttack
        , Vector3 offset, Transform closestEnemy, bool canDuplicateClone
        , float createClonerate, Player player, float attackMultiplier)
    {
        if (canAttack)
        {
            anim.SetInteger(attackNumber, Random.Range(minAttackNumber, maxAttackNumber));
        }

        transform.rotation = Quaternion.identity;
        facingDirection = 1;
        spriteRenderer.color = originalColor;
        transform.position = newTransform.position + offset;
        cloneTimer = cloneDuration;

        this.attackMultiplier = attackMultiplier;
        this.closestEnemy = closestEnemy;
        this.canDuplicateClone = canDuplicateClone;
        this.createCloneRate = createClonerate;
        this.player = player;
        
        FaceClosestTarget();
    }
    
    private void AnimationTrigger()
    {
        cloneTimer = -0.1f;
    }

    private void AttackTrigger()    
    {
        Collider2D[] detectedObjects =
            Physics2D.OverlapCircleAll(attackCheck.position, attackCheckRadius);
        foreach (var detectedObject in detectedObjects)
        {
            if (detectedObject.TryGetComponent(out Enemy enemy))
            {
                //player.characterStats.DoDamage(detectedObject.GetComponent<CharacterStats>());
                //enemy.DamageEffect();
                detectedObject.GetComponent<Entity>().SetupKnockbackDir(transform);
                PlayerStats playerStats = player.GetComponent<PlayerStats>();
                EnemyStats enemyStats = enemy.GetComponent<EnemyStats>();

                playerStats.CloneDoDamage(enemyStats, attackMultiplier);

                if (player.skillManager.clone.canApplyOnHitEffect) {
                    var equipment = Inventory.instance?.GetEquipment(EquipmentType.Weapon);
                    if (equipment != null)
                    {
                       equipment.Effect(detectedObject.transform);
                    }    
                }

                if (canDuplicateClone)
                {
                    if (Random.Range(0, 100) < createCloneRate)
                    {
                        SkillManager.instance.clone.CreateClone(detectedObject.transform, new Vector3(.5f * facingDirection, 0));
                    }
                }
            }
        }
    }

    private void FaceClosestTarget()
    {
        if (closestEnemy != null)
        {
            if (transform.position.x > closestEnemy.position.x)
            {
                facingDirection = -1;
                transform.Rotate(0, 180, 0);
            }
        }
    }
}

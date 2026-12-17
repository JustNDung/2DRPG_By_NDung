using System.Collections;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EntityFX))]    
[RequireComponent(typeof(ItemDrop))]
[RequireComponent(typeof(AilmentApplier))]
[RequireComponent(typeof(StatusHandler))]
public class Enemy : Entity
{
    [SerializeField] protected LayerMask whatIsPlayer;

    [Header("Stunned info")]
    public float stunDuration = 1f;
    public Vector2 stunDirection = new Vector2(10, 12);
    protected bool canBeStunned;
    [SerializeField] protected GameObject counterImage;

    [Header("Move info")]
    public float moveSpeed = 1.5f;
    public float idleTime = 2f;
    public float battleTime = 7f;
    private float defaultMoveSpeed;
    private float slowFactor = 1;
    private int freezes;
    
    [Header("Attack info")]

    public float agroDistance = 2;
    public float attackCooldown = 1.5f;
    public float lastTimeAttacked = -200f;
    public float attackDistance = 2f;
    public EnemyStateMachine stateMachine { get; private set; } 
    public string lastAnimBoolName { get; private set; }
    public EntityFX entityFX { get; private set; }
    protected override void Awake()
    {
        base.Awake();
        stateMachine = new EnemyStateMachine();

        defaultMoveSpeed = moveSpeed;
    }

    protected override void Start()
    {
        base.Start();
        entityFX = GetComponent<EntityFX>();
    }
    protected override void Update()
    {
        base.Update();
        if (Time.timeScale == 0 || (freezes > 0 && !characterStats.isDead)) return;
        stateMachine.currentState.Update();   
    }
    
    public override void SlowEntityBy(float slowPercentage, float duration)
    {
        base.SlowEntityBy(slowPercentage, duration);
        slowFactor = Mathf.Clamp01(1 - slowPercentage);
        ApplySpeed();
        CancelInvoke(nameof(ReturnDefaultSpeed));
        Invoke(nameof(ReturnDefaultSpeed), duration);
    }
    
    protected override void ReturnDefaultSpeed()
    {
        slowFactor = 1;
        ApplySpeed();
    }

    public virtual void AssignLastAnimName(string animBoolName)
    {
        lastAnimBoolName = animBoolName;
    }

    public virtual void FreezeTime(bool timeFrozen)
    {
        freezes = Mathf.Max(0, freezes + (timeFrozen ? 1 : -1));
        if (timeFrozen) SetZeroVelocity();
        ApplySpeed();
    }

    private void ApplySpeed()
    {
        float speed = freezes > 0 ? 0 : slowFactor;
        moveSpeed = defaultMoveSpeed * speed;
        anim.speed = speed;
    }

    public override void Die()
    {
        freezes = 0;
        anim.speed = 1;
        if (counterImage) CloseCounterAttackWindow();
        base.Die();
    }

    public virtual void FreezeTimeFor(float duration) => StartCoroutine(FreezeTimeCoroutine(duration));

    protected virtual IEnumerator FreezeTimeCoroutine(float seconds)
    {
        FreezeTime(true);
        yield return new WaitForSeconds(seconds);
        FreezeTime(false);
    }

    #region Counter attack

    public virtual void OpenCounterAttackWindow() {
        canBeStunned = true;
        counterImage.SetActive(true);
    }

    public virtual void CloseCounterAttackWindow() {
        canBeStunned = false;
        counterImage.SetActive(false);
    }

    #endregion

    public virtual bool CanBeStunned() {
        if (canBeStunned) {
            CloseCounterAttackWindow();
            return true;
        }
        return false;
    }

    public virtual void AnimationFinishTrigger() => stateMachine.currentState.AnimationFinishTrigger();
    public virtual void AnimationSpecialAttackTrigger() {
        
    }

    public virtual RaycastHit2D IsPlayerDetected() 
    => Physics2D.Raycast(wallCheck.position, Vector2.right * facingDirection, Mathf.Max(attackDistance, 12), whatIsPlayer);

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(
            transform.position, 
            new Vector3(transform.position.x + attackDistance * facingDirection, transform.position.y)
        );
    }
}

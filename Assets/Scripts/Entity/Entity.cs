using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public System.Action onFlipped;
    #region Components
    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public SpriteRenderer spriteRenderer { get; private set; }
    public CharacterStats characterStats { get; private set; }
    public CapsuleCollider2D cd { get; private set; }

    #endregion

    [Header("Knockback info")]
    [SerializeField] protected Vector2 knockbackPower = new Vector2(7, 12);
    [SerializeField] protected Vector2 knockbackOffset = new Vector2(.5f, 2f);
    [SerializeField] protected float knockbackDuration = 0.07f;
    protected bool isKnocked;

    [Header("Collision info")]
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected float groundCheckDistance = 1f;
    [SerializeField] protected Transform wallCheck;
    [SerializeField] protected float wallCheckDistance = 0.8f;
    [SerializeField] protected LayerMask whatIsGround;
    public Transform attackCheck;
    public float attackCheckRadius = 1.2f;
    public int facingDirection { get; private set; } = 1;
    protected bool facingRight = true;
    public int knockBackDir { get; private set; }
    protected virtual void Awake()
    {
        
    }

    protected virtual void Start()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        characterStats = GetComponent<CharacterStats>();
        cd = GetComponent<CapsuleCollider2D>();
    }

    protected virtual void Update()
    {
        
    }
    
    public virtual void SlowEntityBy(float slowPercentage, float duration)
    {
        
    }
    
    protected virtual void ReturnDefaultSpeed()
    {
        anim.speed = 1;
    }

    public virtual void DamageImpact()
    {
        if (!isKnocked) StartCoroutine(HitKnockback());
    }

    public virtual void SetupKnockbackDir(Transform damageDirection) {
        if (damageDirection.position.x < transform.position.x) {
            knockBackDir = -1;
        } else {
            knockBackDir = 1;
        }
    }

    public void SetupKnockbackPower(Vector2 knockbackPower) => this.knockbackPower = knockbackPower;

    protected virtual IEnumerator HitKnockback()
    {
        isKnocked = true;

        float xOffset = Random.Range(knockbackOffset.x, knockbackOffset.y);
        rb.linearVelocity = new Vector2((knockbackPower.x + xOffset) * -knockBackDir, knockbackPower.y);
        
        yield return new WaitForSeconds(knockbackDuration);
        isKnocked = false;
        SetupZeroKnockbackPower();
    }

    protected virtual void SetupZeroKnockbackPower() {

    }

    #region Velocity    
    public void SetZeroVelocity() {
        if (isKnocked) return;
        rb.linearVelocity = Vector2.zero;
    } 
    public void SetVelocity(float xVelocity, float yVelocity)
    {
        if (isKnocked) return;
        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
        FlipController(xVelocity);
    }
    #endregion

    #region Collision
    public virtual bool IsGroundedDetected() => Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround);
    public virtual bool IsWallDetected() => Physics2D.Raycast(wallCheck.position, Vector2.right * facingDirection, wallCheckDistance, whatIsGround);
    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x, groundCheck.position.y - groundCheckDistance, groundCheck.position.z));   
        Gizmos.DrawLine(wallCheck.position, wallCheck.position + Vector3.right * wallCheckDistance * facingDirection);
        Gizmos.DrawWireSphere(attackCheck.position, attackCheckRadius);
    }
    #endregion

    #region Flip
    public virtual void Flip()
    {
        facingDirection *= -1;
        facingRight = !facingRight;
        transform.Rotate(0.0f, 180.0f, 0.0f);

        if (onFlipped != null)
        {
            onFlipped();
        }
    }

    public virtual void FlipController(float x) {
        if (x > 0 && !facingRight) {
            Flip();
        } else if (x < 0 && facingRight) {
            Flip();
        }
    }

    public virtual void SetupDefaultFacingDirection(int direction) {
        facingDirection = direction;

        if (facingDirection == -1) {
            facingRight = false;
        }
    }
    #endregion
    public virtual void Die()
    {
        
    } 
}

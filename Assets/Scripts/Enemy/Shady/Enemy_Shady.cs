using UnityEngine;

public class Enemy_Shady : Enemy
{
    [Header("Shady specific")]
    public float battleMoveSpeed;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private int explosionPoolSize = 1;
    private Transform explosionPoolParent;
    private GameObjectPooling explosionPool;
    [SerializeField] private float growSpeed;
    [SerializeField] private float maxSize;
    #region States
    public ShadyIdleState idleState;
    public ShadyMoveState moveState;
    public ShadyBattleState battleState;
    public ShadyStunnedState stunnedState;
    public ShadyDeadState deadState;
    
    [SerializeField] private string idle = "Idle";
    [SerializeField] private string move = "Move";
    [SerializeField] private string attack = "Attack";
    [SerializeField] private string stunned = "Stunned";
    [SerializeField] private string battle = "MoveFast";
    [SerializeField] private string dead = "Dead";
    #endregion

    // Methods
    protected override void Awake()
    {
        base.Awake();
        // Initialize states and arrow pool
        idleState = new ShadyIdleState(stateMachine, this, idle, this);
        moveState = new ShadyMoveState(stateMachine, this, move, this);
        battleState = new ShadyBattleState(stateMachine, this, battle, this);
        stunnedState = new ShadyStunnedState(stateMachine, this, stunned, this);
        deadState = new ShadyDeadState(stateMachine, this, dead, this);

        explosionPoolParent = new GameObject(name + "Explosion Pool").transform;
        explosionPool = new GameObjectPooling(explosionPrefab, explosionPoolSize, explosionPoolParent);
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
    }

    public override bool CanBeStunned()
    {
        if (base.CanBeStunned())
        {
            stateMachine.ChangeState(stunnedState);
            return true;
        }
        return false;
    }

    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);
    }

    public override void AnimationSpecialAttackTrigger()
    {
        GameObject explosion = explosionPool.Get();

        if (explosion.TryGetComponent(out Explosion1_Controller explosionController)) {
            Transform explPos = attackCheck.transform;
            explosionController.SetupExplosion(characterStats, growSpeed, maxSize, attackCheckRadius, explosionPool, explPos);

            cd.enabled = false;
            rb.gravityScale = 0;
        }
    }

    public void SelfDestroy() {
        Destroy(gameObject);
    }
}
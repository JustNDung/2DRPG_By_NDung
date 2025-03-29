
using UnityEngine;

public class Enemy_Archer : Enemy
{
    [Header("Archer specific info")]
    public Vector2 jumpVelocity;
    public float jumpCooldown;
    public float safeDistance;
    [SerializeField] private float arrowSpeed;
    [SerializeField] private float arrowDamage;
    [HideInInspector] public float lastTimeJumped;
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private int arrowPoolSize = 2;
    private Transform arrowPoolParent;
    private GameObjectPooling arrowPool;
    #region States
    public ArcherIdleState idleState { get; private set; }
    public ArcherMoveState moveState { get; private set; }
    public ArcherBattleState battleState { get; private set; }
    public ArcherAttackState attackState { get; private set; }
    public ArcherStunnedState stunnedState { get; private set; }
    public ArcherDeadState deadState { get; private set; }
    public ArcherJumpState jumpState { get; private set; }
    
    [SerializeField] private string idle = "Idle";
    [SerializeField] private string move = "Move";
    [SerializeField] private string attack = "Attack";
    [SerializeField] private string stunned = "Stunned";
    [SerializeField] private string jump = "Jump";

    #endregion
    private Vector2 velocity;
    protected override void Awake()
    {
        base.Awake();
        idleState = new ArcherIdleState(stateMachine, this, idle, this);
        moveState = new ArcherMoveState(stateMachine, this, move, this);
        battleState = new ArcherBattleState(stateMachine, this, idle, this);
        attackState = new ArcherAttackState(stateMachine, this, attack, this);
        stunnedState = new ArcherStunnedState(stateMachine, this, stunned, this);
        deadState = new ArcherDeadState(stateMachine, this, idle, this);
        jumpState = new ArcherJumpState(stateMachine, this, jump, this);

        arrowPoolParent = new GameObject(name + "Arrow Pool").transform;
        arrowPool = new GameObjectPooling(arrowPrefab, arrowPoolSize, arrowPoolParent);
    }

    protected override void Start()
    {
        base.Start(); 
        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
        velocity = rb.linearVelocity;
    }

    public override bool CanBeStunned()
    {
        if (base.CanBeStunned()) {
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
        Debug.Log("Special attack triggered");
        GameObject arrow = arrowPool.Get();
        
        if (arrow.TryGetComponent(out Arrow_Controller arrowController)) {
            Transform arrowPos = attackCheck.transform;
            arrowController.SetupArrow(arrowPos, arrowPool, arrowPoolParent, characterStats, arrowSpeed);
        }
    }
}
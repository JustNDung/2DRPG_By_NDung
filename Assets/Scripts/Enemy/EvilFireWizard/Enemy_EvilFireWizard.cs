using UnityEngine;

public class Enemy_EvilFireWizard : Enemy
{
    [Header("Attack state")]
    public float attackDuration = 3f;
    public float windownBetweenAttacks = 1f;

    [Header("Fireball")]
    [SerializeField] private GameObject fireballPrefab;
    private Transform fireBallParent;
    [SerializeField] private int fireballPoolSize = 1;
    private GameObjectPooling fireballPool;
    [SerializeField] private Vector3 fireBallOffset;
    [SerializeField] private float xVelocity;
    [SerializeField] private IgniteEffect igniteEffect; // Tham chiếu đến IgniteEffect
    public float distanceToShoot;
    public float lastTimeShoot = -200f;
    public float shootCooldown;

    #region States
    public EFWIdleState idleState { get; private set; }
    public EFWMoveState moveState { get; private set; }
    public EFWDeadState deadState { get; private set; }
    public EFWAttackState attackState { get; private set; }
    public EFWStunnedState stunnedState { get; private set; }
    public EFWBattleState battleState { get; private set; }
    public EFWShootFireBallState shootFireBallState { get; private set; }
    [SerializeField] private string idle = "Idle";
    [SerializeField] private string move = "Move";
    [SerializeField] private string attack = "Attack";
    [SerializeField] private string stunned = "Stunned";
    [SerializeField] private string shootFireBall = "Shoot";
    #endregion
    private Vector2 velocity;
    protected override void Awake()
    {
        base.Awake();
        idleState = new EFWIdleState(stateMachine, this, idle, this);
        moveState = new EFWMoveState(stateMachine, this, move, this);
        battleState = new EFWBattleState(stateMachine, this, move, this);
        attackState = new EFWAttackState(stateMachine, this, attack, this);
        stunnedState = new EFWStunnedState(stateMachine, this, stunned, this);
        deadState = new EFWDeadState(stateMachine, this, idle, this);
        shootFireBallState = new EFWShootFireBallState(stateMachine, this, shootFireBall, this);

        fireBallParent = new GameObject(name + "FireBallHolder").transform;
        fireballPool = new GameObjectPooling(fireballPrefab, fireballPoolSize, fireBallParent);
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

    public void CreateFireball() {
        GameObject fireball = fireballPool.Get();
        Vector3 fireballPos = transform.position + facingDirection * fireBallOffset;

        if (fireball.TryGetComponent(out FireBallController fireballController)) {
            fireballController.SetupFireball(igniteEffect, fireballPos, fireballPool, xVelocity * facingDirection);
        }

    }
}

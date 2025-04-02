using UnityEngine;

public class Enemy_EvilFireWizard : Enemy
{
    [Header("Attack state")]
    public float attackDuration = 3f;
    #region States
    public EFWIdleState idleState { get; private set; }
    public EFWMoveState moveState { get; private set; }
    public EFWDeadState deadState { get; private set; }
    public EFWAttackState attackState { get; private set; }
    public EFWStunnedState stunnedState { get; private set; }
    public EFWBattleState battleState { get; private set; }
    [SerializeField] private string idle = "Idle";
    [SerializeField] private string move = "Move";
    [SerializeField] private string attack = "Attack";
    [SerializeField] private string stunned = "Stunned";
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
}

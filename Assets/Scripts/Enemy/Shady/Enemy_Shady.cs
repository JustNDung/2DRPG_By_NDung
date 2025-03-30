using UnityEngine;

public class Enemy_Shady : Enemy
{
    [Header("Shady specific")]
    public float battleMoveSpeed;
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
        deadState = new ShadyDeadState(stateMachine, this, idle, this);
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
        
    }
}
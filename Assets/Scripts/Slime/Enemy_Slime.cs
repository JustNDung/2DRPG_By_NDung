using UnityEngine;

public class Enemy_Slime : Enemy
{
    #region States
    public SlimeIdleState idleState { get; private set; }
    public SlimeMoveState moveState { get; private set; }
    public SlimeAttackState attackState { get; private set; }
    public SlimeDeadState deadState { get; private set; }
    public SlimeStunnedState stunnedState { get; private set; }
    public SlimeBattleState battleState { get; private set; }
    [SerializeField] private string idle = "Idle";
    [SerializeField] private string move = "Move";
    [SerializeField] private string attack = "Attack";
    [SerializeField] private string stunned = "Stunned";
    #endregion  

    protected override void Awake() {
        base.Awake();

        SetupDefaultFacingDirection(-1);

        idleState = new SlimeIdleState(stateMachine, this, idle, this);
        moveState = new SlimeMoveState(stateMachine, this, move, this);
        attackState = new SlimeAttackState(stateMachine, this, attack, this);
        stunnedState = new SlimeStunnedState(stateMachine, this, stunned, this);
        battleState = new SlimeBattleState(stateMachine, this, move, this);
        deadState = new SlimeDeadState(stateMachine, this, idle, this);
    }
    protected override void Start() {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    protected override void Update() {
        base.Update();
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

using System.Diagnostics;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Enemy_Archer : Enemy
{
    [Header("Archer specific info")]
    public Vector2 jumpVelocity;
    public float jumpCooldown;
    public float safeDistance;
    [HideInInspector] public float lastTimeJumped;
    [SerializeField] private GameObject arrowPrefab;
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
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_BringerOfDeath : Enemy
{
    #region States

    public BringerOfDeathAttackState attackState { get; private set; }
    public BringerOfDeathBattleState battleState { get; private set; }
    public BringerOfDeathDeadState deadState { get; private set; }
    public BringerOfDeathIdleState idleState { get; private set; }
    public BringerOfDeathSpellCastState spellCastState { get; private set; }
    public BringerOfDeathTeleportState teleportState { get; private set; }

    [SerializeField] private string attack = "Attack";
    [SerializeField] private string idle = "Idle";
    [SerializeField] private string teleport = "Teleport";
    [SerializeField] private string spellCast = "SpellCast";
    [SerializeField] private string move = "Move";

    #endregion

    protected override void Awake()
    {
        base.Awake();
        attackState = new BringerOfDeathAttackState(stateMachine, this, attack, this);
        battleState = new BringerOfDeathBattleState(stateMachine, this, move, this);
        deadState = new BringerOfDeathDeadState(stateMachine, this, idle, this);
        idleState = new BringerOfDeathIdleState(stateMachine, this, idle, this);
        spellCastState = new BringerOfDeathSpellCastState(stateMachine, this, spellCast, this);
        teleportState = new BringerOfDeathTeleportState(stateMachine, this, teleport, this);
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);
    }
}

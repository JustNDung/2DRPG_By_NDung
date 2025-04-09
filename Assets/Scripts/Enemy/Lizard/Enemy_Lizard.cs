using UnityEngine;

public class Enemy_Lizard : Enemy
{
    [Header("Fireball")]
    [SerializeField] private GameObject fireballPrefab;
    private Transform fireBallParent;
    [SerializeField] private int fireballPoolSize = 1;
    private GameObjectPooling fireballPool;
    [SerializeField] private Vector3 fireBallOffset;
    [SerializeField] private float xVelocity;
    [SerializeField] private IgniteEffect igniteEffect; // Tham chiếu đến IgniteEffect
    
    #region States
    public LizardAttackState attackState { get; private set; }
    public LizardMoveState moveState { get; private set; }
    public LizardDeadState deadState { get; private set; }
    public LizardBattleState battleState { get; private set; }
    public LizardStunnedState stunnedState { get; private set; }
    [SerializeField] private string move = "Move";
    [SerializeField] private string attack = "Attack";
    [SerializeField] private string stunned = "Stunned";

    #endregion
    private Vector2 velocity;

    protected override void Awake()
    {
        base.Awake();
        SetupDefaultFacingDirection(-1);
        attackState = new LizardAttackState(stateMachine, this, attack, this);
        moveState = new LizardMoveState(stateMachine, this, move, this);
        battleState = new LizardBattleState(stateMachine, this, move, this);
        stunnedState = new LizardStunnedState(stateMachine, this, stunned, this);
        deadState = new LizardDeadState(stateMachine, this, move, this);

        fireBallParent = new GameObject(name + "FireBallHolder").transform;
        fireballPool = new GameObjectPooling(fireballPrefab, fireballPoolSize, fireBallParent);
    }

    protected override void Start()
    {
        base.Start(); 
        stateMachine.Initialize(moveState);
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

    public override void AnimationSpecialAttackTrigger()
    {
        base.AnimationSpecialAttackTrigger();
        CreateFireball();
    }

}

using System;
using System.Collections;
using UnityEngine;

public class Player : Entity
{
    [SerializeField] private float crystalSkillPhaseWindow = 2f;
    private float crystalSkillPhaseWindowTimer;
    public GameObject sword; 
    public SkillManager skillManager;
    public PlayerFX playerFX { get; private set; }

    [Header("Attack details")]
    public Vector2[] attackMovement;

    public float counterAttackDuration = 0.2f;
    public bool isBusy {get; private set;}

    [Header("Move info")]
    public float moveSpeed = 12f;
    public float jumpForce = 16f;
    public float swordReturnImpact = 10f;
    private float defaultMoveSpeed;
    private float defaultJumpForce;

    [Header("Dash info")]
    public float dashSpeed;
    public float dashDuration;
    private float defaultDashSpeed;
    public float dashDir { get; private set; }

    #region States
    public PlayerStateMachine stateMachine { get; private set; }
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerAirState airState { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerWallSlideState wallSlideState { get; private set; }
    public PlayerWallJumpState wallJumpState { get; private set; }
    public PlayerPrimaryAttackState primaryAttackState { get; private set; }
    public PlayerCounterAttackState counterAttackState { get; private set; }
    public PlayerAimSwordState aimSwordState { get; private set; }
    public PlayerCatchSwordState catchSwordState { get; private set; }
    public PlayerBlackHoleState blackHoleState { get; private set; }
    public PlayerDeadState deadState { get; private set; }  
    
    [SerializeField] private String idle = "Idle";
    [SerializeField] private String move = "Move"; 
    [SerializeField] private String jump = "Jump";
    [SerializeField] private String dash = "Dash";
    [SerializeField] private String wallSlide = "WallSlide";
    [SerializeField] private String primaryAttack = "Attack";
    [SerializeField] private String counterAttack = "CounterAttack";
    [SerializeField] private String aimSword = "AimSword";
    [SerializeField] private String catchSword = "CatchSword";
    [SerializeField] private String dead = "Dead";

    #endregion
    protected override void Awake()
    {
        base.Awake();
        stateMachine = new PlayerStateMachine();

        idleState = new PlayerIdleState(this, stateMachine, idle);
        moveState = new PlayerMoveState(this, stateMachine, move);
        jumpState = new PlayerJumpState(this, stateMachine, jump);
        airState = new PlayerAirState(this, stateMachine, jump);
        dashState = new PlayerDashState(this, stateMachine, dash);
        wallSlideState = new PlayerWallSlideState(this, stateMachine, wallSlide);
        wallJumpState = new PlayerWallJumpState(this, stateMachine, jump);

        primaryAttackState = new PlayerPrimaryAttackState(this, stateMachine, primaryAttack);
        counterAttackState = new PlayerCounterAttackState(this, stateMachine, counterAttack);
        
        aimSwordState = new PlayerAimSwordState(this, stateMachine, aimSword);
        catchSwordState = new PlayerCatchSwordState(this, stateMachine, catchSword);
        blackHoleState = new PlayerBlackHoleState(this, stateMachine, jump);
        deadState = new PlayerDeadState(this, stateMachine, dead);
    }
    protected override void Start()
    {
        base.Start();
        playerFX = GetComponent<PlayerFX>();
        skillManager = SkillManager.instance;
        stateMachine.Initialize(idleState);
        
        defaultJumpForce = jumpForce;
        defaultMoveSpeed = moveSpeed;
        defaultDashSpeed = dashSpeed;
    }

    protected override void Update()
    {
        if (Time.timeScale == 0) {
            return;
        }
        
        base.Update();
        stateMachine.currentState.Update();
        CheckForDashInput();

        crystalSkillPhaseWindowTimer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.F) && skillManager.crystal.crystalUnlocked) {
            skillManager.crystal.UseSkill();
            
            crystalSkillPhaseWindowTimer = crystalSkillPhaseWindow;

            if (crystalSkillPhaseWindowTimer < 0) {
                skillManager.crystal.CanUseSkill();
            }

        }

        if (Input.GetKeyDown(KeyCode.Alpha1)) {
            Inventory.instance.UseFlask();
        }
        
    }

    public override void SlowEntityBy(float slowPercentage, float duration)
    {
        base.SlowEntityBy(slowPercentage, duration);
        moveSpeed = moveSpeed * (1 - slowPercentage);
        jumpForce = jumpForce * (1 - slowPercentage);
        dashSpeed = dashSpeed * (1 - slowPercentage);
        anim.speed = anim.speed * (1 - slowPercentage);
        
        Invoke("ReturnDefaultSpeed", duration);
    }

    protected override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();
        moveSpeed = defaultMoveSpeed;
        jumpForce = defaultJumpForce;
        dashSpeed = defaultDashSpeed;
    }

    public void AssignNewSword(GameObject newSword)
    {
        sword = newSword;
    }

    public void CatchSword()
    {
        stateMachine.ChangeState(catchSwordState);
        Destroy(sword);
    }
    public IEnumerator BusyFor(float duration) {
        isBusy = true;
        yield return new WaitForSeconds(duration);
        isBusy = false;
    }
    public void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();
    private void CheckForDashInput() {
        if (IsWallDetected()) {
            return;
        }

        if (!skillManager.dash.dashUnlocked) {
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && skillManager.dash.CanUseSkill()) {
            skillManager.dash.UseSkill();
            dashDir = Input.GetAxisRaw("Horizontal");
            if (dashDir == 0) {
                dashDir = facingDirection;
            }
            stateMachine.ChangeState(dashState);
        }
    }

    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);
    }

    protected override void SetupZeroKnockbackPower()
    {
        base.SetupZeroKnockbackPower();
        knockbackPower = Vector2.zero;
    }
}

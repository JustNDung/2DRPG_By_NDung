using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class Enemy_EvilDarkWizard : Enemy
{
    #region States
    public EDWIdleState idleState { get; private set; }
    public EDWMoveState moveState { get; private set; }
    public EDWDeadState deadState { get; private set; }
    public EDWAttackState attackState { get; private set; }
    public EDWStunnedState stunnedState { get; private set; }
    public EDWBattleState battleState { get; private set; }
    public EDWJumpState jumpState { get; private set; }
    public EDWAirState airState { get; private set; }

    [SerializeField] private string idle = "Idle";
    [SerializeField] private string move = "Move";
    [SerializeField] private string attack = "Attack";
    [SerializeField] private string stunned = "Stunned";
    [SerializeField] private string jump = "Jump";
    #endregion

    [Header("Jump Settings")]
    public float maxJumpHeight = 5f;
    public float maxJumpTime = 1f;
    public float jumpHeightMultiplier = 1.2f; // Thêm hệ số điều chỉnh độ cao
    public float jumpSpeedMultiplier = 1.1f;  // Thêm hệ số điều chỉnh tốc độ

    [SerializeField] float mutiplerIfFalling = 2f;
    [SerializeField] float mutiplerIfNotFalling = 1f;
        
    // maxJumpTime là tổng thời gian đi len và thời gian đi xuống.
    public float jumpForce => (2f * maxJumpHeight) / (maxJumpTime / 2f); 
    public float gravity => (-2f * maxJumpHeight) / Mathf.Pow((maxJumpTime / 2f), 2);
    private Vector2 velocity;
    public bool isJumping = false;
    private Vector2 targetPosition; // Lưu vị trí đích

    [Header("Attack Settings")]
    public string comboCounterStr = "ComboCounter";
    public int comboCounter;
    public float specialAttackCooldown = 7f;
    public float lastTimeSpecialAttacked = -200f;
    [SerializeField] private Vector3 specialAttackOffset;

    protected override void Awake()
    {
        base.Awake();
        idleState = new EDWIdleState(stateMachine, this, idle, this);
        moveState = new EDWMoveState(stateMachine, this, move, this);
        battleState = new EDWBattleState(stateMachine, this, move, this);
        attackState = new EDWAttackState(stateMachine, this, attack, this);
        stunnedState = new EDWStunnedState(stateMachine, this, stunned, this);
        deadState = new EDWDeadState(stateMachine, this, idle, this);

        jumpState = new EDWJumpState(stateMachine, this, jump, this);
        airState = new EDWAirState(stateMachine, this, jump, this);
    }

    protected override void Start()
    {
        base.Start(); 
        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();

        if (isJumping) 
        {
            
            ApplyGravity();
            rb.linearVelocity = velocity; // Sử dụng velocity thay vì linearVelocity
            
        }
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

    private void ApplyGravity()
    {
        bool falling = velocity.y < 0;

        float multiplier = falling ? mutiplerIfFalling : mutiplerIfNotFalling;
        velocity.y += gravity * multiplier * Time.deltaTime;
        velocity.y = Mathf.Max(velocity.y, gravity / 2f);
    }

    public void Jump(Transform target)
    {
        if (!IsGroundedDetected()) return; // Chỉ nhảy khi đang đứng trên mặt đất
    
        isJumping = true;
        targetPosition = target.position + specialAttackOffset * -facingDirection; // Lưu vị trí đích
        
        Vector2 startPos = transform.position;
        
        // Tính toán khoảng cách và thời gian nhảy
        float horizontalDistance = Mathf.Abs(targetPosition.x - startPos.x);
        float jumpTime = Mathf.Clamp(horizontalDistance / 5f, 0.5f, maxJumpTime);
        
        // Tính toán vector vận tốc đầy đủ (cả x và y)
        float gravityValue = gravity; // Lấy giá trị gravity từ thuộc tính
        
        // Tính vận tốc theo trục X (để đạt đến vị trí X của mục tiêu)
        float velocityX = (targetPosition.x - startPos.x) / jumpTime;
        
        // Tính vận tốc theo trục Y (để đạt đến đỉnh parabol và rơi xuống)
        // Công thức: v0y = (targetY - startY) / time + 0.5 * gravity * time
        float velocityY = ((targetPosition.y - startPos.y) / jumpTime) - (0.5f * gravityValue * jumpTime);
        
        // Áp dụng vận tốc
        velocity = new Vector2(velocityX, velocityY);
        
    }
}

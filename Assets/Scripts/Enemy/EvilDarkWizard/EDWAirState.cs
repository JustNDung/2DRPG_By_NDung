using UnityEngine;

public class EDWAirState : EnemyState
{
    private Enemy_EvilDarkWizard enemyEDW;
    public EDWAirState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_EvilDarkWizard enemyEDW) 
    : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyEDW = enemyEDW;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        enemyEDW.anim.SetFloat("yVelocity", rb.linearVelocity.y);

        if (enemyEDW.IsGroundedDetected()) {
            rb.linearVelocity = Vector2.zero; // Dừng lại khi chạm đất
            enemyEDW.isJumping = false; // Đặt lại trạng thái nhảy
            stateMachine.ChangeState(enemyEDW.attackState);
        }
        
    }
}

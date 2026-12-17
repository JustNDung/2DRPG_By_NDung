using UnityEngine;

public class EDWMoveState : EDWGroundedState
{
    public EDWMoveState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_EvilDarkWizard enemyEDW)
    : base(stateMachine, enemy, animBoolName, enemyEDW)
    {
    }

    public override void Enter()
    {
        base.Enter(); 
    } 

    public override void Update()
    {
        base.Update();
        if (stateMachine.currentState != this) return;
 
        enemyEDW.SetVelocity(enemyEDW.moveSpeed * enemyEDW.facingDirection, rb.linearVelocity.y);
        
        if (enemyEDW.IsWallDetected() || !enemyEDW.IsGroundedDetected()) {
            enemyEDW.Flip();
            stateMachine.ChangeState(enemyEDW.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

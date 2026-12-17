using UnityEngine;

public class EFWMoveState : EFWGroundedState
{
    public EFWMoveState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_EvilFireWizard enemyEFW)
    : base(stateMachine, enemy, animBoolName, enemyEFW)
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
 
        enemyEFW.SetVelocity(enemyEFW.moveSpeed * enemyEFW.facingDirection, rb.linearVelocity.y);
        
        if (enemyEFW.IsWallDetected() || !enemyEFW.IsGroundedDetected()) {
            enemyEFW.Flip();
            stateMachine.ChangeState(enemyEFW.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

using UnityEngine;

public class LizardMoveState : LizardGroundedState
{
    public LizardMoveState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Lizard enemyLizard)
    : base(stateMachine, enemy, animBoolName, enemyLizard)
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
 
        enemyLizard.SetVelocity(enemyLizard.moveSpeed * enemyLizard.facingDirection, rb.linearVelocity.y);
        
        if (enemyLizard.IsWallDetected() || !enemyLizard.IsGroundedDetected()) {
            enemyLizard.Flip();
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

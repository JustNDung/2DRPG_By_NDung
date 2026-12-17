using UnityEngine;

public class ShadyMoveState : ShadyGroundedState
{
    public ShadyMoveState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Shady enemyShady) 
    : base(stateMachine, enemy, animBoolName, enemyShady)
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
 
        enemyShady.SetVelocity(enemyShady.moveSpeed * enemyShady.facingDirection, rb.linearVelocity.y);
        
        if (enemyShady.IsWallDetected() || !enemyShady.IsGroundedDetected()) {
            enemyShady.Flip();
            stateMachine.ChangeState(enemyShady.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

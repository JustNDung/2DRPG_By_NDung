using UnityEngine;

public class ArcherMoveState : ArcherGroundedState
{
    public ArcherMoveState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Archer enemyArcher) 
    : base(stateMachine, enemy, animBoolName, enemyArcher)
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
 
        enemyArcher.SetVelocity(enemyArcher.moveSpeed * enemyArcher.facingDirection, rb.linearVelocity.y);
        
        if (enemyArcher.IsWallDetected() || !enemyArcher.IsGroundedDetected()) {
            enemyArcher.Flip();
            stateMachine.ChangeState(enemyArcher.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

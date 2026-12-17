using UnityEngine;

public class SlimeMoveState : SlimeGroundedState
{
    public SlimeMoveState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Slime enemySlime) 
    : base(stateMachine, enemy, animBoolName, enemySlime)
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
 
        enemySlime.SetVelocity(enemySlime.moveSpeed * enemySlime.facingDirection, rb.linearVelocity.y);
        
        if (enemySlime.IsWallDetected() || !enemySlime.IsGroundedDetected()) {
            enemySlime.Flip();
            stateMachine.ChangeState(enemySlime.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

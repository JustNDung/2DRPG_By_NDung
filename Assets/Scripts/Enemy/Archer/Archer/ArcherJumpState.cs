using UnityEngine;

public class ArcherJumpState : EnemyState
{
    private Enemy_Archer enemyArcher;
    
    public ArcherJumpState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Archer enemyArcher) 
        : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyArcher = enemyArcher;
    }
    
    public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = new Vector2(enemyArcher.jumpVelocity.x * -enemyArcher.facingDirection, enemyArcher.jumpVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        enemyArcher.anim.SetFloat("yVelocity", rb.linearVelocity.y);
        
        if (rb.linearVelocity.y < 0 && enemyArcher.IsGroundedDetected()) {
            stateMachine.ChangeState(enemyArcher.battleState);
        }
    }
    public override void Exit()
    {
        base.Exit();
    }
}

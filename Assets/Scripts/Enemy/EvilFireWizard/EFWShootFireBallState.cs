using UnityEngine;

public class EFWShootFireBallState : EnemyState
{
    private Transform player;
    private Enemy_EvilFireWizard enemyEFW;
    public EFWShootFireBallState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_EvilFireWizard enemyEFW) 
    : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyEFW = enemyEFW;
    }

    public override void Enter()
    {
        base.Enter();
        
        player = PlayerManager.instance.player.transform;
        
        if (player.position.x < enemyEFW.transform.position.x && enemyEFW.facingDirection == 1) {
            enemyEFW.Flip();
        } else if (player.position.x > enemyEFW.transform.position.x && enemyEFW.facingDirection == -1) {
            enemyEFW.Flip();
        }

        enemyEFW.CreateFireball();
    }
    public override void Update()
    {
        base.Update();

        if (triggerCalled) {
            stateMachine.ChangeState(enemyEFW.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

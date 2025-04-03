using UnityEngine;

public class EFWShootFireBallState : EnemyState
{
    private Enemy_EvilFireWizard enemyEFW;
    public EFWShootFireBallState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_EvilFireWizard enemyEFW) 
    : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyEFW = enemyEFW;
    }

    public override void Enter()
    {
        base.Enter();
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

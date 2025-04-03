using UnityEngine;

public class EFWIdleState : EFWGroundedState
{
    public EFWIdleState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_EvilFireWizard enemyEFW) 
    : base(stateMachine, enemy, animBoolName, enemyEFW)
    {
    }
    public override void Enter()
    {
        base.Enter();
        stateTimer = enemyEFW.idleTime;
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyEFW.moveState);
        }

        if (Input.GetKeyDown(KeyCode.M)) {
            enemyEFW.CreateFireball();
        }
    }

    public override void Exit()
    {
        base.Exit();
        AudioManager.instance.PlaySFX(14, enemyEFW.transform);
    }
}

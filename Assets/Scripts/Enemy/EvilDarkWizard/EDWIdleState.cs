using UnityEngine;

public class EDWIdleState : EDWGroundedState
{
    public EDWIdleState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_EvilDarkWizard enemyEDW) 
    : base(stateMachine, enemy, animBoolName, enemyEDW)
    {
    }
    public override void Enter()
    {
        base.Enter();
        stateTimer = enemyEDW.idleTime;
    }

    public override void Update()
    {
        base.Update();
        if (stateMachine.currentState != this) return;

        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyEDW.moveState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

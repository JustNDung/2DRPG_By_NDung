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
        if (stateMachine.currentState != this) return;
    }

    public override void Exit()
    {
        base.Exit();
        AudioManager.instance.PlaySFX(14, enemyEFW.transform);
    }
}

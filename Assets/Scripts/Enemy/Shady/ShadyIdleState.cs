using UnityEngine;

public class ShadyIdleState : ShadyGroundedState
{
    public ShadyIdleState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Shady enemyShady) 
    : base(stateMachine, enemy, animBoolName, enemyShady)
    {
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer = enemyShady.idleTime;
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyShady.moveState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        AudioManager.instance.PlaySFX(14, enemyShady.transform);
    }
}

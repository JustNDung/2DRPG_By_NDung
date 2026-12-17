using UnityEngine;

public class SlimeIdleState : SlimeGroundedState
{
    public SlimeIdleState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Slime enemySlime)
    : base(stateMachine, enemy, animBoolName, enemySlime)
    {
    }
    public override void Enter()
    {
        base.Enter();
        stateTimer = enemySlime.idleTime;
    }

    public override void Update()
    {
        base.Update();
        if (stateMachine.currentState != this) return;

        if (stateTimer < 0) {
            stateMachine.ChangeState(enemySlime.moveState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        AudioManager.instance.PlaySFX(14, enemySlime.transform);
    }
}

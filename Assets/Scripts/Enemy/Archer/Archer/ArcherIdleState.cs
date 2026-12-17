using UnityEngine;
public class ArcherIdleState : ArcherGroundedState
{
    public ArcherIdleState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Archer enemyArcher) 
    : base(stateMachine, enemy, animBoolName, enemyArcher)
    {
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer = enemyArcher.idleTime;
    }

    public override void Update()
    {
        base.Update();
        if (stateMachine.currentState != this) return;

        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyArcher.moveState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        AudioManager.instance.PlaySFX(14, enemyArcher.transform);
    }
}
using UnityEngine;

public class BringerOfDeathIdleState : EnemyState
{
    private Enemy_BringerOfDeath enemyBOD;
    public BringerOfDeathIdleState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_BringerOfDeath enemyBOD) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyBOD = enemyBOD;
    }
    public override void Enter()
    {
        base.Enter();
        stateTimer = enemyBOD.idleTime;
    }

    public override void Update()
    {
        base.Update();



        if (stateTimer < 0 && enemyBOD.bostFightBegun) {
            stateMachine.ChangeState(enemyBOD.battleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

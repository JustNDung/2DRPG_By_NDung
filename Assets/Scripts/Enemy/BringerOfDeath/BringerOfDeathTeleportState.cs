using UnityEngine;

public class BringerOfDeathTeleportState : EnemyState
{
    private Enemy_BringerOfDeath enemyBOD;

    public BringerOfDeathTeleportState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_BringerOfDeath enemyBOD) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyBOD = enemyBOD;
    }

    public override void Enter()
    {
        base.Enter();

        enemyBOD.FindPosition();
        stateTimer = 1f;
    }

    public override void Update()
    {
        base.Update();
        
        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyBOD.idleState);
        }
    }
    
}

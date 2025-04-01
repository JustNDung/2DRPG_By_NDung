using UnityEngine;

public class BringerOfDeathSpellCastState : EnemyState
{
    private Enemy_BringerOfDeath enemyBOD;

    public BringerOfDeathSpellCastState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_BringerOfDeath enemyBOD) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyBOD = enemyBOD;
    }

    public override void Enter() {
        base.Enter();
        stateTimer = 5;
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyBOD.teleportState);
        }
    }
}

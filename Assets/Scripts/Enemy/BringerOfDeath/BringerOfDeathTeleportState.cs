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
        enemyBOD.characterStats.MakeInvincible(true);
    }

    public override void Update()
    {
        base.Update();

        if (triggerCalled) {
            if (enemyBOD.CanDoSpellCast()) {
                stateMachine.ChangeState(enemyBOD.spellCastState);
            } else {
                stateMachine.ChangeState(enemyBOD.battleState);
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemyBOD.characterStats.MakeInvincible(false);
    }
    
}

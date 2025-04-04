using UnityEngine;

public class LizardAttackState : EnemyState
{
    private Transform player;
    private Enemy_Lizard enemyLizard;
    public LizardAttackState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Lizard enemyLizard) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyLizard = enemyLizard;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }
    public override void Update()
    {
        base.Update();

        if (player.TryGetComponent(out PlayerStats playerStats)) {
            if (playerStats.isDead) {
                stateMachine.ChangeState(enemyLizard.moveState);
            }
        }

        enemyLizard.SetZeroVelocity();
        if (triggerCalled) {
            stateMachine.ChangeState(enemyLizard.battleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemyLizard.lastTimeAttacked = Time.time;
    }
}

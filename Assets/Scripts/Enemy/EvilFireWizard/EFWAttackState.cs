using UnityEngine;

public class EFWAttackState : EnemyState
{
    private Transform player;
    private Enemy_EvilFireWizard enemyEFW;
    public EFWAttackState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_EvilFireWizard enemyEFW) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyEFW = enemyEFW;
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer = enemyEFW.attackDuration;
        player = PlayerManager.instance.player.transform;
    }
    public override void Update()
    {
        base.Update();

        if (player.TryGetComponent(out PlayerStats playerStats)) {
            if (playerStats.isDead) {
                stateMachine.ChangeState(enemyEFW.idleState);
            }
        }

        enemyEFW.SetZeroVelocity();
        if (triggerCalled) {
            stateMachine.ChangeState(enemyEFW.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemyEFW.lastTimeAttacked = Time.time;
    }
}

using UnityEngine;

public class BringerOfDeathAttackState : EnemyState
{
    private Transform player;
    private Enemy_BringerOfDeath enemyBOD;
    public BringerOfDeathAttackState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_BringerOfDeath enemyBOD) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyBOD = enemyBOD;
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
                stateMachine.ChangeState(enemyBOD.idleState);
            }
        }

        enemyBOD.SetZeroVelocity();
        if (triggerCalled) {
            stateMachine.ChangeState(enemyBOD.teleportState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemyBOD.lastTimeAttacked = Time.time;
    }
}

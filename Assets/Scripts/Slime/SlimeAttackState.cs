using UnityEngine;

public class SlimeAttackState : EnemyState
{
    private Transform player;
    private Enemy_Slime enemySlime;
    public SlimeAttackState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Slime enemySlime)
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemySlime = enemySlime;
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
                stateMachine.ChangeState(enemySlime.idleState);
            }
        }

        enemySlime.SetZeroVelocity();
        if (triggerCalled) {
            stateMachine.ChangeState(enemySlime.battleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemySlime.lastTimeAttacked = Time.time;
    }
}

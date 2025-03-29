using UnityEngine;

public class ArcherAttackState : EnemyState
{
    private Transform player;
    private Enemy_Archer enemyArcher;
    public ArcherAttackState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Archer enemyArcher) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyArcher = enemyArcher;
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
                stateMachine.ChangeState(enemyArcher.idleState);
            }
        }

        enemyArcher.SetZeroVelocity();
        if (triggerCalled) {
            stateMachine.ChangeState(enemyArcher.battleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemyArcher.lastTimeAttacked = Time.time;
    }
}

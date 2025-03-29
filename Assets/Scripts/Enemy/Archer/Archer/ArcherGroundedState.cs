using UnityEngine;

public class ArcherGroundedState : EnemyState
{
    protected Enemy_Archer enemyArcher;
    protected Transform player;
    public ArcherGroundedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Archer enemyArcher) 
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
        if (enemyArcher.IsPlayerDetected() 
        || Vector2.Distance(player.transform.position, enemyArcher.transform.position) < enemyArcher.agroDistance) {
            if (player.TryGetComponent(out PlayerStats playerStats)) {
                if (!playerStats.isDead) {
                    stateMachine.ChangeState(enemyArcher.battleState);
                } 
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

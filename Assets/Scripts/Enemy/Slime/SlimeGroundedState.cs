using UnityEngine;

public class SlimeGroundedState : EnemyState
{
    protected Transform player;
    protected Enemy_Slime enemySlime;

    public SlimeGroundedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Slime enemySlime) 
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
        if (enemySlime.IsPlayerDetected() 
        || Vector2.Distance(player.transform.position, enemySlime.transform.position) < enemySlime.agroDistance) {
            if (player.TryGetComponent(out PlayerStats playerStats)) {
                if (!playerStats.isDead) {
                    stateMachine.ChangeState(enemySlime.battleState);
                } 
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

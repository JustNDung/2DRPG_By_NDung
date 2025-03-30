using UnityEngine;

public class ShadyGroundedState : EnemyState
{
    protected Enemy_Shady enemyShady;
    protected Transform player;

    public ShadyGroundedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Shady enemyShady) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyShady = enemyShady;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();
        // Update logic for ShadyGroundedState
        if (Vector2.Distance(player.transform.position, enemyShady.transform.position) < enemyShady.agroDistance) {
            if (player.TryGetComponent(out PlayerStats playerStats)) {
                if (!playerStats.isDead) {
                    stateMachine.ChangeState(enemyShady.battleState);
                } 
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
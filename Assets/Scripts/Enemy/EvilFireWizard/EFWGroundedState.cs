using UnityEngine;

public class EFWGroundedState : EnemyState
{
    protected Enemy_EvilFireWizard enemyEFW;
    protected Transform player;
    public EFWGroundedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_EvilFireWizard enemyEFW) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyEFW = enemyEFW;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();
        if (Vector2.Distance(player.transform.position, enemyEFW.transform.position) < enemyEFW.agroDistance) {
            if (player.TryGetComponent(out PlayerStats playerStats)) {
                if (!playerStats.isDead) {
                    stateMachine.ChangeState(enemyEFW.battleState);
                } 
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

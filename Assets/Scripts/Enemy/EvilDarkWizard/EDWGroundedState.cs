using UnityEngine;

public class EDWGroundedState : EnemyState
{
    protected Enemy_EvilDarkWizard enemyEDW;
    protected Transform player;
    public EDWGroundedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_EvilDarkWizard enemyEDW) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyEDW = enemyEDW;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();
        
        if (Vector2.Distance(player.transform.position, enemyEDW.transform.position) < enemyEDW.agroDistance) {
            if (player.TryGetComponent(out PlayerStats playerStats)) {
                if (!playerStats.isDead) {
                    stateMachine.ChangeState(enemyEDW.battleState);
                } 
            }
        }

    }

    public override void Exit()
    {
        base.Exit();
    }

}

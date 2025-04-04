using UnityEngine;

public class LizardGroundedState : EnemyState
{
    protected Enemy_Lizard enemyLizard;
    protected Transform player;
    public LizardGroundedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Lizard enemyLizard) 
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
        if (Vector2.Distance(player.transform.position, enemyLizard.transform.position) < enemyLizard.agroDistance) {
            if (player.TryGetComponent(out PlayerStats playerStats)) {
                if (!playerStats.isDead) {
                    stateMachine.ChangeState(enemyLizard.battleState);
                } 
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

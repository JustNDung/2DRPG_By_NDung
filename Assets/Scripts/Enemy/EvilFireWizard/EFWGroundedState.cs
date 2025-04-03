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

        if (Vector2.Distance(player.transform.position, enemyEFW.transform.position) < enemyEFW.distanceToShoot
            && Time.time >= enemyEFW.lastTimeAttacked + enemyEFW.windownBetweenAttacks && CanShoot()) {
            if (player.TryGetComponent(out PlayerStats playerStats)) {
                if (!playerStats.isDead) {
                    stateMachine.ChangeState(enemyEFW.shootFireBallState);
                } 
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
    }

    private bool CanShoot() {
        if (Time.time >= enemyEFW.lastTimeShoot + enemyEFW.shootCooldown) {
            enemyEFW.lastTimeShoot = Time.time;
            return true;
        }

        return false;
    }
}

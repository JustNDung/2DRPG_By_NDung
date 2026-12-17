using UnityEngine;

public class EFWBattleState : EnemyState
{
    private Transform player;
    private Enemy_EvilFireWizard enemyEFW;
    private int moveDir;
    public EFWBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_EvilFireWizard enemyEFW) 
    : base(stateMachine, enemyBase, animBoolName)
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
        
        if (player.TryGetComponent(out PlayerStats playerStats)) {
            if (playerStats.isDead) {
                stateMachine.ChangeState(enemyEFW.idleState);
                return;
            }
        }

        if (enemyEFW.IsPlayerDetected()) {
            if (enemyEFW.IsPlayerDetected().distance < enemyEFW.attackDistance) {
                stateTimer = enemyEFW.battleTime;
                if (CanAttack()) {
                    stateMachine.ChangeState(enemyEFW.attackState);
                    return;
                }
            }
        } else {
            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemyEFW.transform.position) > 10) {
                stateMachine.ChangeState(enemyEFW.idleState);
                return;
            }
        }
        moveDir = player.position.x > enemyEFW.transform.position.x ? 1 : -1;
        enemyEFW.SetVelocity(enemyEFW.moveSpeed * moveDir, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
    }

    private bool CanAttack() {
        if (Time.time >= enemyEFW.lastTimeAttacked + enemyEFW.attackCooldown) {
            enemyEFW.lastTimeAttacked = Time.time;
            return true;
        }

        return false;
    }
}

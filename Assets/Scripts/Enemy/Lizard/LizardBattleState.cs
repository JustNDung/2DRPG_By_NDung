using UnityEngine;

public class LizardBattleState : EnemyState
{
    private Transform player;
    private Enemy_Lizard enemyLizard;
    private int moveDir;
    public LizardBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Lizard enemyLizard) 
    : base(stateMachine, enemyBase, animBoolName)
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
        
        if (player.TryGetComponent(out PlayerStats playerStats)) {
            if (playerStats.isDead) {
                stateMachine.ChangeState(enemyLizard.moveState);
                return;
            }
        }

        if (enemyLizard.IsPlayerDetected()) {
            if (enemyLizard.IsPlayerDetected().distance < enemyLizard.attackDistance) {
                stateTimer = enemyLizard.battleTime;
                if (CanAttack()) {
                    stateMachine.ChangeState(enemyLizard.attackState);
                    return;
                }
            }
        } else {
            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemyLizard.transform.position) > 10) {
                stateMachine.ChangeState(enemyLizard.moveState);
                return;
            }
        }
        moveDir = player.position.x > enemyLizard.transform.position.x ? 1 : -1;
        enemyLizard.SetVelocity(enemyLizard.moveSpeed * moveDir, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
    }

    private bool CanAttack() {
        if (Time.time >= enemyLizard.lastTimeAttacked + enemyLizard.attackCooldown) {
            enemyLizard.lastTimeAttacked = Time.time;
            return true;
        }

        return false;
    }
}

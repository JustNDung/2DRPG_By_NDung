using UnityEngine;

public class SlimeBattleState : EnemyState
{
    private Enemy_Slime enemySlime;
    private Transform player;
    private int moveDir;
    public SlimeBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Slime enemySlime) 
    : base(stateMachine, enemyBase, animBoolName)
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
        
        if (player.TryGetComponent(out PlayerStats playerStats)) {
            if (playerStats.isDead) {
                stateMachine.ChangeState(enemySlime.idleState);
                return;
            }
        }

        if (enemySlime.IsPlayerDetected()) {
            if (enemySlime.IsPlayerDetected().distance < enemySlime.attackDistance) {
                stateTimer = enemySlime.battleTime;
                if (CanAttack()) {
                    stateMachine.ChangeState(enemySlime.attackState);
                    return;
                }
            }
        } else {
            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemySlime.transform.position) > 10) {
                stateMachine.ChangeState(enemySlime.idleState);
                return;
            }
        }
        moveDir = player.position.x > enemySlime.transform.position.x ? 1 : -1;
        enemySlime.SetVelocity(enemySlime.moveSpeed * moveDir, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
    }

    private bool CanAttack() {
        if (Time.time >= enemySlime.lastTimeAttacked + enemySlime.attackCooldown) {
            enemySlime.lastTimeAttacked = Time.time;
            return true;
        }

        return false;
    }
    
}

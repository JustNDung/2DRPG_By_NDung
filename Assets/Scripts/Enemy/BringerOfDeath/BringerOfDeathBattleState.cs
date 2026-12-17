using UnityEngine;

public class BringerOfDeathBattleState : EnemyState
{
    private Transform player;
    private Enemy_BringerOfDeath enemyBOD;
    private int moveDir;
    public BringerOfDeathBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_BringerOfDeath enemyBOD) 
    : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyBOD = enemyBOD;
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
                stateMachine.ChangeState(enemyBOD.idleState);
                return;
            }
        }

        if (enemyBOD.IsPlayerDetected()) {
            if (enemyBOD.IsPlayerDetected().distance < enemyBOD.attackDistance) {
                stateTimer = enemyBOD.battleTime;
                if (CanAttack()) {
                    stateMachine.ChangeState(enemyBOD.attackState);
                    return;
                } else {
                    stateMachine.ChangeState(enemyBOD.idleState);
                    return;
                }
            }
        }
        moveDir = player.position.x > enemyBOD.transform.position.x ? 1 : -1;
        enemyBOD.SetVelocity(enemyBOD.moveSpeed * moveDir, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
    }

    private bool CanAttack() {
        if (Time.time >= enemyBOD.lastTimeAttacked + enemyBOD.attackCooldown) {
            enemyBOD.lastTimeAttacked = Time.time;
            return true;
        }

        return false;
    }
}

using UnityEngine;

public class EDWBattleState : EnemyState
{
    private Transform player;
    private Enemy_EvilDarkWizard enemyEDW;
    private int moveDir;
    public EDWBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_EvilDarkWizard enemyEDW) 
    : base(stateMachine, enemyBase, animBoolName)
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
        
        if (player.TryGetComponent(out PlayerStats playerStats)) {
            if (playerStats.isDead) {
                stateMachine.ChangeState(enemyEDW.idleState);
                return;
            }
        }

        if (Vector2.Distance(player.position, enemyEDW.transform.position) < enemyEDW.attackDistance && NormalAttack()) {
            stateMachine.ChangeState(enemyEDW.attackState);
            return;
        }

        if (enemyEDW.IsPlayerDetected()) {
            if (SpecialAttack()) {
                    
                stateMachine.ChangeState(enemyEDW.jumpState);
                return;
            } 
        } else {
            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemyEDW.transform.position) > 10) {
                stateMachine.ChangeState(enemyEDW.idleState);
                return;
            }
        }
        moveDir = player.position.x > enemyEDW.transform.position.x ? 1 : -1;
        enemyEDW.SetVelocity(enemyEDW.moveSpeed * moveDir, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
    }

    private bool SpecialAttack() {
        if (Time.time >= enemyEDW.lastTimeSpecialAttacked + enemyEDW.specialAttackCooldown) {
            enemyEDW.lastTimeSpecialAttacked = Time.time;
            return true;
        }

        return false;
    }

    private bool NormalAttack() {
        if (Time.time >= enemyEDW.lastTimeAttacked + enemyEDW.attackCooldown) {
            enemyEDW.lastTimeAttacked = Time.time;
            return true;
        }

        return false;
    }
}

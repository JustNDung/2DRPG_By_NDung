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
            }
        }

        if (enemyEDW.IsPlayerDetected()) {
            if (CanAttack()) {
                rb.linearVelocity = Vector2.zero;
                stateMachine.ChangeState(enemyEDW.jumpState);
            } 
        } else {
            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemyEDW.transform.position) > 10) {
                stateMachine.ChangeState(enemyEDW.idleState);
            }
        }
        moveDir = player.position.x > enemyEDW.transform.position.x ? 1 : -1;
        enemyEDW.SetVelocity(enemyEDW.moveSpeed * moveDir, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
    }

    private bool CanAttack() {
        if (Time.time >= enemyEDW.lastTimeAttacked + enemyEDW.attackCooldown) {
            enemyEDW.lastTimeAttacked = Time.time;
            return true;
        }

        return false;
    }
}

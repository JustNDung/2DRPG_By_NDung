using UnityEngine;
public class ArcherBattleState : EnemyState
{
    private Transform player;
    private Enemy_Archer enemyArcher;
    private int moveDir;
    public ArcherBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Archer enemyArcher) 
    : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyArcher = enemyArcher;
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
                stateMachine.ChangeState(enemyArcher.idleState);
            }
        }

        if (enemyArcher.IsPlayerDetected()) {
            if (enemyArcher.IsPlayerDetected().distance <= enemyArcher.safeDistance) {
                if (CanJump()) {
                    stateMachine.ChangeState(enemyArcher.jumpState);
                }
            }

            if (enemyArcher.IsPlayerDetected().distance < enemyArcher.attackDistance) {
                stateTimer = enemyArcher.battleTime;
                if (CanAttack()) {
                    stateMachine.ChangeState(enemyArcher.attackState);
                }
            }
        } else {
            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemyArcher.transform.position) > 10) {
                stateMachine.ChangeState(enemyArcher.idleState);
            }
        }
        
        //moveDir = player.position.x > enemyArcher.transform.position.x ? 1 : -1;
        //enemyArcher.SetVelocity(enemyArcher.moveSpeed * moveDir, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
    }

    private bool CanAttack() {
        if (Time.time >= enemyArcher.lastTimeAttacked + enemyArcher.attackCooldown) {
            enemyArcher.lastTimeAttacked = Time.time;
            return true;
        }

        return false;
    }

    private bool CanJump() {
        if (Time.time >= enemyArcher.lastTimeJumped + enemyArcher.jumpCooldown) {
            enemyArcher.lastTimeJumped = Time.time;
            return true;
        }
        return false;
    }
}
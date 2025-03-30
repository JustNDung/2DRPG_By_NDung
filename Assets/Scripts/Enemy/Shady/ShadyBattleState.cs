using UnityEngine;

public class ShadyBattleState : EnemyState
{
    private Transform player;
    private Enemy_Shady enemyShady;
    private int moveDir;
    private float defaultSpeed;

    public ShadyBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Shady enemyShady) 
    : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyShady = enemyShady;
    }

    public override void Enter()
    {
        base.Enter();

        defaultSpeed = enemyShady.moveSpeed;
        enemyShady.moveSpeed = enemyShady.battleMoveSpeed;
        
        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();
        
        if (player.TryGetComponent(out PlayerStats playerStats)) {
            if (playerStats.isDead) {
                stateMachine.ChangeState(enemyShady.idleState);
            }
        }

        if (enemyShady.IsPlayerDetected()) {
            if (enemyShady.IsPlayerDetected().distance < enemyShady.attackDistance) {
                stateTimer = enemyShady.battleTime;
                //if (CanAttack()) {
                //    stateMachine.ChangeState(enemyShady.attackState);
                //}
            }
        } else {
            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemyShady.transform.position) > 10) {
                stateMachine.ChangeState(enemyShady.idleState);
            }
        }
        moveDir = player.position.x > enemyShady.transform.position.x ? 1 : -1;
        enemyShady.SetVelocity(enemyShady.moveSpeed * moveDir, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
        enemyShady.moveSpeed = defaultSpeed;
    }

    private bool CanAttack() {
        if (Time.time >= enemyShady.lastTimeAttacked + enemyShady.attackCooldown) {
            enemyShady.lastTimeAttacked = Time.time;
            return true;
        }

        return false;
    }
    


}

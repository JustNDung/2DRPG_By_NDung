using UnityEngine;

public class ArcherStunnedState : EnemyState
{
    private Enemy_Archer enemyArcher;
    public ArcherStunnedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Archer enemyArcher)
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyArcher = enemyArcher;
    }

    public override void Enter()
    {
        base.Enter();
        enemyArcher.entityFX.InvokeRepeating("RedColorBlink", 0, 0.1f);
        stateTimer = enemyArcher.stunDuration;
        rb.linearVelocity = new Vector2(-enemyArcher.facingDirection * enemyArcher.stunDirection.x, enemyArcher.stunDirection.y);
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyArcher.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemyArcher.entityFX.Invoke("CancelColorChange", 0);
    }
}
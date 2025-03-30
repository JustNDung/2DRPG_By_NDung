using UnityEngine;

public class ShadyStunnedState : EnemyState
{
    private Enemy_Shady enemyShady;
    public ShadyStunnedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Shady enemyShady)
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyShady = enemyShady;
    }

    public override void Enter()
    {
        base.Enter();
        enemyShady.entityFX.InvokeRepeating("RedColorBlink", 0, 0.1f);
        stateTimer = enemyShady.stunDuration;
        rb.linearVelocity = new Vector2(-enemyShady.facingDirection *  enemyShady.stunDirection.x, enemyShady.stunDirection.y);
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyShady.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemyShady.entityFX.Invoke("CancelColorChange", 0);
    }
}

using UnityEngine;

public class EFWStunnedState : EnemyState
{
    private Enemy_EvilFireWizard enemyEFW;
    public EFWStunnedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_EvilFireWizard enemyEFW)
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyEFW = enemyEFW;
    }

    public override void Enter()
    {
        base.Enter();
        enemyEFW.entityFX.InvokeRepeating("RedColorBlink", 0, 0.1f);
        stateTimer = enemyEFW.stunDuration;
        rb.linearVelocity = new Vector2(-enemyEFW.facingDirection *  enemyEFW.stunDirection.x, enemyEFW.stunDirection.y);
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyEFW.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemyEFW.entityFX.Invoke("CancelColorChange", 0);
    }
}

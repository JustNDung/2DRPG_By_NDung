using UnityEngine;

public class EDWStunnedState : EnemyState
{
    private Enemy_EvilDarkWizard enemyEDW;
    public EDWStunnedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_EvilDarkWizard enemyEDW)
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyEDW = enemyEDW;
    }

    public override void Enter()
    {
        base.Enter();
        enemyEDW.entityFX.InvokeRepeating("RedColorBlink", 0, 0.1f);
        stateTimer = enemyEDW.stunDuration;
        rb.linearVelocity = new Vector2(-enemyEDW.facingDirection *  enemyEDW.stunDirection.x, enemyEDW.stunDirection.y);
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyEDW.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemyEDW.entityFX.Invoke("CancelColorChange", 0);
    }
}

using UnityEngine;

public class LizardStunnedState : EnemyState
{
    private Enemy_Lizard enemyLizard;
    public LizardStunnedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Lizard enemyLizard)
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyLizard = enemyLizard;
    }

    public override void Enter()
    {
        base.Enter();
        enemyLizard.entityFX.InvokeRepeating("RedColorBlink", 0, 0.1f);
        stateTimer = enemyLizard.stunDuration;
        rb.linearVelocity = new Vector2(-enemyLizard.facingDirection *  enemyLizard.stunDirection.x, enemyLizard.stunDirection.y);
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer < 0) {
            stateMachine.ChangeState(enemyLizard.moveState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemyLizard.entityFX.Invoke("CancelColorChange", 0);
    }
}

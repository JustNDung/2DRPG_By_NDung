using UnityEngine;

public class SlimeStunnedState : EnemyState
{
    private Enemy_Slime enemySlime;
    public SlimeStunnedState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Slime enemySlime)
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemySlime = enemySlime;
    }
    public override void Enter()
    {
        base.Enter();
        enemySlime.entityFX.InvokeRepeating("RedColorBlink", 0, 0.1f);
        stateTimer = enemySlime.stunDuration;
        rb.linearVelocity = new Vector2(-enemySlime.facingDirection *  enemySlime.stunDirection.x, enemySlime.stunDirection.y);
    }

    public override void Update()
    {
        base.Update();

        if (rb.linearVelocity.y < .1f && enemySlime.IsGroundedDetected()) {
            enemySlime.entityFX.Invoke("CancelColorChange", 0);
            enemySlime.anim.SetTrigger("StunnedFold");
            enemySlime.characterStats.MakeInvincible(true);
        }

        if (stateTimer < 0) {
            stateMachine.ChangeState(enemySlime.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemySlime.entityFX.Invoke("CancelColorChange", 0);
        enemySlime.characterStats.MakeInvincible(false);
    }
}
